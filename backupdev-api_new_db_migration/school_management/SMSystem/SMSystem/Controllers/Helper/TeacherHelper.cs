using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.Utility;
using System.Linq.Expressions;
using SMSystem.Services.Service.EmailService;
using Exception = System.Exception;

namespace SMSystem.Controllers.Helper
{
    public class TeacherHelper
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly IGenerateCode _generateCode;
        private readonly IEmailService _emailService;

        public TeacherHelper(UserManager<Applicationuser> userManager, ApplicationDbContext context,
            IFileService fileService, IGenerateCode generateCode, IEmailService emailService)
        {
            _userManager = userManager;
            _context = context;
            _fileService = fileService;
            _generateCode = generateCode;
            _emailService = emailService;
        }

        public string UpdateIfNotNull(string newValue, string existingValue)
        {
            return !string.IsNullOrEmpty(newValue) ? newValue : existingValue;
        }


        public async Task<string?> ValidateTeacherAsync(CreateTeacherDTO teacher)
        {
            if (await _userManager.FindByEmailAsync(teacher.Email) != null)
                return "Email already registered";

            if (!await _context.Schools.AnyAsync(s => s.Id == teacher.School_id))
                return "School is not registered";

            if (await _context.Teacher.AnyAsync(t => t.PhoneNumber == teacher.PhoneNumber))
                return "Mobile number already registered";

            if (!string.IsNullOrWhiteSpace(teacher.AlternativeMobile))
            {
                if (await _context.Teacher.AnyAsync(t => t.AlternatePhoneNumber == teacher.AlternativeMobile))
                    return "Alternate mobile number already registered";

                if (teacher.PhoneNumber == teacher.AlternativeMobile)
                    return "Phone number and alternate mobile number cannot be the same.";
            }

            return null;
        }

        public async Task<(bool HasError, string ErrorMessage, FileSaveResult? Result)> SaveTeacherFilesAsync(
            CreateTeacherDTO teacher)
        {
            const int maxFileSize = 3 * 1024 * 1024; // 3 MB
            if (teacher.ProfileImage != null && teacher.ProfileImage.Length > maxFileSize)
                return (true, "Profile image size exceeds the maximum allowed size of 3 MB.", null);

            if (teacher.ResumeFile != null && teacher.ResumeFile.Length > maxFileSize)
                return (true, "Resume file size exceeds the maximum allowed size of 3 MB.", null);

            if (teacher.QualificationCertificates != null && teacher.QualificationCertificates.Length > maxFileSize)
                return (true, "Qualification certificates size exceeds the maximum allowed size of 3 MB.", null);
            var allowedExtensions = new Dictionary<string, string[]>
            {
                { "ProfileImage", new[] { ".jpg", ".jpeg", ".png" } },
                { "Certificates", new[] { ".pdf", ".doc", ".docx" } },
                { "Resume", new[] { ".pdf" } }
            };

            try
            {
                var profileImage = teacher.ProfileImage != null
                    ? await _fileService.SaveFileAsync(teacher.ProfileImage, allowedExtensions["ProfileImage"],
                        $"profile/{teacher.FirstName + teacher.LastName}")
                    : null;
                var resume = teacher.ResumeFile != null
                    ? await _fileService.SaveFileAsync(teacher.ResumeFile, allowedExtensions["Resume"],
                        $"resume/{teacher.FirstName + teacher.LastName}")
                    : null;
                //var experienceCertificates = await SaveCertificatesAsync(teacher.ExperienceCertificates, allowedExtensions["Certificates"], $"Exp/{teacher.FirstName}");
                var qualificationCertificates = teacher.QualificationCertificates != null
                    ? await _fileService.SaveFileAsync(teacher.QualificationCertificates,
                        allowedExtensions["Certificates"], $"qualification/{teacher.FirstName + teacher.LastName}")
                    : null;


                return (false, string.Empty,
                    new FileSaveResult(profileImage ?? string.Empty, resume ?? string.Empty,
                        qualificationCertificates ?? string.Empty));
            }
            catch (IOException ex)
            {
                return (true, $"File saving error: {ex.Message}", null);
            }
        }

