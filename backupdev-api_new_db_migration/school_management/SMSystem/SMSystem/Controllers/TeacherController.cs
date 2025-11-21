using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NuGet.DependencyResolver;
using OfficeOpenXml;
using SMSystem.Controllers.Helper;
using SMSystem.Entity.DatabaseContext;
//using SMSystem.Entity.Migrations;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.ModelDTO.TeacherfilterDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.Utility;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ClassInterface _classInterface;
        private readonly TeacherHelper _teacherHelper;
        private readonly ApplicationDbContext _context;
        private readonly IGenerateCode _generateCode;
        private readonly ITeacherRepository _teacherRepository;
        //private readonly IFileService _fileService;
        //private readonly SubjectInterface _subjectInterface;
        //private readonly IGenerateCode _generateCode;
        //private readonly IEmailService _emailService;
        // Cache 
        private readonly IMemoryCache _cache;
        private readonly StudentInterface _studinterface;


        public TeacherController(UserManager<Applicationuser> userManager, ApplicationDbContext context,
            IMemoryCache cache, ClassInterface classInterface, TeacherHelper teacherHelper, IFileService fileInterface,
            SubjectInterface subjectInterface, IGenerateCode generateCode, IEmailService emailService, ITeacherRepository teacherRepository,StudentInterface studinterface)
        {
            _userManager = userManager;
            _classInterface = classInterface;
            _teacherHelper = teacherHelper;
            _cache = cache;
            _context = context;
            _generateCode = generateCode;
            _teacherRepository = teacherRepository;
            _studinterface = studinterface;

            //_fileService = fileInterface;
            //_subjectInterface = subjectInterface;
            //_generateCode = generateCode;
            //_emailService = emailService;
        }

        [HttpGet("get-all-teacher/{schoolId:int}")]
        public async Task<IActionResult> GetTeachers([FromRoute] int schoolId, CancellationToken cancellationToken)
        {

            var result = await _teacherRepository.GetTeachersWithAssignedAsync(schoolId, cancellationToken);

            return Ok(result);
        }


        [HttpGet("get-teacher-details/{teacherId}")]
        public async Task<IActionResult> GetTeacher(string teacherId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Fetch the teacher and check if it exists
            var teacher = await _context.Users
                .Where(t => t.Id == teacherId && t.IsDeleted == false)
                .FirstOrDefaultAsync();

            if (teacher == null)
            {
                return NotFound(new { message = "No data found" });
            }
            // Fetch the active academic year for the teacher's school
            var activeAcademicYear = await _context.AcademicYear
                .Where(a => a.IsCurrentlyActive && a.SchoolId == teacher.SchoolId)
                .FirstOrDefaultAsync();


            // Fetch user roles
            var userRoles = await _userManager.GetRolesAsync(teacher);


            // Sequentially fetch teacher subjects, interests, and skills to avoid DbContext threading issues
            var teacherSubjectsTask = await _context.TeacherSubjects
                .Include(ts => ts.Subject)
                .Where(ts => ts.TeacherId == teacherId)
                .Select(ts => ts.ToGetTeacherSubject())
                .ToListAsync();
            var teacherInterestsTask = await _context.TeacherIntrests
                .Where(ti => ti.TeacherId == teacherId)
                .Select(ti => ti.ToGetTeacherIntrestDTO())
                .ToListAsync();
            var teacherSkillsTask = await _context.TeachersSkills
                .Where(ts => ts.TeacherId == teacherId)
                .Select(ti => ti.ToGetTeacherSkill())
                .ToListAsync();

            var teacherClass = await _context.TeacherAllocations
                .Where(c => teacherId.Contains(c.TeacherId))
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .ToListAsync();

            var teacherdepartments = await _context.Teacherdepartment
                .Where(td => teacherId.Contains(td.TeacherId))
                .Include(td => td.department)
                .ToListAsync();

            var teacheracademicstage = await _context.Teacheracademicstage
               .Where(td => teacherId.Contains(td.TeacherId))
               .Include(td => td.AcademicsStage)
               .ToListAsync();

            
            // This ensures we show the current assignment, not old ones from previous years
            var assignedClass = await _context.Assignteachers
                .Include(c => c.Class) // Including the related Class entity
                .ThenInclude(d => d.Divisions) // Including Divisions if needed
                .Where(t => t.teacher_id == teacher.Id)
                .OrderByDescending(t => t.CreatedDate) // Order by most recent first
                .Take(1) // Get only the most recent assignment
                .ToListAsync();
            var teacherWorkExperiences = await _context.TeacherWorkexperiences
            .Where(t => t.UserId == teacher.Id)
            .ToListAsync();

            string totalExperience = GetFormattedExperience(teacherWorkExperiences);


            List<GetTeacherWorkExperienceDto> experienceCertificate = await _context.TeacherWorkexperiences
                .Where(t => t.UserId == teacher.Id)
                .Select(f => new GetTeacherWorkExperienceDto
                {
                    ExperienceId = f.Id,
                    Institute = f.Institute,
                    StartDate = f.StartDate,
                    EndDate = f.EndDate,
                    ExperienceDocumentString = f.ExperienceFilePath,
                })
                .ToListAsync();
            List<teacherstudentfeedbackDto> feedbacks = await _context.ParentSuggestion
                .Where(p => p.Recipient == teacher.Id && p.feedbacktype.ToLower() == "feedback")
                .Select(p => new teacherstudentfeedbackDto
                {
                    SuggestionId = p.SuggestionId,
                    ParentId = p.ParentId,
                    ParentName = p.Parent != null
                        ? (p.Parent.FirstName +
                           (string.IsNullOrEmpty(p.Parent.MiddleName) ? "" : " " + p.Parent.MiddleName) +
                           " " + p.Parent.LastName)
                        : null,
                    StudentName = p.Parent.ParentStudents.Select(ps =>
                        ps.Student.FirstName +
                        (string.IsNullOrEmpty(ps.Student.MiddelName) ? "" : " " + ps.Student.MiddelName) +
                        " " + ps.Student.LastName).FirstOrDefault(),
                    Message = p.Message,
                    CreatedDate = p.CreatedDate,
                }).ToListAsync();

            // List<string> qualificationCertificate = await _context.TeacherCertificates
            //            .Where(t => t.TeacherId == teacher.Id && t.FilePath != null && t.CertificateType == CertificateTypeEnum.Qualification)
            //            .Select(f => f.FilePath)
            //            .ToListAsync();

            // Await each task to ensure DbContext operations are completed sequentially
            var teacherSubjects = teacherSubjectsTask;
            var teacherInterests = teacherInterestsTask;
            var teacherSkills = teacherSkillsTask;
            var teacherClasseslist = teacherClass;

            // Construct the teacher model
            var teacherModel = teacher.ToGetTeacher();
                    teacherModel.Activeacademicyear = activeAcademicYear != null
            ? $"{activeAcademicYear.StartDate:yyyy} - {activeAcademicYear.EndDate:yyyy}"
            : "Not Available";
                    teacherModel.Subjects = teacherSubjects;
                    teacherModel.department = teacherdepartments
            .Select(td => td.department.Id)
            .FirstOrDefault();

                    teacherModel.departmentname = teacherdepartments
                        .Select(td => td.department.DepartmentName)
                        .FirstOrDefault();
                    teacherModel.academicstage = teacheracademicstage
            .Select(td => td.AcademicsStage.Id)
            .FirstOrDefault();

            teacherModel.academicstagename = teacheracademicstage
                .Select(td => td.AcademicsStage.levelName)
                .FirstOrDefault();


            teacherModel.Interests = teacherInterests;
            teacherModel.Skills = teacherSkills;
            teacherModel.TeacherClasses = teacherClasseslist
                .Where(c => c.TeacherId == teacher.Id)
                .GroupBy(c => c.Class?.Name)
                .Select(g => new ClassTeacherDTO
                {
                    ClassName = g.Key,
                    Divisions = g.Select(c => c.Division?.Name).Distinct().ToList()
                })
                .ToList();

            teacherModel.AssignTeacherDto = assignedClass
                .GroupBy(at => at.Class?.Name)
                .Select(at => new ClassTeacherDTO
                {
                    ClassName = at.Key,
                    Divisions = at.Select(at => at.division?.Name).Distinct().ToList()
                }).ToList();

            teacherModel.ExperienceCertificates = experienceCertificate;
            teacherModel.TotalExperience = totalExperience;
            teacherModel.studentFeedbacks = feedbacks;
            // teacherModel.QualificationCertificates = qualificationCertificate;

            if (userRoles != null)
            {
                teacherModel.Role = string.Join(",", userRoles);
            }

            return Ok(teacherModel);
        }


        [HttpPost("create-teacher")]
        [Consumes("multipart/form-data")]
        // [SwaggerOperation(Summary = "Register new teacher to the system")]
        public async Task<IActionResult> CreateTeacher([FromForm] CreateTeacherDTO teacher)
        {
            // Deserialize the WorkExperience JSON manually

            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = GetModelStateErrors() });
            }

            var cacheKey = $"Teachers_{teacher.School_id}";
            if (teacher.DateofJoin < teacher.dob)
            {
                return BadRequest(new { message = "Date of Joining cannot be earlier than Date of Birth." });
            }


            try
            {
                // Validate teacher details
                var validationError = await _teacherHelper.ValidateTeacherAsync(teacher);
                if (validationError != null) return BadRequest(new { message = validationError });

                teacher.FirstName = teacher.FirstName.Trim();
                teacher.MiddleName = teacher.MiddleName?.Trim();
                teacher.LastName = teacher.LastName.Trim();

                // Process and save other files
                var fileSaveResult = await _teacherHelper.SaveTeacherFilesAsync(teacher);
                if (fileSaveResult.HasError) return BadRequest(new { message = fileSaveResult.ErrorMessage });

                // Convert DTO to entity and populate details
                var newTeacher = teacher.ToCreateTeacher();
                await _teacherHelper.PopulateTeacherDetailsAsync(newTeacher, teacher, fileSaveResult.Result!);

                // Create teacher in the system
                var creationResult = await _teacherHelper.CreateTeacherAccountAsync(newTeacher, teacher);
                if (!creationResult.IsSuccess) return BadRequest(new { message = creationResult.ErrorMessage });
                // Ensure department exists
                if (teacher.DepartmentId.HasValue)
                {
                    if (!await _context.Departments.AnyAsync(d => d.Id == teacher.DepartmentId))
                    {
                        return BadRequest(new { message = "Invalid Department Id." });
                    }

                    // Create link between teacher and department
                    var teacherDepartment = new Teacherdepartment
                    {
                        TeacherId = newTeacher.Id,
                        departmentId = teacher.DepartmentId.Value // Ensure CreateTeacherDTO.DepartmentId is nullable<int>
                    };


                    _context.Teacherdepartment.Add(teacherDepartment);
                    await _context.SaveChangesAsync();
                }
                if (teacher.AcademicstageId.HasValue)
                {
                    if (!await _context.AcademicsStage.AnyAsync(d => d.Id == teacher.AcademicstageId))
                    {
                        return BadRequest(new { message = "Invalid Academicstage Id." });
                    }

                    // Create link between teacher and department
                    var academic = new Teacheracademicstage
                    {
                        TeacherId = newTeacher.Id,
                        AcademicstageId = teacher.AcademicstageId.Value // Ensure CreateTeacherDTO.DepartmentId is nullable<int>
                    };

                    _context.Teacheracademicstage.Add(academic);
                    await _context.SaveChangesAsync();
                }
                School? school = await _context.Schools.FindAsync(teacher.School_id);
                if (school is null) throw new Exception("School details not found");

                // Send confirmation email asynchronously
                try
                {
                    // Run the email sending task and await its result
                    var result = await Task.Run(() =>
                        _teacherHelper.SendWelcomeEmailAsync(newTeacher, school, creationResult.GeneratedPassword));

                    // Log the email status
                    var emailLog = new EmailServiceLog
                    {
                        FromEmail = school.Email,
                        Role = "Teacher",
                        ToEmail = newTeacher.Email, // Use newTeacher.Email instead of teacher.Email
                        Description = result.message,
                        IsFail = !result.success, // Set IsFail based on the result
                        IsSent = result.success, // Set IsSent based on the result
                        SendAt = DateTime.Now
                    };

                    // Save the email log to the database
                    _context.EmailServiceLogs.Add(emailLog);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    // Log the exception if something goes wrong during email logging
                    var emailLog = new EmailServiceLog
                    {
                        FromEmail = school.Email,
                        Role = "Teacher",
                        ToEmail = newTeacher.Email, // Use newTeacher.Email instead of teacher.Email
                        Description = $"Failed to log email: {ex.Message}",
                        IsFail = true,
                        IsSent = false,
                        SendAt = DateTime.Now
                    };

                    // Save the email log to the database
                    _context.EmailServiceLogs.Add(emailLog);
                    await _context.SaveChangesAsync();

                    // Log the exception to the console or a logging service
                    Console.WriteLine($"Error logging email: {ex.Message}");
                }

                // Remove cached data
                _cache.Remove(cacheKey);

                var teacheraData = await _context.Teacher
                    .Where(t => t.Id == newTeacher.Id && t.IsDeleted == false)
                    .FirstOrDefaultAsync();

                var userRoles = await _userManager.GetRolesAsync(newTeacher);
                var teacherModel = teacheraData.ToGetTeacher();
                if (userRoles != null)
                {
                    teacherModel.Role = string.Join(",", userRoles);
                }

                var teacherSubjectsTask = await _context.TeacherSubjects
                    .Include(ts => ts.Subject)
                    .Where(ts => ts.TeacherId == newTeacher.Id)
                    .Select(ts => ts.ToGetTeacherSubject())
                    .ToListAsync();
                var teacherInterestsTask = await _context.TeacherIntrests
                    .Where(ti => ti.TeacherId == newTeacher.Id)
                    .Select(ti => ti.ToGetTeacherIntrestDTO())
                    .ToListAsync();
                var teacherSkillsTask = await _context.TeachersSkills
                    .Where(ts => ts.TeacherId == newTeacher.Id)
                    .Select(ti => ti.ToGetTeacherSkill())
                    .ToListAsync();

                // Await each task to ensure DbContext operations are completed sequentially
                var teacherSubjects = teacherSubjectsTask;
                var teacherInterests = teacherInterestsTask;
                var teacherSkills = teacherSkillsTask;

                // awaiting the tasks

                teacherModel.Subjects = teacherSubjects;
                teacherModel.Interests = teacherInterests;
                teacherModel.Skills = teacherSkills;

                return Ok(teacherModel);
            }
            catch (Exception ex)
            {
                //return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
                var inner = ex.InnerException?.Message
              ?? ex.Message;
                var deeper = ex.InnerException?.InnerException?.Message;
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = ex.Message,
                        inner = inner,
                        deeper = deeper
                    });
            }

        }

        [HttpPost("teacher-subject-assignment")]
        public async Task<IActionResult> AddSubjectTeacher([FromBody] TeacherAssignmentDto assignTeacherSubjectsDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _teacherRepository.AssignTeacher(assignTeacherSubjectsDto, cancellationToken);

            return Ok(new { message = result });
        }
        
        [HttpPost("teacher-workexperience/{teacherId}")]
        public async Task<IActionResult> AddWorkExperience([FromRoute] string teacherId,
            [FromForm] TeacherWorkexperienceDto expDtos)
        {
            try
            {
                // Fetch the teacher by ID
                Teacher teacher = await _context.Teacher.FindAsync(teacherId);
                if (teacher == null)
                {
                    return BadRequest(new { message = "Teacher details not found" });
                }

                var user = await _context.Users.FindAsync(teacherId);


                DateOnly dob = user.DOB.Value;
                DateOnly minStartDate = dob.AddYears(18); // Minimum allowed start date

                if (expDtos.StartDate < minStartDate)
                {
                    return BadRequest(new
                    { message = "Start date must be at least 18 years after the teacher's date of birth." });
                }

                if (expDtos.StartDate > expDtos.EndDate)
                {
                    return BadRequest(new { message = "Start date cannot be later than end date." });
                }

                if (expDtos.StartDate == expDtos.EndDate)
                {
                    return BadRequest(new { message = "Start date should not be same as end date." });
                }

                var alreadyWorkExperience = await _context.TeacherWorkexperiences
                    .Where(We => We.UserId == teacherId &&
                                 !(expDtos.EndDate < We.StartDate ||
                                   expDtos.StartDate > We.EndDate)) // Check for overlapping dates
                    .FirstOrDefaultAsync();

                if (alreadyWorkExperience != null)
                {
                    return BadRequest(new { message = "Work experience already exists in this date range." });
                }

                // Fetch existing work experience entries for the teacher
                var existingExperiences = await _context.TeacherWorkexperiences
                    .Where(we => we.UserId == teacherId)
                    .ToListAsync();

                // If existing entries are found, remove them
                // if (existingExperiences.Any())
                // {
                //     _context.TeacherWorkexperiences.RemoveRange(existingExperiences);
                // }

                var experienceFilesResut = await _teacherHelper.HandleworkExpericeneSave(expDtos.Document, teacher);

                // Add the new work experience entries
                var newExperiences = new TeacherWorkexperience
                {
                    UserId = teacherId,
                    Institute = expDtos.Institute,
                    StartDate = expDtos.StartDate,
                    EndDate = expDtos.EndDate,
                    // ExperienceDocumentString = expDtos.ExperienceDocumentString,
                    ExperienceFilePath =
                        $"Uploads/experience/{teacher.FirstName + teacher.LastName}/{experienceFilesResut}"
                };

                await _context.TeacherWorkexperiences.AddRangeAsync(newExperiences);

                // Save changes to the database
                await _context.SaveChangesAsync();
                var response = new
                {
                    experienceId = newExperiences.Id,
                    Institute = newExperiences.Institute,
                    StartDate = newExperiences.StartDate,
                    EndDate = newExperiences.EndDate,
                    Document = newExperiences.ExperienceFilePath,
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });

            }
        }

        [HttpPut("update-workexperience/{teacherId}/{experienceId:int}")]
        public async Task<IActionResult> UpdateWorkexperience([FromRoute] string teacherId,
            [FromRoute] int experienceId, [FromForm] UpdateTeacherWorkexperienceDto expDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            Teacher? teacher = await _context.Teacher.FindAsync(teacherId);
            if (teacher is null) return BadRequest(new { message = "Teacher not found" });
            var user = await _context.Users.FindAsync(teacherId);


            DateOnly dob = user.DOB.Value;
            DateOnly minStartDate = dob.AddYears(18); // Minimum allowed start date

            if (expDto.StartDate < minStartDate)
            {
                return BadRequest(new
                { message = "Start date must be at least 18 years after the teacher's date of birth." });
            }

            if (expDto.StartDate > expDto.EndDate)
            {
                return BadRequest(new { message = "Start date cannot be later than end date." });
            }

            if (expDto.StartDate == expDto.EndDate)
            {
                return BadRequest(new { message = "Start date should not be same as end date." });
            }


            TeacherWorkexperience? experience = await _context.TeacherWorkexperiences.FindAsync(experienceId);
            if (experience is null) return BadRequest(new { message = "Experience not found" });
            var alreadyWorkExperience = await _context.TeacherWorkexperiences
                .Where(We => We.UserId == teacherId &&
                             !(expDto.EndDate < We.StartDate || expDto.StartDate > We.EndDate) &&
                             (We.Id != experienceId)) // Check for overlapping dates
                .FirstOrDefaultAsync();
            if (alreadyWorkExperience != null)
            {
                return BadRequest(new { message = "Work experience already exists in this date range." });
            }

            experience.Institute = expDto.Institute;
            experience.StartDate = expDto.StartDate;
            experience.EndDate = expDto.EndDate;
            if (expDto.Document is not null)
            {
                var experienceFilesResut = await _teacherHelper.HandleworkExpericeneSave(expDto.Document, teacher);
                experience.ExperienceFilePath =
                    $"Uploads/experience/{teacher.FirstName + teacher.LastName}/{experienceFilesResut}";
            }

            await _context.SaveChangesAsync();
            var response = new
            {
                experienceId = experience.Id,
                Institute = experience.Institute,
                StartDate = experience.StartDate,
                EndDate = experience.EndDate,
                Document = experience.ExperienceFilePath,
            };
            return Ok(response);
        }

        [HttpDelete("remove-workexperience/{teacherId}/{experienceId:int}")]
        public async Task<IActionResult> RemoveWorkexperience([FromRoute] string teacherId,
            [FromRoute] int experienceId)
        {
            Teacher? teacher = await _context.Teacher.FindAsync(teacherId);
            if (teacher is null) return BadRequest(new { message = "Teacher not found" });

            TeacherWorkexperience? experience = await _context.TeacherWorkexperiences.FindAsync(experienceId);
            if (experience is null) return BadRequest(new { message = "Experience not found" });

            _context.TeacherWorkexperiences.Remove(experience);
            await _context.SaveChangesAsync();
            return Ok(new { message = "data removed" });
        }

        [HttpPut("update-teacher/{teacherId}")]
        public async Task<IActionResult> UpdateTeacher([FromRoute] string teacherId,
            [FromForm] UpdateTeacherDto teacherDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray();

                return BadRequest(new { message = errors });
            }

            // var cacheKey = $"Teachers_{teacherDto.School_id}";

            try
            {
                var existingTeacher = await _userManager.FindByIdAsync(teacherId) as Teacher;
                if (existingTeacher == null)
                {
                    return NotFound(new { message = "No data found" });
                }

                var cacheKey = $"Teachers_{existingTeacher.SchoolId}";

                if (teacherDto.PhoneNumber == teacherDto.AlternativeMobile)
                {
                    return BadRequest(new { message = "Phone number and alternate mobile number cannot be the same." });
                }
                var isEmailTaken = await _context.Teacher
          .AnyAsync(t => t.Id != teacherId && t.Email == teacherDto.Email);

                if (isEmailTaken)
                {
                    return BadRequest(new { message = "Email is already in use by another teacher." });
                }

                // **Check for duplicate phone number**
                var isPhoneNumberTaken = await _context.Teacher
                    .AnyAsync(t => t.Id != teacherId && t.PhoneNumber == teacherDto.PhoneNumber);

                if (isPhoneNumberTaken)
                {
                    return BadRequest(new { message = "Phone number is already in use by another teacher." });
                }

                // **Check for duplicate alternate mobile number only if it's provided**
                if (!string.IsNullOrEmpty(teacherDto.AlternativeMobile))
                {
                    var isAltMobileTaken = await _context.Teacher
                        .AnyAsync(t => t.Id != teacherId && t.AlternatePhoneNumber == teacherDto.AlternativeMobile);

                    if (isAltMobileTaken)
                    {
                        return BadRequest(new { message = "Alternate mobile number is already in use by another teacher." });
                    }
                }

                // Track if email changed
                bool emailChanged = !string.Equals(existingTeacher.Email, teacherDto.Email, StringComparison.OrdinalIgnoreCase);
                // Update basic teacher information
                _teacherHelper.UpdateTeacherDetails(existingTeacher, teacherDto);

                // Handle file uploads
                await _teacherHelper.HandleFileUploadsAsync(existingTeacher, teacherDto);

                // Update collections
                await _teacherHelper.UpdateTeacherCollectionsAsync(existingTeacher, teacherDto);

                // If email changed, update identity fields
                if (emailChanged)
                {
                    existingTeacher.Email = teacherDto.Email;
                    existingTeacher.NormalizedEmail = teacherDto.Email.ToUpper();

                    var newUserName = $"{teacherDto.Email.Split('@')[0]}_{Guid.NewGuid()}";
                    existingTeacher.UserName = newUserName;
                    existingTeacher.NormalizedUserName = newUserName.ToUpper();
                }

                await _context.SaveChangesAsync();

                var result = await _userManager.UpdateAsync(existingTeacher);
                if (result.Succeeded)
                {
                    // If email changed → reset password & send new credentials
                    if (emailChanged)
                    {
                        var newPassword = PasswordGenerator.GeneratePassword();

                        // Remove old password (if exists) and add new one
                        await _userManager.RemovePasswordAsync(existingTeacher);
                        var passResult = await _userManager.AddPasswordAsync(existingTeacher, newPassword);

                        if (passResult.Succeeded)
                        {
                            var school = await _context.Schools.FindAsync(existingTeacher.SchoolId);
                            if (school != null)
                            {
                                await _teacherHelper.SendWelcomeEmailAsync(existingTeacher, school, newPassword);
                            }
                        }

                    }
                    var updatedTeacher = await _userManager.FindByIdAsync(teacherId) as Teacher;
                    if (updatedTeacher == null) return NotFound("Teacher Not Found");

                    List<GetTeacherWorkExperienceDto> experienceCertificate = await _context.TeacherWorkexperiences
                        .Where(t => t.UserId == updatedTeacher.Id)
                        .Select(f => new GetTeacherWorkExperienceDto
                        {
                            Institute = f.Institute,
                            StartDate = f.StartDate,
                            EndDate = f.EndDate,
                            ExperienceDocumentString = f.ExperienceFilePath!,
                        })
                        .ToListAsync();

                    var convertedTeacher = updatedTeacher.ToGetTeacher();
                    convertedTeacher.ExperienceCertificates = experienceCertificate;
                    var userRoles = await _userManager.GetRolesAsync(updatedTeacher);
                    if (userRoles != null)
                    {
                        convertedTeacher.Role = string.Join(",", userRoles);
                    }

                    var teacherSubjectsTask = await _context.TeacherSubjects
                        .Include(ts => ts.Subject)
                        .Where(ts => ts.TeacherId == convertedTeacher.Id)
                        .Select(ts => ts.ToGetTeacherSubject())
                        .ToListAsync();
                    var teacherInterestsTask = await _context.TeacherIntrests
                        .Where(ti => ti.TeacherId == convertedTeacher.Id)
                        .Select(ti => ti.ToGetTeacherIntrestDTO())
                        .ToListAsync();
                    var teacherSkillsTask = await _context.TeachersSkills
                        .Where(ts => ts.TeacherId == convertedTeacher.Id)
                        .Select(ti => ti.ToGetTeacherSkill())
                        .ToListAsync();

                    // Await each task to ensure DbContext operations are completed sequentially
                    var teacherSubjects = teacherSubjectsTask;
                    var teacherInterests = teacherInterestsTask;
                    var teacherSkills = teacherSkillsTask;

                    // awaiting the tasks

                    convertedTeacher.Subjects = teacherSubjects;
                    convertedTeacher.Interests = teacherInterests;
                    convertedTeacher.Skills = teacherSkills;
                    return Ok(convertedTeacher);
                }

                _cache.Remove(cacheKey);
                return BadRequest(result.Errors);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }


        [HttpDelete("delete-teacher/{teacherId}")]
        public async Task<IActionResult> DeleteTeacher(string teacherId)
        {
            // Retrieve teacher data
            var teacher = await _context.Teacher
                .Where(t => t.Id == teacherId && !t.IsDeleted)
                .FirstOrDefaultAsync();

            if (teacher == null)
            {
                return NotFound(new { message = "No data found" });
            }

            // Check if the teacher is assigned to any classes or subjects
            var isAssignedToClasses = await _context.Assignteachers
                .AnyAsync(t => t.teacher_id == teacherId);

            var isAssignedToTeacherClasses = await _context.TeacherClasses
                .AnyAsync(c => c.TeacherId == teacherId);

            if (isAssignedToClasses || isAssignedToTeacherClasses)
            {
                return BadRequest(new
                {
                    message =
                        "This teacher is assigned to one or more classes or subjects. Please remove the teacher from related data before deleting."
                });
            }

            var cacheKey = $"Teachers_{teacher.SchoolId}";

            try
            {
                // Soft delete the teacher record
                teacher.IsDeleted = true;

                // Save changes and update cache
                await _context.SaveChangesAsync();
                _cache.Remove(cacheKey);

                return Ok(new { message = "Teacher data deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest,
                    "Unable to delete teacher record. Please remove the teacher history before proceeding with deletion.");
            }
        }


        //private string UpdateIfNotNull(string newValue, string existingValue)
        //{
        //    return !string.IsNullOrEmpty(newValue) ? newValue : existingValue;
        //}

        [HttpGet("filter-teachers")]
        public async Task<IActionResult> FilterTeachers([FromQuery] teacherfilterdto filter)
        {
            var query = _context.Teacher
                .Include(t => t.TeacherSubject)
                .ThenInclude(ts => ts.Subject)
                .Include(t => t.Assignteachers)
                .ThenInclude(at => at.Class)
                .Include(t => t.Assignteachers)
                .ThenInclude(at => at.division)
                .Where(t => t.SchoolId == filter.SchoolId) // Ensure we filter by SchoolId
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var fullName = filter.Name.Trim().ToLower();
                query = query.Where(t =>
                    (t.FirstName + " " + t.MiddleName + " " + t.LastName).Trim().ToLower().Contains(fullName));
            }

            // Apply filtering for Date of Join
            if (filter.DateOfJoin.HasValue)
            {
                query = query.Where(t => t.DateOfJoin == filter.DateOfJoin.Value);
            }

            // Apply filtering for Subject Name
            if (!string.IsNullOrWhiteSpace(filter.SubjectName))
            {
                var subjectName = filter.SubjectName.Trim().ToLower();
                query = query.Where(t => t.TeacherSubject.Any(ts => ts.Subject.Name.ToLower().Contains(subjectName)));
            }

            // Apply filtering for Class Name
            if (!string.IsNullOrWhiteSpace(filter.ClassName))
            {
                var className = filter.ClassName.Trim().ToLower();
                query = query.Where(t => t.Assignteachers.Any(at => at.Class.Name.ToLower().Contains(className)));
            }

            // Apply filtering for Division Name
            if (!string.IsNullOrWhiteSpace(filter.DivisionName))
            {
                var divisionName = filter.DivisionName.Trim().ToLower();
                query = query.Where(t => t.Assignteachers.Any(at => at.division.Name.ToLower().Contains(divisionName)));
            }

            // Get the total count before pagination
            var totalCount = await query.CountAsync();

            // Check if no teachers were found
            if (totalCount == 0)
            {
                return NotFound("No teachers found matching the provided criteria.");
            }

            // Apply pagination
            var pagedTeachers = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            // Map the result to DTOs
            var teacherDTOs = pagedTeachers.Select(t => t.ToTeacherDTO()).ToList();

            // Return paginated result
            var paginationResult = new PaginationResultDTO<filterresponsedto>
            {
                TotalCount = totalCount,
                PageSize = filter.PageSize,
                CurrentPage = filter.PageNumber,
                Items = teacherDTOs
            };

            return Ok(paginationResult);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchTeachers([FromQuery] TeacherSearchDto searchDto)
        {
            var query = _context.Teacher.AsQueryable();

            if (!string.IsNullOrEmpty(searchDto.Name))
            {
                query = query.Where(t => t.FirstName.Contains(searchDto.Name));
            }

            if (!string.IsNullOrEmpty(searchDto.TeacherCode))
            {
                query = query.Where(t => t.TeacherCodePrefix + t.TeacherCodeNumber == searchDto.TeacherCode);
            }

            if (!string.IsNullOrEmpty(searchDto.Position))
            {
                query = query.Where(t => t.Position.Contains(searchDto.Position));
            }

            if (!string.IsNullOrEmpty(searchDto.SubjectHandling))
            {
                query = query.Include(t => t.TeacherSubject) // Assuming TeacherSubjects is a navigation property
                    .Where(t => t.TeacherSubject.Any(ts => ts.Subject.Name.Contains(searchDto.SubjectHandling)));
            }

            if (!string.IsNullOrEmpty(searchDto.MobileNo))
            {
                query = query.Where(t => t.PhoneNumber.Contains(searchDto.MobileNo));
            }

            if (!string.IsNullOrEmpty(searchDto.Email))
            {
                query = query.Where(t => t.Email.Contains(searchDto.Email));
            }

            var result = await query.ToListAsync();

            return Ok(result.Select(t => t.ToGetTeacher()));
        }


        [HttpGet("teacher-classes/{teacherId}")]
        public async Task<IActionResult> TeacherClasses([FromRoute] string teacherId)
        {
            var teacherClasses = await _classInterface.TeacherClasses(teacherId);
            if (teacherClasses == null) return BadRequest(new { message = "Teacher not assigned yet" });

            var cacheKey = $"TecahersData_{teacherId}";

            var response = teacherClasses
                .GroupBy(tc => new
                {
                    TeacherId = tc.Teacher.Id,
                    TeacherName = tc.Teacher.FirstName + " " + tc.Teacher.LastName
                })
                .Select(group => new
                {
                    TeacherId = group.Key.TeacherId,
                    TeacherName = group.Key.TeacherName,
                    TeacherClasses = group.Select(tc => new
                    {
                        ClassId = tc.ClassId,
                        ClassName = tc.Class.Name,
                        DivisionId = tc.DivisionId,
                        DivisionName = tc.Division.Name
                    }).ToList()
                });

            // Cache the results for the next request
            if (teacherClasses.Any())
            {
                _cache.Set(cacheKey, response, TimeSpan.FromMinutes(5)); // Cache for 10 minutes
            }

            return Ok(response);
        }

        [HttpGet("teacher-subjects/{teacherId}")]
        public async Task<IActionResult> TeacherSubjects([FromRoute] string teacherId)
        {
            var teacherSubjects = await _context.TeacherSubjects
        .Include(ts => ts.Teacher)
        .Include(ts => ts.Subject)
        .Where(ts => ts.TeacherId == teacherId)
        .ToListAsync();

            if (!teacherSubjects.Any())
                return BadRequest(new { message = "Teacher has no subject assigned yet" });

            var cacheKey = $"TeachersData_{teacherId}";

            var firstTeacher = teacherSubjects.First().Teacher;

            var groupedResponse = new GroupedTeacherSubjectDTO
            {
                TeacherId = teacherId,
                TeacherName = $"{firstTeacher.FirstName} {firstTeacher.LastName}",
                Subjects = teacherSubjects.Select(ts => new SubjectDTO
                {
                    SubjectId = ts.subjectId,
                    SubjectName = ts.Subject.Name
                }).ToList()
            };

            _cache.Set(cacheKey, groupedResponse, TimeSpan.FromMinutes(5));

            return Ok(groupedResponse);
        }



        [HttpGet("GetteacherWorkExperience/{teacherId}")]
        public async Task<IActionResult> GetStaffWorkExperience(string teacherId)
        {
            var Teacherwork = await _context.TeacherWorkexperiences
                .Include(s => s.Teacher)
                .Where(s => s.UserId == teacherId)
                .OrderByDescending(s => s.StartDate) // Order by StartDate (latest first)
                .ToListAsync();
            if (Teacherwork == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var teacherName = Teacherwork.FirstOrDefault()?.Teacher != null
                ? $"{Teacherwork.First().Teacher.FirstName} " +
                  $"{(string.IsNullOrEmpty(Teacherwork.First().Teacher.MiddleName) ? "" : Teacherwork.First().Teacher.MiddleName + " ")}" +
                  $"{Teacherwork.First().Teacher.LastName}".Trim()
                : null;

            var response = new
            {
                teacherId = teacherId,
                teacherName = teacherName,
                Experiences = Teacherwork.Select(s => new workdetails
                {
                    ExperienceId = s.Id,
                    Institute = s.Institute,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    ExperienceDocumentString = s.ExperienceFilePath
                }).ToList()
            };

            return Ok(response);
        }
        [HttpGet("notifications-teacher/{teacherId}")]
        public async Task<IActionResult> GetNotificationsForTeacher(string teacherId)
        {
            var cutoffDate = DateTime.Now.AddDays(-30);

            var notifications = await _context.TeacherNotifications
                .Where(n => n.RecipientUserId == teacherId && n.CreatedAt >= cutoffDate)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            var studentIds = notifications
                .Where(n => n.StudentId.HasValue)
                .Select(n => n.StudentId.Value)
                .Distinct()
                .ToList();

            var students = await _context.Students
                .Where(s => studentIds.Contains(s.StudentId))
                .Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    s.ProfileImageName
                })
                .ToListAsync();

            var teacher = await _context.Teacher
                .Where(t => t.Id == teacherId)
                .Select(t => new
                {
                    t.Id,
                    t.ProfileImageName
                })
                .FirstOrDefaultAsync();

            string? teacherImage = teacher?.ProfileImageName;

            // ✅ Fetch sender images
            var senderUserIds = notifications
                .Where(n => !string.IsNullOrEmpty(n.SenderUserId))
                .Select(n => n.SenderUserId)
                .Distinct()
                .ToList();

            var parentSenders = await _context.Parents
                .Where(p => senderUserIds.Contains(p.Id))
                .Select(p => new { p.Id, p.ProfileImageName })
                .ToListAsync();

            var teacherSenders = await _context.Teacher
                .Where(t => senderUserIds.Contains(t.Id))
                .Select(t => new { t.Id, t.ProfileImageName })
                .ToListAsync();

            // ✅ Project to DTO
            var notificationDtos = notifications.Select(n =>
            {
                var student = students.FirstOrDefault(s => s.StudentId == n.StudentId);

                string studentName = student != null
                    ? string.Join(" ", new[] { student.FirstName, student.MiddelName, student.LastName }.Where(name => !string.IsNullOrWhiteSpace(name)))
                    : null;

                // ✅ Sender image logic
                string? senderImage = null;
                if (!string.IsNullOrEmpty(n.SenderUserId))
                {
                    if (n.SenderRole == "Parent")
                        senderImage = parentSenders.FirstOrDefault(p => p.Id == n.SenderUserId)?.ProfileImageName;
                    else if (n.SenderRole == "Teacher")
                        senderImage = teacherSenders.FirstOrDefault(t => t.Id == n.SenderUserId)?.ProfileImageName;
                }

                return new TeacherNotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    CreatedAt = n.CreatedAt,
                    IsRead = n.IsRead,
                    studentId = n.StudentId,
                    StudentName = studentName,
                    StudentImage = student?.ProfileImageName,
                    //TeacherImage = teacherImage,          // Can be used elsewhere
                    SenderImage = senderImage
                };
            }).ToList();

            return Ok(notificationDtos);
        }

        // Private Class

        private object GetModelStateErrors()
        {
            return ModelState
                .Where(ms => ms.Value.Errors.Count > 0)
                .Select(ms => new
                {
                    Field = ms.Key,
                    Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                })
                .ToArray();
        }
        [HttpPost("Generate-Rollnumbers-for-class")]
        public async Task<IActionResult> GenerateRollNumbers([FromBody] GenerateRollNumbersRequest request)
        {
            try
            {
                Console.WriteLine($"Received SortOption: '{request.SortOption}'");

                var students = await _context.Students
                    .Where(s => s.ClassId == request.ClassId &&
                                s.DivisionId == request.DivisionId &&
                                s.AcademicYearId == request.AcademicYearId &&
                                !s.IsDeleted)
                    .ToListAsync();

                if (!students.Any())
                {
                    throw new KeyNotFoundException("No students found for the given class, division, and academic year.");
                }

                Console.WriteLine("Before Sorting:");
                foreach (var s in students)
                {
                    Console.WriteLine($" - {s.FirstName} {s.MiddelName} {s.LastName}, Gender: {s.Gender}");
                }

                students = request.SortOption?.ToLower() switch
                {
                    "boysfirst" => students
                        .OrderBy(s => s.Gender == Gender.Male ? 0 : s.Gender == Gender.Female ? 1 : 2)
                        .ThenBy(s => s.FirstName)
                        .ToList(),

                    "girlsfirst" => students
                        .OrderBy(s => s.Gender == Gender.Female ? 0 : s.Gender == Gender.Male ? 1 : 2)
                        .ThenBy(s => s.FirstName)
                        .ToList(),

                    _ => students.OrderBy(s => s.FirstName).ToList()
                };

                Console.WriteLine("After Sorting:");
                foreach (var s in students)
                {
                    Console.WriteLine($" - {s.FirstName} {s.MiddelName} {s.LastName}, Gender: {s.Gender}");
                }

                int rollNo = 1;
                var responseList = new List<object>();

                foreach (var student in students)
                {
                    student.RollNo = rollNo;

                    responseList.Add(new
                    {
                        StudentId = student.StudentId,
                        FullName = string.Join(" ", new[] { student.FirstName, student.MiddelName, student.LastName }
                            .Where(n => !string.IsNullOrWhiteSpace(n))),
                        RollNo = rollNo
                    });

                    rollNo++;
                }
                // Save/Update sortoption
                var existingAudit = await _context.RollNoSort.FirstOrDefaultAsync(a =>
                    a.ClassId == request.ClassId &&
                    a.DivisionId == request.DivisionId &&
                    a.AcademicYearId == request.AcademicYearId);

                if (existingAudit != null)
                {
                    existingAudit.SortOption = request.SortOption ?? "default";
                    existingAudit.AssignedOn = DateTime.Now;
                }
                else
                {
                    _context.RollNoSort.Add(new RollNoSort
                    {
                        ClassId = request.ClassId,
                        DivisionId = request.DivisionId,
                        AcademicYearId = request.AcademicYearId,
                        SortOption = request.SortOption ?? "default",
                        AssignedOn = DateTime.Now
                    });
                }


                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Roll numbers assigned successfully based on the selected sort option.",
                    sortOptionUsed = request.SortOption ?? "default",
                    students = responseList
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpPut("mark-as-read/{notificationId}")]
        public async Task<IActionResult> MarkAsRead(int notificationId)
        {
            var notification = await _context.TeacherNotifications
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId);

            if (notification == null)
                return NotFound("Notification not found.");

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Notification marked as read.",
                notificationId = notification.NotificationId,
                isRead = notification.IsRead
            });
        }
        [HttpGet("unread-count/{recipientUserId}")]
        public async Task<IActionResult> GetUnreadNotificationCount(string recipientUserId)
        {
            var teacher = await _context.Users
                .FirstOrDefaultAsync(t => t.Id == recipientUserId);

            if (teacher == null)
                return NotFound("Teacher not found.");

            var count = await _context.TeacherNotifications
                .Where(n => n.RecipientUserId == recipientUserId && !n.IsRead)
                .CountAsync();

            // Build full name: First + (Middle if exists) + Last
            string teacherName = string.Join(" ", new[] {
        teacher.FirstName?.Trim(),
        string.IsNullOrWhiteSpace(teacher.MiddleName) ? null : teacher.MiddleName.Trim(),
        teacher.LastName?.Trim()
    }.Where(namePart => !string.IsNullOrWhiteSpace(namePart)));

            return Ok(new
            {
                teacherId = teacher.Id,
                teacherName,
                unreadCount = count
            });
        }
        private string GetFormattedExperience(List<TeacherWorkexperience> workExperiences)
        {
            double totalDays = 0;

            foreach (var exp in workExperiences)
            {
                DateTime start = exp.StartDate.ToDateTime(TimeOnly.MinValue);
                DateTime end = exp.EndDate.ToDateTime(TimeOnly.MinValue);

                if (end > start)
                {
                    totalDays += (end - start).TotalDays;
                }
            }

            int totalMonths = (int)Math.Round(totalDays / 30.44); // average days per month
            int years = totalMonths / 12;
            int months = totalMonths % 12;

            string yearPart = years > 0 ? $"{years} year{(years > 1 ? "s" : "")}" : "";
            string monthPart = months > 0 ? $"{months} month{(months > 1 ? "s" : "")}" : "";

            if (!string.IsNullOrEmpty(yearPart) && !string.IsNullOrEmpty(monthPart))
                return $"{yearPart} {monthPart}";
            return yearPart + monthPart;
        }

        [HttpDelete("delete-notification-teacher/{notificationId}")]
        public async Task<IActionResult> DeleteNotification(int notificationId)
        {
            var notification = await _context.TeacherNotifications.FindAsync(notificationId);

            if (notification == null)
            {
                return NotFound(new { message = "Notification not found." });
            }

            _context.TeacherNotifications.Remove(notification);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Notification deleted successfully." });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportTeachersToExcel([FromQuery] int schoolId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            const string TeacherRoleName = "Teacher";
            var teacherIds = (await _userManager.GetUsersInRoleAsync(TeacherRoleName))
    .OfType<Teacher>()
    .Where(t => t.SchoolId == schoolId && !t.IsDeleted)
    .Select(t => t.Id)
    .ToList();
            Console.WriteLine("Filtered Teacher IDs from UserManager:");
            foreach (var id in teacherIds)
            {
                Console.WriteLine($"TeacherId: {id}");
            }
            var teachers = await _context.Teacher
                .Where(t => teacherIds.Contains(t.Id)) // ✅ this ensures only active teachers
                .Include(t => t.TeacherSubject).ThenInclude(ts => ts.Subject)
                .Include(t => t.TeacherSkills)
                .Include(t => t.TeacherIntrests)
                .Include(t => t.TeacherWorkexperiences)
                .Include(t => t.TeacherAllocation).ThenInclude(a => a.Class)
                .Include(t => t.TeacherAllocation).ThenInclude(a => a.Division)
                .Include(t => t.Assignteachers).ThenInclude(a => a.Class)
                .Include(t => t.Assignteachers).ThenInclude(a => a.division)
                .Include(t => t.Teacheracademicstage).ThenInclude(a => a.AcademicsStage)
                .Include(t => t.Teacherdepartments).ThenInclude(a => a.department)

                .ToListAsync();

            foreach (var teacher in teachers)
            {
                Console.WriteLine($"Teacher: {teacher.FirstName} {teacher.LastName}, IsDeleted: {teacher.IsDeleted}");
            }

            Console.WriteLine($"Total teachers returned: {teachers.Count}");
            var deletedInList = teachers.Where(t => t.IsDeleted).ToList();
            Console.WriteLine($"Number of deleted teachers in the list: {deletedInList.Count}");

            foreach (var d in deletedInList)
            {
                Console.WriteLine($"[DELETED] {d.FirstName} {d.LastName}, ID: {d.Id}");
            }

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Teachers");

            // Header row
            string[] headers = {
           "S.No", "Full Name", "Email", "Phone Number", "Gender", "Date of Birth","Date Of Joining",
            "Address", "State", "City", "Pincode", "Job Type",
             "Qualification", "Marital Status","Department","AcademicStage",
            "Subjects Handling", "Skills/Talent",  "Class Takings","Class Teacher Of", "Work Experience"
        };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
            }
            // Data rows

            int row = 2;
            int serial = 1;
            foreach (var t in teachers)
            {
                int col = 1;
                worksheet.Cells[row, col++].Value = serial++;
                worksheet.Cells[row, 2].Value = $"{t.FirstName} {(string.IsNullOrWhiteSpace(t.MiddleName) ? "" : t.MiddleName + " ")}{t.LastName}";

                //worksheet.Cells[row, 3].Value = $"{t.TeacherCodePrefix}{t.TeacherCodeNumber}";
                worksheet.Cells[row, 3].Value = t.Email;
                worksheet.Cells[row, 4].Value = t.PhoneNumber;
                worksheet.Cells[row, 5].Value = t.Gender?.ToString();
                worksheet.Cells[row, 6].Value = t.DOB.ToString();
                worksheet.Cells[row, 7].Value = t.DateOfJoin.ToString();
                worksheet.Cells[row, 8].Value = t.Address;
                worksheet.Cells[row, 9].Value = t.State;
                worksheet.Cells[row, 10].Value = t.City;
                worksheet.Cells[row, 11].Value = t.PinCode;
                worksheet.Cells[row, 12].Value = t.JobType != null
     ? System.Text.RegularExpressions.Regex.Replace(t.JobType.ToString(), "(\\B[A-Z])", " $1")
     : "";

                worksheet.Cells[row, 13].Value = t.HighestQualification;
                worksheet.Cells[row, 14].Value = t.MaritalStatus?.ToString();
                worksheet.Cells[row, 15].Value = string.Join(", ", t.Teacherdepartments?.Select(s => s.department.DepartmentName) ?? []);
                worksheet.Cells[row, 16].Value = string.Join(", ", t.Teacheracademicstage?.Select(s => s.AcademicsStage.levelName) ?? []);
                //worksheet.Cells[row, 16].Value = string.Join(", ", t.TeacherSubject?.Select(s => s.Subject.Name) ?? []);
                worksheet.Cells[row, 17].Value = string.Join(", ",
    t.TeacherSubject?.Select(s =>
    {
        var subj = s.Subject;
        if (subj == null) return "";

        // Determine extra text
        string extra = "";
        if (subj.SubjectType.HasValue)
        {
            // Only show Practical, ignore Core
            if (subj.SubjectType.Value.ToString().Equals("Practical", StringComparison.OrdinalIgnoreCase))
                extra = $" ({subj.SubjectType.Value})";
        }
        else if (subj.categorysubject.HasValue)
        {
            // Only show Practical, ignore Core
            if (subj.categorysubject.Value.ToString().Equals("Practical", StringComparison.OrdinalIgnoreCase))
                extra = $" ({subj.categorysubject.Value})";
        }

        return $"{subj.Name}{extra}";
    }) ?? Array.Empty<string>());


                worksheet.Cells[row, 18].Value = string.Join(", ", t.TeacherSkills?.Select(s => s.Title) ?? []);
                //worksheet.Cells[row, 16].Value = string.Join(", ", t.TeacherIntrests?.Select(i => i.Name) ?? []);
                worksheet.Cells[row, 19].Value = string.Join("; ",
      t.TeacherAllocation?
          .Select(a => $"{a.Class.Name}-{a.Division.Name}")
          .Distinct() ?? []);

                worksheet.Cells[row, 20].Value = string.Join("; ", t.Assignteachers?
    .Select(a => $"{a.Class.Name}-{a.division.Name}")
    .Distinct() ?? []);
                worksheet.Cells[row, 21].Value = string.Join("; ", t.TeacherWorkexperiences?.Select(w => $"{w.Institute} ({w.StartDate} to {w.EndDate})") ?? []);

                row++;
            }

            worksheet.Cells.AutoFitColumns();

            var fileBytes = package.GetAsByteArray();
            var fileName = $"Teachers_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        [HttpGet("download-import-template")]
        public async Task<IActionResult> DownloadImportTemplate([FromQuery] int schoolId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("TeacherImport");

            // Define headers and which ones are required
            var headers = new (string Title, bool IsRequired)[]
            {
        ("First Name", true), ("Middle Name", false), ("Last Name", true), ("Email", true), ("Mobile", true),
        ("Gender", true), ("Date of Birth(DD-MM-YYYY) ", true), ("Date of Join", true), ("Address", false), ("State", false),
        ("City", false), ("Pincode", false), ("Job Type", true),
        ("Qualification", true), ("Marital Status", true),
        ("Profile Image File Name", false), ("Resume File Name", false), ("Qualification Certificate File Name", false),
        ("Department",true),("AcademicStage",false),
        ("Subject", true), ("TeacherSkills", false),
        ("Work Experience 1 - Institute Name", false), ("Work Experience 1 - Start Date (DD-MM-YYYY)", false),
        ("Work Experience 1 - End Date (DD-MM-YYYY)", false), ("Work Experience 1 - Certificate File Name", false),
        ("Work Experience 2 - Institute Name", false), ("Work Experience 2 - Start Date (DD-MM-YYYY)", false),
        ("Work Experience 2 - End Date (DD-MM-YYYY)", false), ("Work Experience 2 - Certificate File Name", false)
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Style.Font.Bold = true;

                if (headers[i].IsRequired)
                {
                    // Set header text using rich text formatting
                    cell.RichText.Add(headers[i].Title);
                    var redStar = cell.RichText.Add(" *");
                    redStar.Color = Color.Red;
                }
                else
                {
                    cell.Value = headers[i].Title;
                }

                worksheet.Column(i + 1).AutoFit();
            }
            //worksheet.Cells[2, 7].Value = "DD-MM-YYYY"; // Date of Birth (G)
            //worksheet.Cells[2, 8].Value = "DD-MM-YYYY"; // Date of Join (H)
            // Freeze top row
            worksheet.View.FreezePanes(2, 1);

            int startRow = 2;
            int endRow = 101;

            // Gender dropdown (F = 6)
            var genderValues = Enum.GetNames(typeof(Gender));
            var genderValidation = worksheet.DataValidations.AddListValidation($"F{startRow}:F{endRow}");
            foreach (var gender in genderValues)
                genderValidation.Formula.Values.Add(gender);

            // Job Type dropdown (M = 13)
            var jobTypeValues = Enum.GetNames(typeof(JobType));
            var jobTypeValidation = worksheet.DataValidations.AddListValidation($"M{startRow}:M{endRow}");
            foreach (var jobType in jobTypeValues)
                jobTypeValidation.Formula.Values.Add(jobType);

            // Marital Status dropdown (O = 15)
            var maritalStatusValues = Enum.GetNames(typeof(MaritalStatus));
            var maritalStatusValidation = worksheet.DataValidations.AddListValidation($"O{startRow}:O{endRow}");
            foreach (var status in maritalStatusValues)
                maritalStatusValidation.Formula.Values.Add(status);

            // Subject dropdown (U = 21)
            var subjectList = await _context.Subject
          .Where(s => s.SchoolId == schoolId)
          .Select(s => s.Name)
          .Distinct()
          .ToListAsync();

            var lookupSheet = package.Workbook.Worksheets.Add("Lookups");
            for (int i = 0; i < subjectList.Count; i++)
            {
                lookupSheet.Cells[i + 1, 1].Value = subjectList[i];
            }

            var subjectRange = lookupSheet.Cells[1, 1, subjectList.Count, 1];
            var namedRange = package.Workbook.Names.Add("SubjectList", subjectRange);
            namedRange.Worksheet.Hidden = eWorkSheetHidden.Hidden;

            // 🔹 AcademicStage dropdown (T = 20)
            var academicStages = await _context.AcademicsStage
     .Where(a => a.schoolId == schoolId)
     .Select(a => new { a.Id, a.levelName })
     .Distinct()
     .ToListAsync();

            for (int i = 0; i < academicStages.Count; i++)
                lookupSheet.Cells[i + 1, 2].Value = academicStages[i].levelName;

            package.Workbook.Names.Add("AcademicStageList", lookupSheet.Cells[1, 2, academicStages.Count, 2]);

            int subjectStartCol = 4; // Start from column D in Lookups
            int subjectCol = subjectStartCol;

            foreach (var stage in academicStages)
            {
                var stageSubjects = await _context.Subject
                    .Where(s => s.SchoolId == schoolId && s.academicstageId == stage.Id)
                    .Select(s => s.Name)
                    .Distinct()
                    .ToListAsync();

                if (stageSubjects.Any())
                {
                    string validStageName = MakeValidExcelName(stage.levelName);

                    for (int i = 0; i < stageSubjects.Count; i++)
                        lookupSheet.Cells[i + 1, subjectCol].Value = stageSubjects[i];

                    // Create named range with stage name
                    package.Workbook.Names.Add(validStageName, lookupSheet.Cells[1, subjectCol, stageSubjects.Count, subjectCol]);
                    subjectCol++;
                }
            }


            // 🔹 Department dropdown ( S= 20)
            var departments = await _context.Departments
                .Where(d => d.schoolId == schoolId)
                .Select(d => d.DepartmentName)
                .Distinct()
                .ToListAsync();

            for (int i = 0; i < departments.Count; i++)
                lookupSheet.Cells[i + 1, 3].Value = departments[i];

            package.Workbook.Names.Add("DepartmentList", lookupSheet.Cells[1, 3, departments.Count, 3]);


            // Apply 
            var stateCityMap = new Dictionary<string, List<string>>
{
    { "Tamil Nadu", new List<string> {  "Chennai",
    "Coimbatore",
    "Madurai",
    "Tiruchirappalli",
    "Salem",
    "Tirunelveli",
    "Tiruppur",
    "Ranipet",
    "Nagercoil",
    "Thanjavur",
    "Vellore",
    "Kancheepuram",
    "Erode",
    "Tiruvannamalai",
    "Pollachi",
    "Rajapalayam",
    "Sivakasi",
    "Pudukkottai",
    "Neyveli (TS)",
    "Nagapattinam",
    "Viluppuram",
    "Tiruchengode",
    "Vaniyambadi",
    "Theni Allinagaram",
    "Udhagamandalam",
    "Aruppukkottai",
    "Paramakudi",
    "Arakkonam",
    "Virudhachalam",
    "Srivilliputhur",
    "Tindivanam",
    "Virudhunagar",
    "Karur",
    "Valparai",
    "Sankarankovil",
    "Tenkasi",
    "Palani",
    "Pattukkottai",
    "Tirupathur",
    "Ramanathapuram",
    "Udumalaipettai",
    "Gobichettipalayam",
    "Thiruvarur",
    "Thiruvallur",
    "Panruti",
    "Namakkal",
    "Thirumangalam",
    "Vikramasingapuram",
    "Nellikuppam",
    "Rasipuram",
    "Tiruttani",
    "Nandivaram-Guduvancheri",
    "Periyakulam",
    "Pernampattu",
    "Vellakoil",
    "Sivaganga",
    "Vadalur",
    "Rameshwaram",
    "Tiruvethipuram",
    "Perambalur",
    "Usilampatti",
    "Vedaranyam",
    "Sathyamangalam",
    "Puliyankudi",
    "Nanjikottai",
    "Thuraiyur",
    "Sirkali",
    "Tiruchendur",
    "Periyasemur",
    "Sattur",
    "Vandavasi",
    "Tharamangalam",
    "Tirukkoyilur",
    "Oddanchatram",
    "Palladam",
    "Vadakkuvalliyur",
    "Tirukalukundram",
    "Uthamapalayam",
    "Surandai",
    "Sankari",
    "Shenkottai",
    "Vadipatti",
    "Sholingur",
    "Tirupathur",
    "Manachanallur",
    "Viswanatham",
    "Polur",
    "Panagudi",
    "Uthiramerur",
    "Thiruthuraipoondi",
    "Pallapatti",
    "Ponneri",
    "Lalgudi",
    "Natham",
    "Unnamalaikadai",
    "P.N.Patti",
    "Tharangambadi",
    "Tittakudi",
    "Pacode",
    "O' Valley",
    "Suriyampalayam",
    "Sholavandan",
    "Thammampatti",
    "Namagiripettai",
    "Peravurani",
    "Parangipettai",
    "Pudupattinam",
    "Pallikonda",
    "Sivagiri",
    "Punjaipugalur",
    "Padmanabhapuram",
    "Thirupuvanam" } },
    { "Kerala", new List<string> {  "Thiruvananthapuram",
    "Kozhikode",
    "Kochi",
    "Kollam",
    "Thrissur",
    "Kannur",
    "Alappuzha",
    "Kottayam",
    "Palakkad",
    "Manjeri",
    "Thalassery",
    "Thrippunithura",
    "Ponnani",
    "Vatakara",
    "Kanhangad",
    "Payyanur",
    "Koyilandy",
    "Parappanangadi",
    "Kalamassery",
    "Kodungallur",
    "Neyyattinkara",
    "Tanur",
    "Kayamkulam",
    "Malappuram",
    "Guruvayur",
    "Thrikkakkara",
    "Irinjalakuda",
    "Wadakkancherry",
    "Nedumangad",
    "Kondotty",
    "Tirurangadi",
    "Tirur",
    "Panoor",
    "Kasaragod",
    "Feroke",
    "Kunnamkulam",
    "Ottappalam",
    "Thiruvalla",
    "Thodupuzha",
    "Perinthalmanna",
    "Karunagappalli",
    "Chalakudy",
    "Payyoli",
    "Koduvally",
    "Mananthavady",
    "Changanassery",
    "Mattanur",
    "Punalur",
    "Nilambur",
    "Cherthala",
    "Sultan Bathery",
    "Maradu",
    "Kottakkal",
    "Taliparamba",
    "Shornur",
    "Pandalam",
    "Kattappana",
    "Cherpulassery",
    "Mukkam",
    "Iritty",
    "Valanchery",
    "Varkala",
    "Nileshwaram",
    "Chavakkad",
    "Kothamangalam",
    "Pathanamthitta",
    "Attingal",
    "Paravur",
    "Ramanattukara",
    "Mannarkkad",
    "Erattupetta",
    "Sreekandapuram",
    "Angamaly",
    "Chittur-Thathamangalam",
    "Kalpetta",
    "North Paravur",
    "Haripad",
    "Muvattupuzha",
    "Kottarakara",
    "Kuthuparamba",
    "Adoor",
    "Pattambi",
    "Anthoor",
    "Perumbavoor",
    "Piravom",
    "Ettumanoor",
    "Mavelikkara",
    "Eloor",
    "Chengannur",
    "Vaikom",
    "Aluva",
    "Pala",
    "Koothattukulam" } },
    { "Karnataka", new List<string> {
    "Bengaluru",
    "Hubli-Dharwad",
    "Belagavi",
    "Mangaluru",
    "Davanagere",
    "Ballari",
    "Mysore",
    "Tumkur",
    "Shivamogga",
    "Raayachuru",
    "Robertson Pet",
    "Kolar",
    "Mandya",
    "Udupi",
    "Chikkamagaluru",
    "Karwar",
    "Ranebennuru",
    "Ranibennur",
    "Ramanagaram",
    "Gokak",
    "Yadgir",
    "Rabkavi Banhatti",
    "Shahabad",
    "Sirsi",
    "Sindhnur",
    "Tiptur",
    "Arsikere",
    "Nanjangud",
    "Sagara",
    "Sira",
    "Puttur",
    "Athni",
    "Mulbagal",
    "Surapura",
    "Siruguppa",
    "Mudhol",
    "Sidlaghatta",
    "Shahpur",
    "Saundatti-Yellamma",
    "Wadi",
    "Manvi",
    "Nelamangala",
    "Lakshmeshwar",
    "Ramdurg",
    "Nargund",
    "Tarikere",
    "Malavalli",
    "Savanur",
    "Lingsugur",
    "Vijayapura",
    "Sankeshwara",
    "Madikeri",
    "Talikota",
    "Sedam",
    "Shikaripur",
    "Mahalingapura",
    "Mudalagi",
    "Muddebihal",
    "Pavagada",
    "Malur",
    "Sindhagi",
    "Sanduru",
    "Afzalpur",
    "Maddur",
    "Madhugiri",
    "Tekkalakote",
    "Terdal",
    "Mudabidri",
    "Magadi",
    "Navalgund",
    "Shiggaon",
    "Shrirangapattana",
    "Sindagi",
    "Sakaleshapura",
    "Srinivaspur",
    "Ron",
    "Mundargi",
    "Sadalagi",
    "Piriyapatna",
    "Adyar"
  } },
    { "Maharashtra", new List<string> {"Mumbai",
    "Pune",
    "Nagpur",
    "Thane",
    "Nashik",
    "Kalyan-Dombivali",
    "Vasai-Virar",
    "Solapur",
    "Mira-Bhayandar",
    "Bhiwandi",
    "Amravati",
    "Nanded-Waghala",
    "Sangli",
    "Malegaon",
    "Akola",
    "Latur",
    "Dhule",
    "Ahmednagar",
    "Ichalkaranji",
    "Parbhani",
    "Panvel",
    "Yavatmal",
    "Achalpur",
    "Osmanabad",
    "Nandurbar",
    "Satara",
    "Wardha",
    "Udgir",
    "Aurangabad",
    "Amalner",
    "Akot",
    "Pandharpur",
    "Shrirampur",
    "Parli",
    "Washim",
    "Ambejogai",
    "Manmad",
    "Ratnagiri",
    "Uran Islampur",
    "Pusad",
    "Sangamner",
    "Shirpur-Warwade",
    "Malkapur",
    "Wani",
    "Lonavla",
    "Talegaon Dabhade",
    "Anjangaon",
    "Umred",
    "Palghar",
    "Shegaon",
    "Ozar",
    "Phaltan",
    "Yevla",
    "Shahade",
    "Vita",
    "Umarkhed",
    "Warora",
    "Pachora",
    "Tumsar",
    "Manjlegaon",
    "Sillod",
    "Arvi",
    "Nandura",
    "Vaijapur",
    "Wadgaon Road",
    "Sailu",
    "Murtijapur",
    "Tasgaon",
    "Mehkar",
    "Yawal",
    "Pulgaon",
    "Nilanga",
    "Wai",
    "Umarga",
    "Paithan",
    "Rahuri",
    "Nawapur",
    "Tuljapur",
    "Morshi",
    "Purna",
    "Satana",
    "Pathri",
    "Sinnar",
    "Uchgaon",
    "Uran",
    "Pen",
    "Karjat",
    "Manwath",
    "Partur",
    "Sangole",
    "Mangrulpir",
    "Risod",
    "Shirur",
    "Savner",
    "Sasvad",
    "Pandharkaoda",
    "Talode",
    "Shrigonda",
    "Shirdi",
    "Raver",
    "Mukhed",
    "Rajura",
    "Vadgaon Kasba",
    "Tirora",
    "Mahad",
    "Lonar",
    "Sawantwadi",
    "Pathardi",
    "Pauni",
    "Ramtek",
    "Mul",
    "Soyagaon",
    "Mangalvedhe",
    "Narkhed",
    "Shendurjana",
    "Patur",
    "Mhaswad",
    "Loha",
    "Nandgaon",
    "Warud" } },
    { "Delhi", new List<string> { "Delhi", "New Delhi" } },
                {"Goa",new List<string> { "Marmagao", "Panaji", "Margao", "Mapusa" } },
                {  "Andaman and Nicobar Islands",new List<string>{"Port Blair"} },
                {"Haryana" ,new List<string>{ "Faridabad",
    "Gurgaon",
    "Hisar",
    "Rohtak",
    "Panipat",
    "Karnal",
    "Sonipat",
    "Yamunanagar",
    "Panchkula",
    "Bhiwani",
    "Bahadurgarh",
    "Jind",
    "Sirsa",
    "Thanesar",
    "Kaithal",
    "Palwal",
    "Rewari",
    "Hansi",
    "Narnaul",
    "Fatehabad",
    "Gohana",
    "Tohana",
    "Narwana",
    "Mandi Dabwali",
    "Charkhi Dadri",
    "Shahbad",
    "Pehowa",
    "Samalkha",
    "Pinjore",
    "Ladwa",
    "Sohna",
    "Safidon",
    "Taraori",
    "Mahendragarh",
    "Ratia",
    "Rania","Sarsod"}},
                {  "Madhya Pradesh",new List<string>{ "Indore",
    "Bhopal",
    "Jabalpur",
    "Gwalior",
    "Ujjain",
    "Sagar",
    "Ratlam",
    "Satna",
    "Murwara (Katni)",
    "Morena",
    "Singrauli",
    "Rewa",
    "Vidisha",
    "Ganjbasoda",
    "Shivpuri",
    "Mandsaur",
    "Neemuch",
    "Nagda",
    "Itarsi",
    "Sarni",
    "Sehore",
    "Mhow Cantonment",
    "Seoni",
    "Balaghat",
    "Ashok Nagar",
    "Tikamgarh",
    "Shahdol",
    "Pithampur",
    "Alirajpur",
    "Mandla",
    "Sheopur",
    "Shajapur",
    "Panna",
    "Raghogarh-Vijaypur",
    "Sendhwa",
    "Sidhi",
    "Pipariya",
    "Shujalpur",
    "Sironj",
    "Pandhurna",
    "Nowgong",
    "Mandideep",
    "Sihora",
    "Raisen",
    "Lahar",
    "Maihar",
    "Sanawad",
    "Sabalgarh",
    "Umaria",
    "Porsa",
    "Narsinghgarh",
    "Malaj Khand",
    "Sarangpur",
    "Mundi",
    "Nepanagar",
    "Pasan",
    "Mahidpur",
    "Seoni-Malwa",
    "Rehli",
    "Manawar",
    "Rahatgarh",
    "Panagar",
    "Wara Seoni",
    "Tarana",
    "Sausar",
    "Rajgarh",
    "Niwari",
    "Mauganj",
    "Manasa",
    "Nainpur",
    "Prithvipur",
    "Sohagpur",
    "Nowrozabad (Khodargama)",
    "Shamgarh",
    "Maharajpur",
    "Multai",
    "Pali",
    "Pachore",
    "Rau",
    "Mhowgaon",
    "Vijaypur",
    "Narsinghgarh"} },
                {"Jharkhand",new List<string>{"Dhanbad",
    "Ranchi",
    "Jamshedpur",
    "Bokaro Steel City",
    "Deoghar",
    "Phusro",
    "Adityapur",
    "Hazaribag",
    "Giridih",
    "Ramgarh",
    "Jhumri Tilaiya",
    "Saunda",
    "Sahibganj",
    "Medininagar (Daltonganj)",
    "Chaibasa",
    "Chatra",
    "Gumia",
    "Dumka",
    "Madhupur",
    "Chirkunda",
    "Pakaur",
    "Simdega",
    "Musabani",
    "Mihijam",
    "Patratu",
    "Lohardaga",
    "Tenu dam-cum-Kathhara"
} },{"Mizoram",new List<string>{"Aizawl", "Lunglei", "Saiha"}},
                {"Nagaland",new List<string>{"Dimapur",
    "Kohima",
    "Zunheboto",
    "Tuensang",
    "Wokha",
    "Mokokchung"} },
                {"Himachal Pradesh",new List<string>{"Shimla",
    "Mandi",
    "Solan",
    "Nahan",
    "Sundarnagar",
    "Palampur",
    "Kullu"} },
                {  "Tripura",new List<string>{"Agartala",
    "Udaipur",
    "Dharmanagar",
    "Pratapgarh",
    "Kailasahar",
    "Belonia",
    "Khowai"} },
                { "Andhra Pradesh",new List<string>{ "Visakhapatnam",
    "Vijayawada",
    "Guntur",
    "Nellore",
    "Kurnool",
    "Rajahmundry",
    "Kakinada",
    "Tirupati",
    "Anantapur",
    "Kadapa",
    "Vizianagaram",
    "Eluru",
    "Ongole",
    "Nandyal",
    "Machilipatnam",
    "Adoni",
    "Tenali",
    "Chittoor",
    "Hindupur",
    "Proddatur",
    "Bhimavaram",
    "Madanapalle",
    "Guntakal",
    "Dharmavaram",
    "Gudivada",
    "Srikakulam",
    "Narasaraopet",
    "Rajampet",
    "Tadpatri",
    "Tadepalligudem",
    "Chilakaluripet",
    "Yemmiganur",
    "Kadiri",
    "Chirala",
    "Anakapalle",
    "Kavali",
    "Palacole",
    "Sullurpeta",
    "Tanuku",
    "Rayachoti",
    "Srikalahasti",
    "Bapatla",
    "Naidupet",
    "Nagari",
    "Gudur",
    "Vinukonda",
    "Narasapuram",
    "Nuzvid",
    "Markapur",
    "Ponnur",
    "Kandukur",
    "Bobbili",
    "Rayadurg",
    "Samalkot",
    "Jaggaiahpet",
    "Tuni",
    "Amalapuram",
    "Bheemunipatnam",
    "Venkatagiri",
    "Sattenapalle",
    "Pithapuram",
    "Palasa Kasibugga",
    "Parvathipuram",
    "Macherla",
    "Gooty",
    "Salur",
    "Mandapeta",
    "Jammalamadugu",
    "Peddapuram",
    "Punganur",
    "Nidadavole",
    "Repalle",
    "Ramachandrapuram",
    "Kovvur",
    "Tiruvuru",
    "Uravakonda",
    "Narsipatnam",
    "Yerraguntla",
    "Pedana",
    "Puttur",
    "Renigunta",
    "Rajam",
    "Srisailam Project (Right Flank Colony) Township" } },
                { "Punjab",new List<string>{
    "Ludhiana",
    "Patiala",
    "Amritsar",
    "Jalandhar",
    "Bathinda",
    "Pathankot",
    "Hoshiarpur",
    "Batala",
    "Moga",
    "Malerkotla",
    "Khanna",
    "Mohali",
    "Barnala",
    "Firozpur",
    "Phagwara",
    "Kapurthala",
    "Zirakpur",
    "Kot Kapura",
    "Faridkot",
    "Muktsar",
    "Rajpura",
    "Sangrur",
    "Fazilka",
    "Gurdaspur",
    "Kharar",
    "Gobindgarh",
    "Mansa",
    "Malout",
    "Nabha",
    "Tarn Taran",
    "Jagraon",
    "Sunam",
    "Dhuri",
    "Firozpur Cantt.",
    "Sirhind Fatehgarh Sahib",
    "Rupnagar",
    "Jalandhar Cantt.",
    "Samana",
    "Nawanshahr",
    "Rampura Phul",
    "Nangal",
    "Nakodar",
    "Zira",
    "Patti",
    "Raikot",
    "Longowal",
    "Urmar Tanda",
    "Morinda, India",
    "Phillaur",
    "Pattran",
    "Qadian",
    "Sujanpur",
    "Mukerian",
    "Talwara"
 } },{ "Chandigarh",new List<string>{"Chandigarh"}},
                {"Rajasthan",new List<string>{"Jaipur",
    "Jodhpur",
    "Bikaner",
    "Udaipur",
    "Ajmer",
    "Bhilwara",
    "Alwar",
    "Bharatpur",
    "Pali",
    "Barmer",
    "Sikar",
    "Tonk",
    "Sadulpur",
    "Sawai Madhopur",
    "Nagaur",
    "Makrana",
    "Sujangarh",
    "Sardarshahar",
    "Ladnu",
    "Ratangarh",
    "Nokha",
    "Nimbahera",
    "Suratgarh",
    "Rajsamand",
    "Lachhmangarh",
    "Rajgarh (Churu)",
    "Nasirabad",
    "Nohar",
    "Phalodi",
    "Nathdwara",
    "Pilani",
    "Merta City",
    "Sojat",
    "Neem-Ka-Thana",
    "Sirohi",
    "Pratapgarh",
    "Rawatbhata",
    "Sangaria",
    "Lalsot",
    "Pilibanga",
    "Pipar City",
    "Taranagar",
    "Vijainagar, Ajmer",
    "Sumerpur",
    "Sagwara",
    "Ramganj Mandi",
    "Lakheri",
    "Udaipurwati",
    "Losal",
    "Sri Madhopur",
    "Ramngarh",
    "Rawatsar",
    "Rajakhera",
    "Shahpura",
    "Shahpura",
    "Raisinghnagar",
    "Malpura",
    "Nadbai",
    "Sanchore",
    "Nagar",
    "Rajgarh (Alwar)",
    "Sheoganj",
    "Sadri",
    "Todaraisingh",
    "Todabhim",
    "Reengus",
    "Rajaldesar",
    "Sadulshahar",
    "Sambhar",
    "Prantij",
    "Mount Abu",
    "Mangrol",
    "Phulera",
    "Mandawa",
    "Pindwara",
    "Mandalgarh",
    "Takhatgarh"} },
                {"Assam",new List<string>{"Guwahati",
    "Silchar",
    "Dibrugarh",
    "Nagaon",
    "Tinsukia",
    "Jorhat",
    "Bongaigaon City",
    "Dhubri",
    "Diphu",
    "North Lakhimpur",
    "Tezpur",
    "Karimganj",
    "Sibsagar",
    "Goalpara",
    "Barpeta",
    "Lanka",
    "Lumding",
    "Mankachar",
    "Nalbari",
    "Rangia",
    "Margherita",
    "Mangaldoi",
    "Silapathar",
    "Mariani",
    "Marigaon"} },
                {
  "Odisha",new List<string>{"Bhubaneswar",
    "Cuttack",
    "Raurkela",
    "Brahmapur",
    "Sambalpur",
    "Puri",
    "Baleshwar Town",
    "Baripada Town",
    "Bhadrak",
    "Balangir",
    "Jharsuguda",
    "Bargarh",
    "Paradip",
    "Bhawanipatna",
    "Dhenkanal",
    "Barbil",
    "Kendujhar",
    "Sunabeda",
    "Rayagada",
    "Jatani",
    "Byasanagar",
    "Kendrapara",
    "Rajagangapur",
    "Parlakhemundi",
    "Talcher",
    "Sundargarh",
    "Phulabani",
    "Pattamundai",
    "Titlagarh",
    "Nabarangapur",
    "Soro",
    "Malkangiri",
    "Rairangpur",
    "Tarbha"} },
                {"Chhattisgarh",new List<string>{
    "Raipur",
    "Bhilai Nagar",
    "Korba",
    "Bilaspur",
    "Durg",
    "Rajnandgaon",
    "Jagdalpur",
    "Raigarh",
    "Ambikapur",
    "Mahasamund",
    "Dhamtari",
    "Chirmiri",
    "Bhatapara",
    "Dalli-Rajhara",
    "Naila Janjgir",
    "Tilda Newra",
    "Mungeli",
    "Manendragarh",
    "Sakti"
 } },
                {"Jammu and Kashmir",new List<string>{"Srinagar",
    "Jammu",
    "Baramula",
    "Anantnag",
    "Sopore",
    "KathUrban Agglomeration",
    "Rajauri",
    "Punch",
    "Udhampur"} },{"Manipur",new List<string>{"Imphal", "Thoubal", "Lilong", "Mayang Imphal"}},{"Dadra and Nagar Haveli",new List<string>{"Silvassa"}},
                {"Puducherry",new List<string>{ "Pondicherry", "Karaikal", "Yanam", "Mahe" } },
                { "Uttarakhand",new List<string>{"Dehradun",
    "Hardwar",
    "Haldwani-cum-Kathgodam",
    "Srinagar",
    "Kashipur",
    "Roorkee",
    "Rudrapur",
    "Rishikesh",
    "Ramnagar",
    "Pithoragarh",
    "Manglaur",
    "Nainital",
    "Mussoorie",
    "Tehri",
    "Pauri",
    "Nagla",
    "Sitarganj",
    "Bageshwar" } },
                {"Uttar Pradesh",new List<string>{"Lucknow",
    "Kanpur",
    "Firozabad",
    "Agra",
    "Meerut",
    "Varanasi",
    "Allahabad",
    "Amroha",
    "Moradabad",
    "Aligarh",
    "Saharanpur",
    "Noida",
    "Loni",
    "Jhansi",
    "Shahjahanpur",
    "Rampur",
    "Modinagar",
    "Hapur",
    "Etawah",
    "Sambhal",
    "Orai",
    "Bahraich",
    "Unnao",
    "Rae Bareli",
    "Lakhimpur",
    "Sitapur",
    "Lalitpur",
    "Pilibhit",
    "Chandausi",
    "Hardoi ",
    "Azamgarh",
    "Khair",
    "Sultanpur",
    "Tanda",
    "Nagina",
    "Shamli",
    "Najibabad",
    "Shikohabad",
    "Sikandrabad",
    "Shahabad, Hardoi",
    "Pilkhuwa",
    "Renukoot",
    "Vrindavan",
    "Ujhani",
    "Laharpur",
    "Tilhar",
    "Sahaswan",
    "Rath",
    "Sherkot",
    "Kalpi",
    "Tundla",
    "Sandila",
    "Nanpara",
    "Sardhana",
    "Nehtaur",
    "Seohara",
    "Padrauna",
    "Mathura",
    "Thakurdwara",
    "Nawabganj",
    "Siana",
    "Noorpur",
    "Sikandra Rao",
    "Puranpur",
    "Rudauli",
    "Thana Bhawan",
    "Palia Kalan",
    "Zaidpur",
    "Nautanwa",
    "Zamania",
    "Shikarpur, Bulandshahr",
    "Naugawan Sadat",
    "Fatehpur Sikri",
    "Shahabad, Rampur",
    "Robertsganj",
    "Utraula",
    "Sadabad",
    "Rasra",
    "Lar",
    "Lal Gopalganj Nindaura",
    "Sirsaganj",
    "Pihani",
    "Shamsabad, Agra",
    "Rudrapur",
    "Soron",
    "SUrban Agglomerationr",
    "Samdhan",
    "Sahjanwa",
    "Rampur Maniharan",
    "Sumerpur",
    "Shahganj",
    "Tulsipur",
    "Tirwaganj",
    "PurqUrban Agglomerationzi",
    "Shamsabad, Farrukhabad",
    "Warhapur",
    "Powayan",
    "Sandi",
    "Achhnera",
    "Naraura",
    "Nakur",
    "Sahaspur",
    "Safipur",
    "Reoti",
    "Sikanderpur",
    "Saidpur",
    "Sirsi",
    "Purwa",
    "Parasi",
    "Lalganj",
    "Phulpur",
    "Shishgarh",
    "Sahawar",
    "Samthar",
    "Pukhrayan",
    "Obra",
    "Niwai",
    "Mirzapur"
 } },
                { "Bihar",new List<string>{"Patna",
    "Gaya",
    "Bhagalpur",
    "Muzaffarpur",
    "Darbhanga",
    "Arrah",
    "Begusarai",
    "Chhapra",
    "Katihar",
    "Munger",
    "Purnia",
    "Saharsa",
    "Sasaram",
    "Hajipur",
    "Dehri-on-Sone",
    "Bettiah",
    "Motihari",
    "Bagaha",
    "Siwan",
    "Kishanganj",
    "Jamalpur",
    "Buxar",
    "Jehanabad",
    "Aurangabad",
    "Lakhisarai",
    "Nawada",
    "Jamui",
    "Sitamarhi",
    "Araria",
    "Gopalganj",
    "Madhubani",
    "Masaurhi",
    "Samastipur",
    "Mokameh",
    "Supaul",
    "Dumraon",
    "Arwal",
    "Forbesganj",
    "BhabUrban Agglomeration",
    "Narkatiaganj",
    "Naugachhia",
    "Madhepura",
    "Sheikhpura",
    "Sultanganj",
    "Raxaul Bazar",
    "Ramnagar",
    "Mahnar Bazar",
    "Warisaliganj",
    "Revelganj",
    "Rajgir",
    "Sonepur",
    "Sherghati",
    "Sugauli",
    "Makhdumpur",
    "Maner",
    "Rosera",
    "Nokha",
    "Piro",
    "Rafiganj",
    "Marhaura",
    "Mirganj",
    "Lalganj",
    "Murliganj",
    "Motipur",
    "Manihari",
    "Sheohar",
    "Maharajganj",
    "Silao",
    "Barh",
    "Asarganj"} },
                {"Gujarat",new List<string>{"Ahmedabad",
    "Surat",
    "Vadodara",
    "Rajkot",
    "Bhavnagar",
    "Jamnagar",
    "Nadiad",
    "Porbandar",
    "Anand",
    "Morvi",
    "Mahesana",
    "Bharuch",
    "Vapi",
    "Navsari",
    "Veraval",
    "Bhuj",
    "Godhra",
    "Palanpur",
    "Valsad",
    "Patan",
    "Deesa",
    "Amreli",
    "Anjar",
    "Dhoraji",
    "Khambhat",
    "Mahuva",
    "Keshod",
    "Wadhwan",
    "Ankleshwar",
    "Savarkundla",
    "Kadi",
    "Visnagar",
    "Upleta",
    "Una",
    "Sidhpur",
    "Unjha",
    "Mangrol",
    "Viramgam",
    "Modasa",
    "Palitana",
    "Petlad",
    "Kapadvanj",
    "Sihor",
    "Wankaner",
    "Limbdi",
    "Mandvi",
    "Thangadh",
    "Vyara",
    "Padra",
    "Lunawada",
    "Rajpipla",
    "Vapi",
    "Umreth",
    "Sanand",
    "Rajula",
    "Radhanpur",
    "Mahemdabad",
    "Ranavav",
    "Tharad",
    "Mansa",
    "Umbergaon",
    "Talaja",
    "Vadnagar",
    "Manavadar",
    "Salaya",
    "Vijapur",
    "Pardi",
    "Rapar",
    "Songadh",
    "Lathi",
    "Adalaj",
    "Chhapra",
    "Gandhinagar"} },{"Telangana",new List<string>{"Hyderabad",
    "Warangal",
    "Nizamabad",
    "Karimnagar",
    "Ramagundam",
    "Khammam",
    "Mahbubnagar",
    "Mancherial",
    "Adilabad",
    "Suryapet",
    "Jagtial",
    "Miryalaguda",
    "Nirmal",
    "Kamareddy",
    "Kothagudem",
    "Bodhan",
    "Palwancha",
    "Mandamarri",
    "Koratla",
    "Sircilla",
    "Tandur",
    "Siddipet",
    "Wanaparthy",
    "Kagaznagar",
    "Gadwal",
    "Sangareddy",
    "Bellampalle",
    "Bhongir",
    "Vikarabad",
    "Jangaon",
    "Bhadrachalam",
    "Bhainsa",
    "Farooqnagar",
    "Medak",
    "Narayanpet",
    "Sadasivpet",
    "Yellandu",
    "Manuguru",
    "Kyathampalle",
    "Nagarkurnool"}},{"Meghalaya",new List<string>{ "Shillong", "Tura", "Nongstoin" } },
                { "Himachal Praddesh",new List<string>{ "Manali" } },
                {"Arunachal Pradesh",new List<string>{ "Naharlagun", "Pasighat" } },
                {"West Bengal",new List<string>{"Kolkata",
    "Siliguri",
    "Asansol",
    "Raghunathganj",
    "Kharagpur",
    "Naihati",
    "English Bazar",
    "Baharampur",
    "Hugli-Chinsurah",
    "Raiganj",
    "Jalpaiguri",
    "Santipur",
    "Balurghat",
    "Medinipur",
    "Habra",
    "Ranaghat",
    "Bankura",
    "Nabadwip",
    "Darjiling",
    "Purulia",
    "Arambagh",
    "Tamluk",
    "AlipurdUrban Agglomerationr",
    "Suri",
    "Jhargram",
    "Gangarampur",
    "Rampurhat",
    "Kalimpong",
    "Sainthia",
    "Taki",
    "Murshidabad",
    "Memari",
    "Paschim Punropara",
    "Tarakeswar",
    "Sonamukhi",
    "PandUrban Agglomeration",
    "Mainaguri",
    "Malda",
    "Panchla",
    "Raghunathpur",
    "Mathabhanga",
    "Monoharpur",
    "Srirampore",
    "Adra"} },
            };
            int stateCol = 10; // Column B in Lookups
            int cityStartCol = 11; // Start placing city lists from Column C
            int cityCol = cityStartCol;

            // Add States to Lookups sheet
            var states = stateCityMap.Keys.ToList();
            for (int i = 0; i < states.Count; i++)
                lookupSheet.Cells[i + 1, stateCol].Value = states[i];

            // Add named range for states
            package.Workbook.Names.Add("StateList", lookupSheet.Cells[1, stateCol, states.Count, stateCol]);

            // Add City Lists with Named Ranges (one column per state)
            foreach (var kvp in stateCityMap)
            {
                string state = kvp.Key;
                var cities = kvp.Value;
                string validName = MakeValidExcelName(state);

                for (int i = 0; i < cities.Count; i++)
                    lookupSheet.Cells[i + 1, cityCol].Value = cities[i];

                package.Workbook.Names.Add(validName, lookupSheet.Cells[1, cityCol, cities.Count, cityCol]);
                cityCol++;
            }





            // Add State list



            //var subjectValidation = worksheet.DataValidations.AddListValidation($"U{startRow}:U{endRow}");
            //subjectValidation.Formula.ExcelFormula = "SubjectList";

            var academicStageValidation = worksheet.DataValidations.AddListValidation($"T{startRow}:T{endRow}");
            academicStageValidation.Formula.ExcelFormula = "AcademicStageList";

            var deptValidation = worksheet.DataValidations.AddListValidation($"S{startRow}:S{endRow}");
            deptValidation.Formula.ExcelFormula = "DepartmentList";

            var stateValidation = worksheet.DataValidations.AddListValidation($"J{startRow}:J{endRow}");
            stateValidation.Formula.ExcelFormula = "StateList";

            // Apply City dependent dropdown (K = 11)
            for (int row = startRow; row <= endRow; row++)
            {
                var cityValidation = worksheet.DataValidations.AddListValidation($"K{row}");
                cityValidation.Formula.ExcelFormula = $"=INDIRECT(SUBSTITUTE(SUBSTITUTE(J{row},\" \",\"_\"),\"-\",\"_\"))";
            }
            for (int row = startRow; row <= endRow; row++)
            {
                var subjectValidation = worksheet.DataValidations.AddListValidation($"U{row}");
                subjectValidation.Formula.ExcelFormula = $"=INDIRECT(SUBSTITUTE(SUBSTITUTE(T{row},\" \",\"_\"),\"-\",\"_\"))";
            }
            worksheet.Cells.AutoFitColumns();

            var fileBytes = package.GetAsByteArray();
            var fileName = "Teacher_Import_Template.xlsx";

            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        private string MakeValidExcelName(string name)
        {
            var sb = new StringBuilder();
            foreach (char c in name)
            {
                if (char.IsLetterOrDigit(c) || c == '_')
                    sb.Append(c);
                else
                    sb.Append('_'); // Replace space or invalid character with underscore
            }

            // Excel names can't start with digits
            if (sb.Length == 0 || char.IsDigit(sb[0]))
                sb.Insert(0, '_');

            return sb.ToString();
        }


        [HttpPost("import-teachers")]
        public async Task<IActionResult> ImportTeachersFromExcel(IFormFile file, [FromQuery] int schoolId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (file == null || file.Length == 0)
                return BadRequest("Invalid file");

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            int rowCount = worksheet.Dimension.Rows;

            var errorMessages = new List<string>();
            var validTeachers = new List<(Teacher Teacher, List<WorkExperienceDTO> WorkExperiences, string Password)>();

            var school = await _context.Schools.FindAsync(schoolId);
            if (school is null)
                return BadRequest("Invalid school ID");

            for (int row = 2; row <= rowCount; row++)
            {
                var firstName = worksheet.Cells[row, 1].Text.Trim();
                var middleName = worksheet.Cells[row, 2].Text.Trim();
                var lastName = worksheet.Cells[row, 3].Text.Trim();
                var email = worksheet.Cells[row, 4].Text.Trim();
                var mobile = worksheet.Cells[row, 5].Text.Trim();
                var gender = worksheet.Cells[row, 6].Text.Trim();
                var dobText = _studinterface.ParseDateOnly(worksheet.Cells[row, 7]);
                var dateofjoin = _studinterface.ParseDateOnly(worksheet.Cells[row, 8]);
                var address = worksheet.Cells[row, 9].Text.Trim();
                var city = worksheet.Cells[row, 10].Text.Trim();
                var state = worksheet.Cells[row, 11].Text.Trim();
                var pincode = worksheet.Cells[row, 12].Text.Trim();
                var jobType = worksheet.Cells[row, 13].Text.Trim();
                var qualification = worksheet.Cells[row, 14].Text.Trim();
                var maritalStatus = worksheet.Cells[row, 15].Text.Trim();
                var profileImage = worksheet.Cells[row, 16].Text.Trim();
                var resume = worksheet.Cells[row, 17].Text.Trim();
                var qualificationCert = worksheet.Cells[row, 18].Text.Trim();
                var department = worksheet.Cells[row, 19].Text.Trim();
                var academicstage = worksheet.Cells[row, 20].Text.Trim();
                var subjectName = worksheet.Cells[row, 21].Text.Trim();
                var skillsColumn = worksheet.Cells[row, 28].Text.Trim();

                // Skip completely empty rows
                if (string.IsNullOrWhiteSpace(firstName) &&
                    string.IsNullOrWhiteSpace(middleName) &&
                    string.IsNullOrWhiteSpace(lastName) &&
                    string.IsNullOrWhiteSpace(email) &&
                    string.IsNullOrWhiteSpace(mobile) &&
                    string.IsNullOrWhiteSpace(gender) &&
                      dobText == null &&
    dateofjoin == null &&
                    string.IsNullOrWhiteSpace(address) &&
                    string.IsNullOrWhiteSpace(city) &&
                    string.IsNullOrWhiteSpace(state) &&
                    string.IsNullOrWhiteSpace(pincode) &&
                    string.IsNullOrWhiteSpace(jobType) &&
                    string.IsNullOrWhiteSpace(qualification) &&
                    string.IsNullOrWhiteSpace(maritalStatus) &&
                    string.IsNullOrWhiteSpace(profileImage) &&
                    //string.IsNullOrWhiteSpace(resume) &&
                    //string.IsNullOrWhiteSpace(qualificationCert) &&
                    //string.IsNullOrWhiteSpace(academicstage) &&
                    string.IsNullOrWhiteSpace(subjectName))
                {
                    continue;
                }

                var missingFields = new List<string>();
                if (string.IsNullOrWhiteSpace(firstName)) missingFields.Add("First Name");
                if (string.IsNullOrWhiteSpace(lastName)) missingFields.Add("Last Name");
                if (string.IsNullOrWhiteSpace(gender)) missingFields.Add("Gender");
                if (string.IsNullOrWhiteSpace(subjectName)) missingFields.Add("Subject");
                if (dateofjoin == null) missingFields.Add("Date of Join");
                if (dobText == null) missingFields.Add("Date of Birth");
                //if (string.IsNullOrWhiteSpace(profileImage)) missingFields.Add("Profile Image");
                if (string.IsNullOrWhiteSpace(jobType)) missingFields.Add("Job Type");
                if (string.IsNullOrWhiteSpace(maritalStatus)) missingFields.Add("Marital Status");
                if (string.IsNullOrWhiteSpace(email)) missingFields.Add("Email");
                if (string.IsNullOrWhiteSpace(mobile)) missingFields.Add("Mobile Number");
                if (string.IsNullOrWhiteSpace(qualification)) missingFields.Add("Qualification");
                //if (string.IsNullOrWhiteSpace(resume)) missingFields.Add("Resume");
                //if (string.IsNullOrWhiteSpace(qualificationCert)) missingFields.Add("Qualification Certificate");


                if (missingFields.Any())
                {
                    errorMessages.Add($"Row {row}: Missing required fields - {string.Join(", ", missingFields)}");
                    continue;
                }

                

                if (dobText == null)
                {
                    errorMessages.Add($"Row {row}: Invalid Date of Birth format.");
                    continue;
                }

                if (dateofjoin == null)
                {
                    errorMessages.Add($"Row {row}: Invalid Date of Join format.");
                    continue;
                }

                //email duplication check
                if (!IsValidEmail(email))
                {
                    errorMessages.Add($"Row {row}: Invalid Email '{email}'. Email cannot contain spaces and must include a domain suffix like '.com' or '.org'.");
                    continue;
                }

                //  Phone format check
                if (!IsValidPhoneNumber(mobile))
                {
                    errorMessages.Add($"Row {row}: Invalid Phone Number '{mobile}'. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.");
                    continue;
                }
                if (await _context.Teacher.AnyAsync(t => t.Email.ToLower() == email.ToLower() && t.SchoolId == schoolId))
                {
                    errorMessages.Add($"Row {row}: Email '{email}' already exists.");
                    continue;
                }
                if (await _context.Teacher
    .AnyAsync(t => t.PhoneNumber == mobile && t.SchoolId == schoolId))
                {
                    errorMessages.Add($"Row {row}: Mobile number '{mobile}' already exists.");
                    continue;
                }


                var subject = await _context.Subject.FirstOrDefaultAsync(s => s.Name.ToLower() == subjectName.ToLower());
                if (subject == null)
                {
                    errorMessages.Add($"Row {row}: Subject '{subjectName}' not found.");
                    continue;
                }
                // Find Department by Name
                var departments = await _context.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentName.ToLower() == department.ToLower());
                if (departments == null)
                {
                    errorMessages.Add($"Row {row}: Department '{department}' not found.");
                    continue;
                }

                // Find AcademicStage by Name
                var stage = await _context.AcademicsStage
                    .FirstOrDefaultAsync(a => a.levelName.ToLower() == academicstage.ToLower());
                if (stage == null)
                {
                    errorMessages.Add($"Row {row}: Academic Stage '{academicstage}' not found.");
                    continue;
                }


                var workExperiences = new List<WorkExperienceDTO>();
                for (int i = 0; i < 2; i++)
                {
                    int baseIndex = 22 + i * 4;
                    string institute = worksheet.Cells[row, baseIndex].Text.Trim();
                    string fromDate = worksheet.Cells[row, baseIndex + 1].Text.Trim();
                    string toDate = worksheet.Cells[row, baseIndex + 2].Text.Trim();
                    string certFile = worksheet.Cells[row, baseIndex + 3].Text.Trim();

                    if (!string.IsNullOrWhiteSpace(institute))
                    {
                        if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate) || string.IsNullOrWhiteSpace(certFile) ||
                            !DateOnly.TryParse(fromDate, out var from) || !DateOnly.TryParse(toDate, out var to))
                        {
                            errorMessages.Add($"Row {row}: Work Experience {i + 1} is invalid.");
                            break;
                        }

                        workExperiences.Add(new WorkExperienceDTO
                        {
                            Institute = institute,
                            StartDate = from,
                            EndDate = to,
                            Certificate = certFile
                        });
                    }
                }

                if (errorMessages.Any()) continue;

                var password = PasswordGenerator.GeneratePassword();
                var username = $"{email.Split('@')[0]}_{Guid.NewGuid().ToString().Substring(0, 8)}";

                var teacher = new Teacher
                {
                    FirstName = firstName,
                    MiddleName = middleName,
                    LastName = lastName,
                    Email = email,
                    PhoneNumber = mobile,
                    Gender = Enum.TryParse<Gender>(gender, true, out var g) ? g : null,
                    DOB = dobText,
                    DateOfJoin = dateofjoin,
                    Address = address,
                    City = city,
                    State = state,
                    PinCode = pincode,
                    JobType = Enum.TryParse<JobType>(jobType, true, out var j) ? j : null,
                    HighestQualification = qualification,
                    MaritalStatus = Enum.TryParse<MaritalStatus>(maritalStatus, true, out var m) ? m : null,
                    UserName = username,
                    SchoolId = schoolId,
                    CreatedDate = DateTime.UtcNow,
                    ProfileImageName = Path.Combine("Uploads", "profile", $"{firstName}{lastName}", profileImage).Replace("\\", "/").Replace(" ", ""),
                    ResumeFileName = Path.Combine("Uploads", "resume", $"{firstName}{lastName}", resume).Replace("\\", "/").Replace(" ", ""),
                    QualificationCertificates = Path.Combine("Uploads", "qualification", $"{firstName}{lastName}", qualificationCert).Replace("\\", "/").Replace(" ", ""),
                    Teacherdepartments = new List<Teacherdepartment>
            {
                new Teacherdepartment { departmentId = departments.Id }
            },

                    Teacheracademicstage = new List<Teacheracademicstage>
            {
                new Teacheracademicstage { AcademicstageId = stage.Id }
            },

                    TeacherSubject = new List<TeacherSubject>
            {
                new TeacherSubject { subjectId = subject.SubjectId }
            },
                    TeacherSkills = !string.IsNullOrWhiteSpace(skillsColumn)
                        ? skillsColumn.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(skill => new TeacherSkills { Title = skill }).ToList()
                        : new List<TeacherSkills>(),

                };
                teacher.TeacherCodePrefix = school.TeacherPrefix;
                teacher.TeacherCodeNumber = await _generateCode.GenerateCodeAsync(school, 2);

                validTeachers.Add((teacher, workExperiences, password));
            }

            if (errorMessages.Any())
                return BadRequest(new { message = "Validation failed", errors = errorMessages });
            if (!validTeachers.Any())
            {
                return BadRequest(new { message = "Teacher datas not found in the uploaded file." });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var (teacher, workExperiences, password) in validTeachers)
                {
                    var result = await _userManager.CreateAsync(teacher, password);
                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = "User creation failed", errors = result.Errors.Select(e => e.Description) });
                    }

                    await _userManager.AddToRoleAsync(teacher, "Teacher");

                    foreach (var we in workExperiences)
                    {
                        var expPath = Path.Combine("Uploads", "experience", $"{teacher.FirstName}{teacher.LastName}", we.Certificate).Replace("\\", "/").Replace(" ", "");
                        _context.TeacherWorkexperiences.Add(new TeacherWorkexperience
                        {
                            Institute = we.Institute,
                            StartDate = we.StartDate,
                            EndDate = we.EndDate,
                            ExperienceDocumentString = we.Certificate,
                            ExperienceFilePath = expPath,
                            FileFormat = Path.GetExtension(we.Certificate)?.Trim('.'),
                            UserId = teacher.Id
                        });
                    }

                    var emailResult = await _teacherHelper.SendWelcomeEmailAsync(teacher, school, password);

                    _context.EmailServiceLogs.Add(new EmailServiceLog
                    {
                        FromEmail = school.Email,
                        Role = "Teacher",
                        ToEmail = teacher.Email,
                        Description = emailResult.message,
                        IsFail = !emailResult.success,
                        IsSent = emailResult.success,
                        SendAt = DateTime.Now
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "All teachers imported successfully." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred while importing teachers: {ex.Message}");
            }
        }
        private bool IsValidEmail(string email)
        {
            return new EmailAddressAttribute().IsValid(email) &&
                   Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$");
        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            return Regex.IsMatch(phoneNumber, @"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$");
        }

        [HttpGet("teacher-by-department/{departmentId}")]
        public async Task<IActionResult> GetTeachersByDepartment(int departmentId)
        {
            // Step 1: Load raw teacher data from DB
            var teachers = await _context.Users
                .Where(u => u.DepartmentId == departmentId)
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName
                })
                .ToListAsync();

            // Step 2: Build TeacherName safely in memory
            var result = teachers.Select(t => new
            {
                TeacherId = t.Id,
                TeacherName = string.Join(" ", new[] { t.FirstName, t.MiddleName, t.LastName }
                                            .Where(name => !string.IsNullOrWhiteSpace(name)))
            }).ToList();

            if (result.Count == 0)
                return NotFound(new { Message = "No teachers found for this department" });

            return Ok(result);
        }

        [HttpGet("get-teachers-by-stage-subject")]
        public async Task<IActionResult> GetTeachersByStageSubject([FromQuery] int academicStageId,
    [FromQuery] int subjectId, CancellationToken cancellationToken)
        {
            if (academicStageId <= 0 || subjectId <= 0)
            {
                return BadRequest(new { message = "Both AcademicStageId and SubjectId are required and must be greater than zero." });
            }

            var request = new TeacherFilterRequest
            {
                AcademicStageId = academicStageId,
                SubjectId = subjectId
            };

            var result = await _teacherRepository.GetTeachersByStageAndSubjectAsync(request, cancellationToken);

            if (!result.Success)
            {
                return NotFound(new { message = result.Message });
            }

            return Ok(result);
        }

    }

}