        public async Task PopulateTeacherDetailsAsync(Teacher teacherEntity, CreateTeacherDTO teacherDto,
            FileSaveResult fileSaveResult)
        {
            teacherEntity.ProfileImageName =
                $"Uploads/profile/{teacherEntity.FirstName + teacherEntity.LastName}/{fileSaveResult.ProfileImagePath}";
            teacherEntity.ResumeFileName =
                $"Uploads/resume/{teacherEntity.FirstName + teacherEntity.LastName}/{fileSaveResult.ResumePath}";
            teacherEntity.QualificationCertificates =
                $"Uploads/qualification/{teacherEntity.FirstName + teacherEntity.LastName}/{fileSaveResult.QualificationCertificates}";

            var school = await _context.Schools.FindAsync(teacherDto.School_id);
            if (school == null)
            {
                throw new InvalidOperationException("School not found.");
            }

            teacherEntity.TeacherCodePrefix = school.TeacherPrefix;
            teacherEntity.TeacherCodeNumber = await _generateCode.GenerateCodeAsync(school, 2);

            teacherEntity.TeacherSubject =
                teacherDto.SubjectId.Select(id => new TeacherSubject { subjectId = id }).ToList();
            teacherEntity.TeacherIntrests =
                teacherDto.Interests?.Select(i => new TeacherIntrest { Name = i }).ToList() ??
                new List<TeacherIntrest>();
            teacherEntity.TeacherSkills = teacherDto.Skills?.Select(s => new TeacherSkills { Title = s }).ToList() ??
                                          new List<TeacherSkills>();

            await _context.SaveChangesAsync();
        }


        public async Task<(bool IsSuccess, string ErrorMessage, string GeneratedPassword)> CreateTeacherAccountAsync(
            Teacher teacher, CreateTeacherDTO teacherDto)
        {
            var password = PasswordGenerator.GeneratePassword();

            if (string.IsNullOrEmpty(teacher.Email))
            {
                throw new ArgumentNullException(nameof(teacher.Email), "Teacher email cannot be null or empty.");
            }

            var username = $"{teacher.Email.Split('@')[0]}_{Guid.NewGuid()}";

            teacher.UserName = username;


            var result = await _userManager.CreateAsync(teacher, password);
            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)), string.Empty);

            var roleResult = await _userManager.AddToRoleAsync(teacher, "Teacher");
            if (!roleResult.Succeeded)
                return (false, string.Join(", ", roleResult.Errors.Select(e => e.Description)), string.Empty);

            return (true, string.Empty, password);
        }


        public async Task<(bool success, string message)> SendWelcomeEmailAsync(Teacher teacher, School school, string password)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(school.Email))
                {
                    return (false, "School email not found.");
                }

                if (string.IsNullOrEmpty(school.SchoolName))
                {
                    return (false, "School name not found.");
                }

                if (string.IsNullOrEmpty(teacher.Email))
                {
                    return (false, "Teacher email not found."); // Fixed typo: "fasle" -> "false"
                }

                // Prepare the email content
                var emailContent = new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = $"Welcome to {school.SchoolName}!",
                    Body = $"""
                                <p>Dear {teacher.FirstName},</p>
                                <p>Welcome to {school.SchoolName}.</p>
                                <p>Username: {teacher.Email}<br>Password: {password}</p>
                            """,
                    IsHtml = true,
                    ToEmail = teacher.Email
                };

                // Send the email
                await _emailService.SendEmailAsync(emailContent);
                return (true, "Email sent successfully.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        //============================================================================================================

        // Update teacher Private class

        public void UpdateTeacherDetails(Teacher existingTeacher, UpdateTeacherDto teacherDto)
        {
            existingTeacher.FirstName = UpdateIfNotNull(teacherDto.FirstName, existingTeacher.FirstName);
            existingTeacher.MiddleName = UpdateIfNotNull(teacherDto.MiddleName, existingTeacher.MiddleName);
            existingTeacher.LastName = UpdateIfNotNull(teacherDto.LastName, existingTeacher.LastName);
            existingTeacher.Email = UpdateIfNotNull(teacherDto.Email, existingTeacher.Email);
            existingTeacher.PhoneNumber = UpdateIfNotNull(teacherDto.PhoneNumber, existingTeacher.PhoneNumber);
            existingTeacher.DOB = teacherDto.dob;
            existingTeacher.Gender = teacherDto.Gender;
            existingTeacher.DateOfJoin = teacherDto.DateofJoin;
            existingTeacher.JobType = teacherDto.JobType;
            existingTeacher.HighestQualification =
                UpdateIfNotNull(teacherDto.HighestQualification, existingTeacher.HighestQualification);
            existingTeacher.MaritalStatus = teacherDto.MaritalStatus;
            existingTeacher.AlternatePhoneNumber =
                UpdateIfNotNull(teacherDto.AlternativeMobile, existingTeacher.AlternatePhoneNumber);
            existingTeacher.Position = UpdateIfNotNull(teacherDto.Position, existingTeacher.Position);
            existingTeacher.Address = UpdateIfNotNull(teacherDto.Address, existingTeacher.Address);
            existingTeacher.State = UpdateIfNotNull(teacherDto.State, existingTeacher.State);
            existingTeacher.City = UpdateIfNotNull(teacherDto.City, existingTeacher.City);
            existingTeacher.PinCode = UpdateIfNotNull(teacherDto.PinCode, existingTeacher.PinCode);
        }

        public async Task HandleFileUploadsAsync(Teacher existingTeacher, UpdateTeacherDto teacherDto)
        {
            var allowedExtensions = new Dictionary<string[], string>
            {
                { new[] { ".jpg", ".jpeg", ".png" }, "profile" },
                { new[] { ".pdf", ".doc", ".docx" }, "Certificate" },
                { new[] { ".pdf", ".doc", ".docx" }, "Resume" }
            };

            string profileFolder = $"profile/{teacherDto.FirstName + teacherDto.LastName}";
            // string experienceFolder = $"experience/{teacherDto.FirstName + teacherDto.LastName}";
            string qualificationFolder = $"qualification/{teacherDto.FirstName + teacherDto.LastName}";
            string resumeFolder = $"resume/{teacherDto.FirstName + teacherDto.LastName}";

            // Create tasks for each file upload
            var profileTask = teacherDto.ProfileImage != null
                ? SaveFileWithRetryAsync(teacherDto.ProfileImage, allowedExtensions.Keys.First(), profileFolder)
                : Task.FromResult<string>(null);

            var resumeTask = teacherDto.ResumeFile != null
                ? SaveFileWithRetryAsync(teacherDto.ResumeFile, allowedExtensions.Keys.Last(), resumeFolder)
                : Task.FromResult<string>(null);

            var qualificationTasks = teacherDto.QualificationCertificates != null
                ? SaveFileWithRetryAsync(teacherDto.QualificationCertificates, allowedExtensions.Keys.ElementAt(1),
                    qualificationFolder)
                : Task.FromResult<string>(null);

            // Await all tasks in parallel
            try
            {
                var profileResult = await profileTask;
                var resumeResult = await resumeTask;
                var qualificationResults = await qualificationTasks;

                // Update teacher properties
                if (profileResult != null)
                    existingTeacher.ProfileImageName = $"Uploads/{profileFolder}/{profileResult}";
                if (resumeResult != null) existingTeacher.ResumeFileName = $"Uploads/{resumeFolder}/{resumeResult}";
                if (qualificationResults != null)
                    existingTeacher.QualificationCertificates = $"Uploads/{qualificationFolder}/{qualificationResults}";


                // Save changes to the database
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred while handling file uploads: {ex.Message}");
            }
        }

        public async Task UpdateTeacherCollectionsAsync(Teacher existingTeacher, UpdateTeacherDto teacherDto)
        {
            // Update subjects
            await UpdateTeacherCollectionAsync(
                _context.TeacherSubjects,
                teacherDto.SubjectId.Select(id => new TeacherSubject
                    { TeacherId = existingTeacher.Id, subjectId = id }),
                ts => ts.TeacherId == existingTeacher.Id);

            // Update interests
            await UpdateTeacherCollectionAsync(
                _context.TeacherIntrests,
                teacherDto.Interests.Select(name => new TeacherIntrest { TeacherId = existingTeacher.Id, Name = name }),
                ti => ti.TeacherId == existingTeacher.Id);

            // Update skills
            await UpdateTeacherCollectionAsync(
                _context.TeachersSkills,
                teacherDto.Skills.Select(title => new TeacherSkills { TeacherId = existingTeacher.Id, Title = title }),
                ts => ts.TeacherId == existingTeacher.Id);
            // ✅ Optional: Academic stages
            if (teacherDto.academicstageid.HasValue)
            {
                await UpdateTeacherCollectionAsync(
                    _context.Teacheracademicstage,
                    new List<Teacheracademicstage>
                    {
            new Teacheracademicstage
            {
                TeacherId = existingTeacher.Id,
                AcademicstageId = teacherDto.academicstageid.Value
            }
                    },
                    ts => ts.TeacherId == existingTeacher.Id);
            }

            if (teacherDto.departmentid.HasValue)
            {
                await UpdateTeacherCollectionAsync(
                    _context.Teacherdepartment,
                    new List<Teacherdepartment>
                    {
            new Teacherdepartment
            {
                TeacherId = existingTeacher.Id,
                departmentId = teacherDto.departmentid.Value
            }
                    },
                    ts => ts.TeacherId == existingTeacher.Id);
            }

        }

        private async Task UpdateTeacherCollectionAsync<TEntity>(
            DbSet<TEntity> dbSet,
            IEnumerable<TEntity> newEntities,
            Expression<Func<TEntity, bool>> predicate) where TEntity : class
        {
            var existingEntities = dbSet.Where(predicate);
            dbSet.RemoveRange(existingEntities);
            await dbSet.AddRangeAsync(newEntities);
        }


        // ============================================ Work Experience private class ========================================


        public async Task<string> HandleworkExpericeneSave(IFormFile file, Teacher teacher)
        {
            var allowedExtensions = new Dictionary<string[], string>
            {
                { new[] { ".pdf", ".doc", ".docx" }, "Resume" }
            };

            string experienceFolder = $"experience/{teacher.FirstName + teacher.LastName}";
            var resumeTask = file != null
                ? SaveFileWithRetryAsync(file, allowedExtensions.Keys.Last(), experienceFolder)
                : Task.FromResult<string>(null);

            var resumeTaskResult = await resumeTask;
            return resumeTaskResult;
        }


        // Helper class

        private async Task<string> SaveFileWithRetryAsync(IFormFile file, string[] allowedExtensions, string folder,
            int maxRetries = 3)
        {
            int attempt = 0;
            while (attempt < maxRetries)
            {
                try
                {
                    // Attempt to save the file
                    return await _fileService.SaveFileAsync(file, allowedExtensions, folder);
                }
                catch (IOException ex) when (attempt < maxRetries - 1)
                {
                    // Retry if the file is locked
                    attempt++;
                    await Task.Delay(500); // Wait before retrying
                }
                catch (Exception ex)
                {
                    // Log and rethrow unexpected errors
                    Console.WriteLine($"Error occurred while saving the file: {ex.Message}");
                    throw;
                }
            }

            throw new IOException("File could not be saved after multiple attempts.");
        }
       
    }
}