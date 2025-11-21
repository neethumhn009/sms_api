//using DocumentFormat.OpenXml.Wordprocessing;

using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using Humanizer;
using iTextSharp.text.pdf.parser.clipper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Mono.TextTemplating;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository.Utility;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.OtpServices;
using SMSystem.Services.Service.Utility;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static SMSystem.Entity.ModelDTO.StudentDTO.MaximumStudentAgeAttribute;
//using DocumentFormat.OpenXml.Office2010.Excel;


namespace SMSystem.Services.Repository
{
    public class StudentRepository : StudentInterface
    {
        /*This code is used to set up dependency injection:

          1. Dependency Injection: The constructor takes an ApplicationDbContext object as a parameter. This allows an instance of ClassRepository to be created with a specific ApplicationDbContext provided by the dependency injection (DI) framework or by manual instantiation.

          2.Encapsulation: By making _context private and readonly, the class ensures that the database context is only accessible within the class and cannot be changed after initialization. This is a good practice for maintaining the integrity of the class's state.

          3.Context Initialization: The ClassRepository class can now use _context to interact with the database. This typically involves querying, adding, updating, and deleting records.
         */
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _cls;
        private readonly DivisionInterface _division;
        private readonly ISchool _schoolInterface;
        private readonly IGenerateCode _generateCode;
        private readonly IGenerateStudentAdmissionNumber _generateStudentAdmissionNumber;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IEmailService _emailService;
        private readonly StudentHelper _studentHelper;
        private readonly IEntityConfigurationRepository _entityConfigurationRepository;

        private readonly IServiceProvider _serviceProvider;
        private readonly OtpService _otpService;
        private readonly ILogger<StudentRepository> _logger;
        private readonly IConfiguration _configuration;


        // Cache 
        private readonly IMemoryCache _cache;

        public StudentRepository(ApplicationDbContext context, ClassInterface cls, DivisionInterface division,
            ISchool schoolInterface,
            IGenerateCode generateCode,
            IGenerateStudentAdmissionNumber generateStudentAdmissionNumber,
            IMemoryCache cache,
            UserManager<Applicationuser> userManager,
            IEmailService emailService, StudentHelper studentHelper, IServiceProvider serviceProvider,
                        OtpService otpService,
            ILogger<StudentRepository> logger,
            IEntityConfigurationRepository entityConfigurationRepository, IConfiguration configuration)
        {
            _context = context;
            _cls = cls;
            _division = division;
            _schoolInterface = schoolInterface;
            _generateCode = generateCode;
            _generateStudentAdmissionNumber = generateStudentAdmissionNumber;
            _cache = cache;
            _userManager = userManager;
            _emailService = emailService;
            _studentHelper = studentHelper;
            _otpService = otpService;
            _logger = logger;
            _serviceProvider = serviceProvider;
            _entityConfigurationRepository = entityConfigurationRepository;
            _configuration = configuration;

        }

        //private async Task<int> GenerateRollNumberAsync(int? studentClass, int? studentDivision, string studentName)
        //{
        //    // Use a transaction to ensure atomicity
        //    using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Step 1: Calculate the new roll number using ToUpper for case-insensitive comparison
        //        int newRollNumber = await _context.Students
        //            .Where(s => s.ClassId == studentClass && s.DivisionId == studentDivision)
        //            .CountAsync(s => studentName.ToUpper().CompareTo(s.FirstName.ToUpper()) > 0) + 1;

        //        // Step 2: Fetch students who need roll number updates
        //        var studentsToUpdate = await _context.Students
        //            .Where(s => s.ClassId == studentClass && s.DivisionId == studentDivision && s.RollNo >= newRollNumber)
        //            .OrderBy(s => s.RollNo)
        //            .ToListAsync();

        //        // Increment roll numbers for the fetched students
        //        foreach (var student in studentsToUpdate)
        //        {
        //            student.RollNo++;
        //        }

        //        // Save changes to the database
        //        _context.Students.UpdateRange(studentsToUpdate);
        //        await _context.SaveChangesAsync();

        //        // Step 3: Commit the transaction
        //        await transaction.CommitAsync();

        //        return newRollNumber;
        //    }
        //    catch
        //    {
        //        // Rollback transaction in case of an error
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}


        private async Task<int> GenerateRollNumberAsync(int? studentClass, int? studentDivision)
        {
            // Retrieve the highest roll number for students in the specified class and division
            var lastRollNumber = await _context.Students
                .Where(s => s.ClassId == studentClass && s.DivisionId == studentDivision)
                .MaxAsync(s => (int?)s.RollNo) ?? 0; // If no students exist, default to 0

            // Increment the last roll number by 1 to generate the new roll number
            int newRollNumber = lastRollNumber + 1;

            return newRollNumber;
        }

        private async Task<string?> GenerateAdmissionNumber(School school, long studentId, int? numberOfDigits)
        {
            try
            {
                if (!numberOfDigits.HasValue || numberOfDigits <= 0)
                    return null;

                if (school.AdmissionStartingNumber == null)
                    return null;

                // 🔹 Lock the row for update to avoid concurrent writes
                var lastAdmissionCounter = await _context.AdmissionNumberCounters
                    .FromSqlRaw("SELECT TOP 1 * FROM AdmissionNumberCounters WITH (UPDLOCK, ROWLOCK) WHERE SchoolId = {0}", school.Id)
                    .AsTracking()
                    .FirstOrDefaultAsync();

                long admissionNumber;

                if (lastAdmissionCounter != null)
                {
                    admissionNumber = lastAdmissionCounter.LastAdmissionNumber + 1;
                    lastAdmissionCounter.LastAdmissionNumber = admissionNumber;
                    _context.AdmissionNumberCounters.Update(lastAdmissionCounter);
                }
                else
                {
                    admissionNumber = school.AdmissionStartingNumber.Value;

                    var admissionCounter = new AdmissionNumberCounter
                    {
                        LastAdmissionNumber = admissionNumber,
                        SchoolId = school.Id
                    };

                    _context.AdmissionNumberCounters.Add(admissionCounter);
                }

                await _context.SaveChangesAsync();

                if (numberOfDigits.HasValue)
                    return admissionNumber.ToString($"D{numberOfDigits.Value}");

                return admissionNumber.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating admission number: {ex.Message}", ex);
            }
        }
        public async Task<Student?> CreateStudentsAsync(Student student)
        {
            var cacheKey = $"Students_{student.SchoolId}";

            try
            {
                var school = await _schoolInterface.GetSchoolDetails(student.SchoolId ?? 0);
                if (school == null)
                    throw new Exception("School details not found.");

                // ✅ Add null checks before assignment
                if (!student.nationalityId.HasValue || student.nationalityId == 0)
                    student.nationalityId = await GetDefaultIdAsync(_context.Nationalities);

                if (!student.mystateId.HasValue || student.mystateId == 0)
                    student.mystateId = await GetDefaultIdAsync(_context.nameofstates);

                if (!student.mydistrictId.HasValue || student.mydistrictId == 0)
                    student.mydistrictId = await GetDefaultIdAsync(_context.Districts);

                if (!student.mothertongueId.HasValue || student.mothertongueId == 0)
                    student.mothertongueId = await GetDefaultIdAsync(_context.MotherTongues);

                if (!student.residentstatus.HasValue || student.residentstatus == 0)
                    student.residentstatus = await GetDefaultIdAsync(_context.Residentstatuses);

                if (!student.ReligionId.HasValue || student.ReligionId == 0)
                    student.ReligionId = await GetDefaultIdAsync(_context.Religions);

                if (!student.casteId.HasValue || student.casteId == 0)
                    student.casteId = await GetDefaultIdAsync(_context.Castes);

                // ✅ Check for duplicate student with null-safe comparison
                Student? existingStudent = await _context.Students
                    .FirstOrDefaultAsync(s =>
                        s.FirstName == student.FirstName &&
                        s.LastName == student.LastName &&
                        s.SchoolId == student.SchoolId &&
                        s.dob == student.dob);

                if (existingStudent != null)
                    throw new Exception("Student already exists");

                // ✅ Validate caste belongs to religion (only if both are provided)
                if (student.casteId.HasValue && student.ReligionId.HasValue)
                {
                    bool casteBelongsToReligion = await _context.Castes
                        .AnyAsync(c => c.Id == student.casteId && c.ReligionId == student.ReligionId);

                    if (!casteBelongsToReligion)
                        throw new Exception("Selected caste does not belong to the chosen religion.");
                }

                // ✅ Null-safe Aadhaar check
                if (student.AadhaarCardNumber.HasValue && student.AadhaarCardNumber.Value != 0)
                {
                    var studentAadhaarCard = await _context.Students
                        .FirstOrDefaultAsync(s => s.AadhaarCardNumber == student.AadhaarCardNumber);
                    if (studentAadhaarCard != null)
                        throw new Exception("Aadhaar Card Number already exists");
                }

                // Rest of the method remains the same...
                // Only check Aadhaar if it has a real value (non-zero)
                // Only check Aadhaar if it has a real value (non-zero)



                //if (string.IsNullOrEmpty(school.AdmissionNumberPrefix))
                //    throw new Exception("Admission prefix not found. Please contact the administrator.");

                //// Check for duplicate email asynchronously
                ////if (!string.IsNullOrEmpty(student.Email) &&
                ////    await _context.Students.AnyAsync(s => s.Email == student.Email))
                ////    throw new Exception("A student with the same email already exists.");

                //// Generate student code from EntityConfiguration
                //var (prefix, number) = await _entityConfigurationRepository.GenerateCodeAsync(EntityTypeEnum.Student);

                //student.StudentCodePrefix = prefix;
                //student.StudentCodeNumber = number;

                ////student.RollNo = await GenerateRollNumberAsync(student.ClassId, student.DivisionId);
                //student.AdmissionPrefix = school.AdmissionNumberPrefix;
                //student.AdmissionNumber =
                //    await GenerateAdmissionNumber(school, student.StudentId, school.NumberOfDigit);
                //if (string.IsNullOrEmpty(school.AdmissionNumberPrefix))
                //    throw new Exception("Admission prefix not found. Please contact the administrator.");

                // Check for duplicate email asynchronously
                //if (!string.IsNullOrEmpty(student.Email) &&
                //    await _context.Students.AnyAsync(s => s.Email == student.Email))
                //    throw new Exception("A student with the same email already exists.");

                // Generate student code from EntityConfiguration
                //var (prefix, number) = await _entityConfigurationRepository.GenerateCodeAsync(EntityTypeEnum.Student);

                //student.StudentCodePrefix = prefix;
                //student.StudentCodeNumber = number;

                //student.RollNo = await GenerateRollNumberAsync(student.ClassId, student.DivisionId);
                //student.AdmissionPrefix = school.AdmissionNumberPrefix;
                //student.AdmissionNumber =
                //    await GenerateAdmissionNumber(school, student.StudentId, school.NumberOfDigit);
                // 🔹 Handle admission number prefix and generation gracefully
                bool hasPrefix = !string.IsNullOrEmpty(school.AdmissionNumberPrefix);
                bool hasStartingNumber = school.AdmissionStartingNumber > 0;

                // Always assign prefix if available, otherwise empty
                student.AdmissionPrefix = school.AdmissionNumberPrefix ?? string.Empty;

                // 🔹 Only generate admission number if prefix or starting number exists
                if (hasPrefix || hasStartingNumber)
                {
                    student.AdmissionNumber = await GenerateAdmissionNumber(school, student.StudentId, school.NumberOfDigit);
                }
                else
                {
                    // No prefix and no starting number — skip admission number generation
                    student.AdmissionNumber = null;
                }



                // Start transaction and save the student
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync(); // Save to generate the StudentId

                    // Commit the transaction
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }

                // Clear cache after saving
                _cache.Remove(cacheKey);

                // // Send confirmation email asynchronously without blocking
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var emailContent = new EmailRequest
                        {
                            FromEmail = school.Email,
                            FromName = school.SchoolName,
                            Subject = "Student Registration Successful",
                            Body = $@"
                                    <p>Dear Parent/Guardian,</p>
                                    <p>We are delighted to inform you that the registration for your child, <b>{student.FirstName} {student.LastName}</b>, has been successfully completed at <b>{school.SchoolName}</b>.</p>
                                    <p>If you have any questions or require further assistance, feel free to reach out to us at <b>{school.MobileNumber}</b> or via email at <b>{school.Email}</b>.</p>
                                    <p>Thank you for choosing {school.SchoolName}!</p>
                                    <br>
                                    <p>Best regards,</p>
                                    <p><b>{school.SchoolName} Team</b></p>",
                            IsHtml = true,
                            ToEmail = student.Email
                        };

                        Console.WriteLine("Sending mail....");
                        await _emailService.SendEmailAsync(emailContent);

                        Console.WriteLine("Mail Sent successfully");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to send email: {ex.Message}");
                    }
                });

                return student;
            }
            catch (Exception ex)
            {
                // Log and rethrow the exception for debugging and error handling
                Console.WriteLine($"Error creating student: {ex.Message}");
                throw new Exception($"Error creating student: {ex.Message}", ex);
            }
        }

        public async Task<(string prefix, string number)> GenerateCodeAsync(EntityTypeEnum entityType)
        {
            var config = await _context.EntityConfigurations
                .FirstOrDefaultAsync(c => c.EntityType == entityType);

            if (config == null)
                throw new Exception($"Entity configuration for {entityType} not found.");

            // format number with padding
            string number = config.StartNumber.ToString().PadLeft(config.NumberOfDigits, '0');

            // increment for next student
            config.StartNumber++;
            _context.EntityConfigurations.Update(config);
            await _context.SaveChangesAsync();

            return (config.Prefix, number);
        }

        private async Task SendSmsToParent(Parent parent, Student student, School school, string password)
        {
            if (string.IsNullOrWhiteSpace(parent.PhoneNumber)) return;

            var username = parent.Email ?? parent.PhoneNumber;
            var schoolCode = _configuration["Schoolcode:code"];


            var message =
    $"Your login for school app - Nora Connect (Download it from Playstore or AppStore):\n" +
    $"School Code: {schoolCode}\n" +
    $"User: {username}\n" +
    $"Password: {password}\n" +
    $"- Edship Technologies";


            await _otpService.SendSmsAsync(parent.PhoneNumber, message);
        }



        public async Task<GetAdmissionParentDto?> AddParentDetailsAsync(int schoolId, int studentId,
       AdmissionParentDto parentsDto)
        {
            try
            {
                // Validate school and student
                var school = await _context.Schools.FindAsync(schoolId);
                if (school == null)
                    throw new Exception("School Details not found");

                var student = await _context.Students.FindAsync(studentId);
                if (student == null)
                    throw new Exception("Student Details not found");

                var cacheKey = $"Students_{schoolId}_{student.AcademicYearId}";
                // Save global login credentials setting
                bool sendLoginCredentials = parentsDto.SendLoginCredentials;
                NotificationOption notifyBy = parentsDto.LoginCredentialsNotifyBy;
                bool isparentstaff = parentsDto.Isparentstaff;
                // ✅ Update isparentstaff in Student table
                student.isparentstaff = isparentstaff;
                _context.Students.Update(student);

                // Save preference in StudentLoginPreference table
                var loginSetting = new StudentParentLoginSetting
                {
                    StudentId = student.StudentId,
                    SendLoginCredentials = sendLoginCredentials,   // global switch
                    NotifyBy = notifyBy
                };
                _context.StudentParentLoginSettings.Add(loginSetting);
                await _context.SaveChangesAsync();

                var dataMigrationStatus = await _entityConfigurationRepository.GetDataMigrationCurrentStatusAsync(CancellationToken.None);
                bool dataMigrationEnabled = bool.Parse(dataMigrationStatus.Data);

                //// Handle Primary Parent
                //var (primaryParent, isNewPrimaryParent, primaryPassword) =
                //await HandleParentAsync(parentsDto.PrimaryParent, student, school);
                Parent? primaryParent = null;
                bool isNewPrimaryParent = false;
                string primaryPassword = "";

                if (parentsDto.PrimaryParent != null &&
                    (!string.IsNullOrWhiteSpace(parentsDto.PrimaryParent.FirstName) ||
                     !string.IsNullOrWhiteSpace(parentsDto.PrimaryParent.Email) ||
                     !string.IsNullOrWhiteSpace(parentsDto.PrimaryParent.PhoneNumber)))
                {
                    (primaryParent, isNewPrimaryParent, primaryPassword) =
                        await HandleParentAsync(parentsDto.PrimaryParent, student, school);
                }


                // Handle Secondary Parent if provided
                Parent? secondaryParent = null;
                bool isNewSecondaryParent = false;
                string secondaryPassword = "";

                if (parentsDto.SecondaryParent != null &&
                    (!string.IsNullOrWhiteSpace(parentsDto.SecondaryParent.FirstName) ||
                     !string.IsNullOrWhiteSpace(parentsDto.SecondaryParent.Email) ||
                     !string.IsNullOrWhiteSpace(parentsDto.SecondaryParent.PhoneNumber)))

                {
                    var (secondaryParentResult, isNewSecondary, secondaryPass) =
                        await HandleParentAsync(parentsDto.SecondaryParent, student, school);

                    secondaryParent = secondaryParentResult;
                    isNewSecondaryParent = isNewSecondary;
                    secondaryPassword = secondaryPass;

                    // Send email to secondary parent if required
                    //    if (secondaryParent != null && secondaryParent.isParentLoginRequired == true)
                    //    {
                    //        SendEmailToParentAsync(isNewSecondaryParent, secondaryParent, student, school,
                    //            secondaryPassword);
                    //        Console.WriteLine($"Email sent to primary parent: {primaryParent.Email}");
                    //    }
                    //}
                    // ✅ Send login credentials to SECONDARY PARENT if enabled AND data migration is disabled
                    if (loginSetting.SendLoginCredentials)
                    {
                        if (secondaryParent != null && secondaryParent.isParentLoginRequired == true && !dataMigrationEnabled)
                        {
                            if (parentsDto.LoginCredentialsNotifyBy == NotificationOption.Email)
                            {
                                SendEmailToParentAsync(isNewSecondaryParent, secondaryParent, student, school, secondaryPassword);
                                Console.WriteLine($"✅ Email sent to secondary parent: {secondaryParent.Email}");
                            }
                            else if (parentsDto.LoginCredentialsNotifyBy == NotificationOption.Sms)
                            {
                                await SendSmsToParent(secondaryParent, student, school, secondaryPassword);
                                Console.WriteLine($"✅ SMS sent to secondary parent: {secondaryParent.PhoneNumber}");
                            }
                        }
                        else if (dataMigrationEnabled && secondaryParent != null)
                        {
                            Console.WriteLine($"⚠️ Email skipped for secondary parent {secondaryParent.Email} - Data migration is enabled");
                        }
                    }
                }
                // Handle Guardian Parent if provided
                Parent? GuardianParent = null;
                bool isNewGuardianParent = false;
                string GuardianPassword = "";

                if (parentsDto.Guardian != null &&
                    (!string.IsNullOrWhiteSpace(parentsDto.Guardian.FirstName) ||
                     !string.IsNullOrWhiteSpace(parentsDto.Guardian.Email) ||
                     !string.IsNullOrWhiteSpace(parentsDto.Guardian.PhoneNumber)))
                {
                    var (GuardianParentResult, isNewGuardian, GuardianPass) =
                          await HandleGuardianAsync(parentsDto.Guardian, student, school);

                    GuardianParent = GuardianParentResult;
                    isNewGuardianParent = isNewGuardian;
                    GuardianPassword = GuardianPass;


                    //    if (GuardianParent != null && GuardianParent.isParentLoginRequired == true)
                    //    {
                    //        SendEmailToParentAsync(isNewGuardianParent, GuardianParent, student, school,
                    //            GuardianPassword);
                    //        Console.WriteLine($"Email sent to guardian parent: {GuardianParent.Email}");
                    //    }
                    //}

                    // ✅ Send login credentials to GUARDIAN if enabled AND data migration is disabled
                    if (loginSetting.SendLoginCredentials)
                    {
                        if (GuardianParent != null && GuardianParent.isParentLoginRequired == true && !dataMigrationEnabled)
                        {
                            if (parentsDto.LoginCredentialsNotifyBy == NotificationOption.Email)
                            {
                                SendEmailToParentAsync(isNewGuardianParent, GuardianParent, student, school, GuardianPassword);
                                Console.WriteLine($"✅ Email sent to guardian: {GuardianParent.Email}");
                            }
                            else if (parentsDto.LoginCredentialsNotifyBy == NotificationOption.Sms)
                            {
                                await SendSmsToParent(GuardianParent, student, school, GuardianPassword);
                                Console.WriteLine($"✅ SMS sent to guardian: {GuardianParent.PhoneNumber}");
                            }
                        }
                        else if (dataMigrationEnabled && GuardianParent != null)
                        {
                            Console.WriteLine($"⚠️ Email skipped for guardian {GuardianParent.Email} - Data migration is enabled");
                        }
                    }
                }




                // ✅ Send login credentials to PRIMARY PARENT if enabled AND data migration is disabled
                if (loginSetting.SendLoginCredentials && primaryParent != null)
                {
                    if (primaryParent.isParentLoginRequired == true && !dataMigrationEnabled)
                    {
                        if (parentsDto.LoginCredentialsNotifyBy == NotificationOption.Email)
                        {
                            SendEmailToParentAsync(isNewPrimaryParent, primaryParent, student, school, primaryPassword);
                            Console.WriteLine($"✅ Email sent to primary parent: {primaryParent.Email}");
                        }
                        else if (parentsDto.LoginCredentialsNotifyBy == NotificationOption.Sms)
                        {
                            await SendSmsToParent(primaryParent, student, school, primaryPassword);
                            Console.WriteLine($"✅ SMS sent to primary parent: {primaryParent.PhoneNumber}");
                        }
                    }
                    else if (dataMigrationEnabled)
                    {
                        Console.WriteLine($"⚠️ Email skipped for primary parent {primaryParent.Email} - Data migration is enabled");
                    }
                }


                // Save changes to the database
                await _context.SaveChangesAsync();

                // Prepare the response
                var response = new GetAdmissionParentDto();

                // Primary parent
                if (primaryParent != null)
                {
                    response.PrimaryParent = new ParentDetails
                    {
                        ParentId = primaryParent.Id,
                        FirstName = primaryParent.FirstName,
                        LastName = primaryParent.LastName,
                        Email = primaryParent.Email,
                        PhoneNumber = primaryParent.PhoneNumber,
                        Qualification = primaryParent.Qualification,
                        Relationship = primaryParent.Relationship,
                        Profession = primaryParent.Profession,
                        ParentLoginAccept = primaryParent.isParentLoginRequired,
                        adharcard = primaryParent.AadhaarCard
                    };
                }

                // Secondary parent
                if (secondaryParent != null)
                {
                    response.SecondaryParent = new ParentDetails
                    {
                        ParentId = secondaryParent.Id,
                        FirstName = secondaryParent.FirstName,
                        LastName = secondaryParent.LastName,
                        Email = secondaryParent.Email,
                        PhoneNumber = secondaryParent.PhoneNumber,
                        Qualification = secondaryParent.Qualification,
                        Relationship = secondaryParent.Relationship,
                        Profession = secondaryParent.Profession,
                        ParentLoginAccept = secondaryParent.isParentLoginRequired,
                        adharcard = secondaryParent.AadhaarCard
                    };
                }

                // Guardian
                if (GuardianParent != null)
                {
                    response.Guardian = new ParentDetails
                    {
                        ParentId = GuardianParent.Id,
                        FirstName = GuardianParent.FirstName,
                        LastName = GuardianParent.LastName,
                        Email = GuardianParent.Email,
                        PhoneNumber = GuardianParent.PhoneNumber,
                        Qualification = GuardianParent.Qualification,
                        Relationship = GuardianParent.Relationship,
                        Profession = GuardianParent.Profession,
                        ParentLoginAccept = GuardianParent.isParentLoginRequired,
                        adharcard = GuardianParent.AadhaarCard
                    };
                }

                // Remove cache entry
                _cache.Remove(cacheKey);

                return response;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error in AddParentDetailsAsync: {ex.Message}");
                throw; // Re-throw the exception
            }
        }




        public async Task<Student?> AddContactDetailsAsync(int id, Student student)
        {
            var stu = await _context.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.Divisions)
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Hobbies)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(s => s.StudentId == id);


            if (stu == null) return null;


            var cacheKey = $"Students_{stu.SchoolId}";

            if (stu.Mobile == student.AlternateMobile)
                throw new Exception("Mobile Number and Alternate Mobile Number can't be the same");


            if (stu.Address != student.Address) stu.Address = student.Address;
            //if (stu.City != student.City) stu.City = student.City;
            //if (stu.State != student.State) stu.State = student.State;
            if (stu.PinCode != student.PinCode) stu.PinCode = student.PinCode;
            if (stu.AlternateMobile != student.AlternateMobile) stu.AlternateMobile = student.AlternateMobile;
            if (stu.Landmark != student.Landmark) stu.Landmark = student.Landmark;

            await _context.SaveChangesAsync();

            _cache.Remove(cacheKey);
            return stu;
        }


        public async Task<Student?> AddAcademicDetailsAsync(int Id, Student student)
        {
            var existingStudent = await _context.Students
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Studentsibilings)
                .Include(s => s.studentlanguages)
                .FirstOrDefaultAsync(s => s.StudentId == Id && !s.IsDeleted);

            if (existingStudent is null) throw new Exception("Student details are not found");

            var cacheKey = $"Students_{existingStudent.SchoolId}_{existingStudent.AcademicYearId}";
            //_cache.Remove(cacheKey);

            if (student.AcademicYearId.HasValue)
            {
                var existingyear = await _context.AcademicYear
                    .FirstOrDefaultAsync(c => c.AcademicYearId == student.AcademicYearId);

                if (existingyear is null) throw new Exception("Academic details are not found");

                existingStudent.AcademicYearId = existingyear.AcademicYearId;
            }

            if (student.ClassId.HasValue)
            {
                var existingClass = await _context.Classes
                    .FirstOrDefaultAsync(c => c.ClassId == student.ClassId && c.SchoolId == existingStudent.SchoolId);

                if (existingClass is null) throw new Exception("Class details are not found");

                existingStudent.ClassId = existingClass.ClassId;
            }

            if (student.DivisionId.HasValue)
            {
                var existingDivision = await _context.Divisions
                    .FirstOrDefaultAsync(
                        d => d.DivisionId == student.DivisionId && d.ClassId == existingStudent.ClassId);

                if (existingDivision is null) throw new Exception("Division details are not found");

                existingStudent.DivisionId = existingDivision.DivisionId;
            }

            if (!string.IsNullOrWhiteSpace(student.PreviousSchoolName))
            {
                existingStudent.PreviousSchoolName = student.PreviousSchoolName;
            }

            if (!string.IsNullOrWhiteSpace(student.previousadmissionnumber))
            {
                existingStudent.previousadmissionnumber = student.previousadmissionnumber;
            }
            if (!string.IsNullOrWhiteSpace(student.previousadmissionnumber))
                existingStudent.previousadmissionnumber = student.previousadmissionnumber;

            if (!string.IsNullOrWhiteSpace(student.lastclassattende))
                existingStudent.lastclassattende = student.lastclassattende;

            if (!string.IsNullOrWhiteSpace(student.classto))
                existingStudent.classto = student.classto;

            if (!string.IsNullOrWhiteSpace(student.reasonforleaving))
                existingStudent.reasonforleaving = student.reasonforleaving;

            if (!string.IsNullOrWhiteSpace(student.yearfrom))
                existingStudent.yearfrom = student.yearfrom;

            if (!string.IsNullOrWhiteSpace(student.yearto))
                existingStudent.yearto = student.yearto;

            if (!string.IsNullOrWhiteSpace(student.RequestedPickupPoint))
                existingStudent.RequestedPickupPoint = student.RequestedPickupPoint;

            if (!string.IsNullOrWhiteSpace(student.transportmode))
                existingStudent.transportmode = student.transportmode;

            if (!string.IsNullOrWhiteSpace(student.transfercertificateno))
                existingStudent.transportmode = student.transportmode;


            if (!string.IsNullOrWhiteSpace(student.specificsyllabus))
                existingStudent.specificsyllabus = student.specificsyllabus;

            existingStudent.language = student.language;
            existingStudent.curriculums = student.curriculums;
            existingStudent.issibiling = student.issibiling;

            existingStudent.IsBusFacilityEnabled = student.IsBusFacilityEnabled;


            if (!string.IsNullOrWhiteSpace(student.transfercertificateno))
            {
                existingStudent.transfercertificateno = student.transfercertificateno;
            }

            if (!string.IsNullOrWhiteSpace(student.TransferCerificate))
            {
                existingStudent.TransferCerificate = student.TransferCerificate;
            }

            //if (!string.IsNullOrWhiteSpace(student.Marklist))
            //{
            //    existingStudent.Marklist = student.Marklist;
            //}

            // Update AreaOfInteresets if provided
            // Update AreaOfInteresets if provided
            if (student.AreaOfInteresets != null && student.AreaOfInteresets.Any())
            {
                Console.WriteLine($"Incoming AreaOfInteresets count: {student.AreaOfInteresets.Count}");
                _context.AreaOfInteresets.RemoveRange(existingStudent.AreaOfInteresets);

                foreach (var interest in student.AreaOfInteresets)
                {
                    // Check for null or empty Areaofinterest before adding
                    if (!string.IsNullOrWhiteSpace(interest.Areaofinterest))
                    {
                        existingStudent.AreaOfInteresets?.Add(new AreaOfIntereset
                        {
                            Areaofinterest = interest.Areaofinterest,
                            StudentId = existingStudent.StudentId
                        });
                    }
                }
            }

            if (student.SchoolStreamId.HasValue)
            {
                var stream = await _context.streamschool
                    .FirstOrDefaultAsync(s => s.Id == student.SchoolStreamId && s.schoolId == existingStudent.SchoolId);

                if (stream == null)
                    throw new Exception("Invalid SchoolStreamId or Stream not found for this school.");

                existingStudent.SchoolStreamId = stream.Id;
            }
            else
            {
                existingStudent.SchoolStreamId = null;
            }

            //===================Language Know=============
            if (student.studentlanguages != null && student.studentlanguages.Any())
            {
                _context.studentlanguage.RemoveRange(existingStudent.studentlanguages);
                foreach (var lan in student.studentlanguages)
                {
                    if (!string.IsNullOrWhiteSpace(lan.languages))
                    {
                        existingStudent.studentlanguages?.Add(new studentlanguage
                        {
                            languages = lan.languages,
                            StudentId = existingStudent.StudentId

                        });
                    }
                }
            }
            //===================Siblings Update===================
            if (student.Studentsibilings != null && student.Studentsibilings.Any())
            {
                Console.WriteLine($"Incoming siblings count: {student.Studentsibilings.Count}");

                // Remove existing siblings
                _context.Studentsibiling.RemoveRange(existingStudent.Studentsibilings);

                // Add new siblings
                foreach (var sib in student.Studentsibilings)
                {
                    if (!string.IsNullOrWhiteSpace(sib.sibilingname))
                    {
                        Console.WriteLine($"Adding sibling: Name = {sib.sibilingname}, ClassId = {sib.ClassId}, DivisionId = {sib.divisionId}");

                        existingStudent.Studentsibilings?.Add(new Studentsibiling
                        {
                            sibilingname = sib.sibilingname,
                            StudentId = existingStudent.StudentId,
                            ClassId = sib.ClassId,
                            divisionId = sib.divisionId
                        });
                    }
                    else
                    {
                        Console.WriteLine("Skipped empty sibling name.");
                    }
                }
            }
            else
            {
                Console.WriteLine("No siblings provided.");
            }


            // Update Hobbies if provided
            //if (student.Hobbies != null && student.Hobbies.Any())
            //{
            //    _context.Hobbies.RemoveRange(existingStudent.Hobbies);

            //    foreach (var hobbie in student.Hobbies)
            //    {
            //        // Check for null or empty Hobbie before adding
            //        if (!string.IsNullOrWhiteSpace(hobbie.Hobbie))
            //        {
            //            existingStudent.Hobbies?.Add(new Hobbies
            //            {
            //                Hobbie = hobbie.Hobbie,
            //                StudentId = existingStudent.StudentId
            //            });
            //        }
            //    }
            //}


            //var rollNumber = await GenerateRollNumberAsync(existingStudent.ClassId, existingStudent.DivisionId);
            //existingStudent.RollNo = rollNumber;

            await _context.SaveChangesAsync();
            _context.Entry(existingStudent).State = EntityState.Detached;
            var updatedStudent = await _context.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.Divisions)
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Studentsibilings)
                .Include(s => s.studentlanguages)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(s => s.StudentId == Id);

            _cache.Remove(cacheKey);

            return updatedStudent;
        }

        public async Task<PaginatedList<Student>> GetAllStudentAsyncPagination(int schoolId, int academicYearId, int pageIndex, int pageSize)
        {
            var query = _context.Students
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted && s.AcademicYearId == academicYearId)
                .Include(s => s.Class)
                .ThenInclude(c => c.Divisions)
                .Include(s => s.ParentStudents)
                .ThenInclude(ps => ps.Parent)
                .Include(s => s.AcademicYear)
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Hobbies)
                .OrderByDescending(s => s.CreatedDate)
                .ThenByDescending(s => s.AdmissionNumber);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var students = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            foreach (var student in students)
            {
                var father = student.ParentStudents?.FirstOrDefault(ps => ps.Parent.Relationship == RelationShip.Father)?.Parent?.PhoneNumber;
                student.Mobile = father ?? student.ParentStudents?
                    .FirstOrDefault(ps => ps.Parent != null)
                    ?.Parent?.PhoneNumber;
            }

            return new PaginatedList<Student>(students, pageIndex, totalPages, totalCount);
        }

        //public async Task<List<Student>> GetAllStudentAsync(int schoolId, int academicYearId)
        //{
        //    var cacheKey = $"Students_{schoolId}_{academicYearId}";

        //    if (_cache.TryGetValue(cacheKey, out List<Student>? cachedStudents))
        //    {
        //        return cachedStudents!;
        //    }

        //    var students = await _context.Students
        //        .Where(s => s.SchoolId == schoolId && !s.IsDeleted && s.AcademicYearId == academicYearId)
        //        .Include(s => s.Class)
        //        .ThenInclude(c => c.Divisions)
        //        .Include(s => s.ParentStudents)
        //        .ThenInclude(ps => ps.Parent)

        //        .OrderByDescending(s => s.CreatedDate)
        //        .ThenByDescending(s => s.AdmissionNumber)
        //        .ToListAsync();
        //    Console.WriteLine(students);
        //    foreach (var student in students)
        //    {
        //        var father = student.ParentStudents?.FirstOrDefault(ps => ps.Parent.Relationship == RelationShip.Father)?.Parent?.PhoneNumber;
        //        //student.Mobile = student.ParentStudents?.FirstOrDefault()?.Parent?.PhoneNumber;
        //        student.Mobile = father ?? student.ParentStudents?
        //        .FirstOrDefault(ps => ps.Parent != null)
        //        ?.Parent?.PhoneNumber; ;
        //        student.Email = father ?? student.ParentStudents?.FirstOrDefault(ps => ps.Parent != null)?.Parent?.Email;
        //    }

        //    if (students.Count > 0)
        //    {

        //        _cache.Set(cacheKey, students, new MemoryCacheEntryOptions
        //        {
        //            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
        //            SlidingExpiration = TimeSpan.FromMinutes(2) // Extend cache if accessed frequently
        //        });
        //    }

        //    return students;
        //}
        public async Task<List<GetStudentlistDTO>> GetAllStudentAsync(int schoolId, int academicYearId)
        {
            var cacheKey = $"Students_{schoolId}_{academicYearId}";

            if (_cache.TryGetValue(cacheKey, out List<GetStudentlistDTO>? cachedStudents))
                return cachedStudents!;

            var startTime = DateTime.Now;
            Console.WriteLine("Query Start Time: " + startTime);

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);


            var students = await (
                from s in _context.Students
                where s.SchoolId == schoolId
                      && !s.IsDeleted
                      && s.AcademicYearId == academicYearId

                // Join Classes
                join c in _context.Classes on s.ClassId equals c.ClassId into sc
                from c in sc.DefaultIfEmpty()

                    // Join Divisions
                join d in _context.Divisions on s.DivisionId equals d.DivisionId into sd
                from d in sd.DefaultIfEmpty()

                    // Join Parents (Father > Mother > Guardian)
                join ps in _context.ParentStudents on s.StudentId equals ps.StudentId into psGroup
                from ps in psGroup
                    .Join(_context.Parents.OfType<Parent>(), ps2 => ps2.ParentId, p => p.Id, (ps2, p) => new { ps2.StudentId, Parent = p })
                    .OrderBy(x => x.Parent.Relationship == RelationShip.Father ? 0 :
                                  x.Parent.Relationship == RelationShip.Mother ? 1 :
                                  x.Parent.Relationship == RelationShip.Guardian ? 2 : 3)
                    .Take(1)
                    .DefaultIfEmpty()

                    // Attendance log for today's class/division
                join al in _context.Attendancelogs
                    .Where(al => al.Attendancedate == today
                                 && al.schoolId == schoolId
                                 && al.academicyearId == academicYearId)
                    on new { ClassId = (int?)s.ClassId, DivisionId = (int?)s.DivisionId }
                    equals new { ClassId = (int?)al.ClassId, DivisionId = (int?)al.DivisionId } into alGroup
                from al in alGroup.DefaultIfEmpty()

                    // Attendance record for student
                join a in _context.attendances
                    on new { StudentId = s.StudentId, AttendanceLogId = (int?)al.AttendanceLogId }
                    equals new { StudentId = a.studentid, AttendanceLogId = a.AttendancelogId } into aGroup
                from a in aGroup.DefaultIfEmpty()

                select new GetStudentlistDTO
                {
                    StudentId = s.StudentId,
                    StudentCodePrefix = s.StudentCodePrefix,
                    StudentCodeNumber = s.StudentCodeNumber,
                    AdmissionPrefix = s.AdmissionPrefix,
                    AdmissionNumber = s.AdmissionNumber,
                    RollNo = s.RollNo,
                    FirstName = s.FirstName,
                    MiddleName = string.IsNullOrEmpty(s.MiddelName) || s.MiddelName == "N/A" ? "" : s.MiddelName,
                    LastName = s.LastName,
                    Gender = s.Gender,
                    AdmissionDate = s.AdmissionDate,
                    CreatedDate = s.CreatedDate,

                    Mobile = ps != null ? ps.Parent.PhoneNumber : null,
                    Email = ps != null ? ps.Parent.Email : null,

                    Class = c == null
                        ? new GetClassDTO { ClassId = 0, Name = "No Class Assigned" }
                        : new GetClassDTO { ClassId = c.ClassId, Name = c.Name },

                    Division = d == null
                        ? new GetDivisionDTO { DivisionId = 0, Name = "No Division Assigned", ClassId = 0 }
                        : new GetDivisionDTO { DivisionId = d.DivisionId, Name = d.Name, ClassId = d.ClassId },

                    AttendanceStatus = al == null
                        ? "Not Marked"
                        : (a != null ? "Absent" : "Present")
                })
                .OrderByDescending(s => s.CreatedDate)
                .ThenByDescending(s => s.AdmissionNumber)
                .ToListAsync();


            var endTime = DateTime.Now;
            Console.WriteLine("Query End Time: " + endTime);
            Console.WriteLine("Query Duration: " + (endTime - startTime).TotalMilliseconds + " ms");

            // Cache result
            if (students.Count > 0)
            {
                _cache.Set(cacheKey, students, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(2)
                });
            }

            return students;
        }
        public async Task<List<GetStudentBasicDto>> GetBasicStudentsAsync(int schoolId, int academicYearId)
        {
            return await _context.Students
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted && s.AcademicYearId == academicYearId)
                .Include(s => s.Class)
                .Include(s => s.Division)
                //.Include(s => s.ParentStudents)
                //    .ThenInclude(ps => ps.Parent)
                .Select(s => new GetStudentBasicDto
                {
                    StudentId = s.StudentId,
                    Name = s.FirstName + " " + (s.MiddelName ?? "") + " " + s.LastName,
                    RollNo = s.RollNo,
                    AdmissionDate = s.AdmissionDate,
                    AdmissionNumber = (s.AdmissionPrefix ?? "") + (s.AdmissionNumber ?? ""),
                    ClassName = s.Class != null ? s.Class.Name : null,
                    DivisionName = s.Division != null ? s.Division.Name : null,
                    Gender = s.Gender.ToString(),
                    Email = s.Email,

                    //FatherPhone = s.ParentStudents
                    //    .Where(ps => ps.Parent.Relationship == RelationShip.Father)
                    //    .Select(ps => ps.Parent.PhoneNumber)
                    //    .FirstOrDefault(),

                    //MotherPhone = s.ParentStudents
                    //    .Where(ps => ps.Parent.Relationship == RelationShip.Mother)
                    //    .Select(ps => ps.Parent.PhoneNumber)
                    //    .FirstOrDefault(),

                    //GuardianPhone = s.ParentStudents
                    //    .Where(ps => ps.Parent.Relationship == RelationShip.Guardian)
                    //    .Select(ps => ps.Parent.PhoneNumber)
                    //    .FirstOrDefault(),
                })
                .OrderBy(s => s.RollNo)
                .ToListAsync();
        }




        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            var stud = await _context.Students
                .Where(s => !s.IsDeleted)
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .Include(s => s.StreamSchool)
        .ThenInclude(ss => ss.AcademicsStage)
                .Include(s => s.AcademicYear).Include(s => s.medications)
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Hobbies).Include(s => s.studentlanguages).Include(s => s.Studentsibilings)
                .Include(s => s.Medicalinformations).Include(s => s.Nationality).Include(s => s.Religion).Include(s => s.Caste).Include(s => s.MotherTongue).
                Include(s => s.ResidentStatuses).
                Include(s => s.nameofstates)
                .Include(s => s.District).Include(s => s.Studentsibilings).Include(s => s.StudentParentLoginSettings)
                .FirstOrDefaultAsync(c => c.StudentId == id);

            if (stud == null) return null;

            return stud;
        }

        public async Task<List<Student>> GetStudentsByTeacherIdAsync(string teacherId)
        {
            // Find the class and division assigned to the teacher
            var assignTeacher = await _context.Assignteachers
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .FirstOrDefaultAsync(at => at.teacher_id == teacherId);

            if (assignTeacher == null)
            {
                return null;
            }

            // Fetch students belonging to the assigned class and division
            var students = await _context.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.Divisions)
                .Include(s => s.medications)
                .Where(s => s.ClassId == assignTeacher.class_id && s.DivisionId == assignTeacher.div_id && !s.IsDeleted)
                .ToListAsync();

            return students;
        }

        public async Task<List<GetStudentsInDto>> GetStudentsByClassAndDivisionAsync(int classid, int divisionId)
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Include(s => s.ParentStudents!)
                    .ThenInclude(ps => ps.Parent)
                .Where(s => s.ClassId == classid && s.DivisionId == divisionId && !s.IsDeleted)
                .AsEnumerable() // Fetch from DB first
                .Select(s =>
                {
                    var parent = s.ParentStudents
                                  .Where(ps => ps.Parent.isParentLoginRequired == true)
                                  .Select(ps => ps.Parent)
                                  .FirstOrDefault();

                    return new GetStudentsInDto(
                        s.StudentId,
                        s.RollNo,
                        s.FirstName,
                        s.MiddelName ?? string.Empty,
                        s.LastName,
                        s.Gender,
                        s.dob,
                        s.ClassId,
                        s.Class!.Name,
                        s.DivisionId,
                        s.Division?.Name ?? string.Empty,
                        s.AdmissionPrefix,
                        s.AdmissionNumber,
                        s.AdmissionDate,
                        s.Email,
                        s.Mobile,
                        parent?.Id,
                        parent?.FirstName,
                        parent?.MiddleName ?? string.Empty,
                        parent?.LastName ?? string.Empty,
                        parent?.PhoneNumber,
                        parent?.Relationship,
                        parent?.isParentLoginRequired
                    );
                })
                .ToList(); // Not async anymore

            return students; // No await needed
        }

        public async Task<List<GetStudentsClassInSchoolDto>> GetStudentsByClassDivisionYearSchoolAsync(int classId, int divisionId, int academicYearId, int schoolId)
        {
            _logger.LogInformation("GetStudentsByClassDivisionYearSchoolAsync called - ClassId: {ClassId}, DivisionId: {DivisionId}, AcademicYearId: {AcademicYearId}, SchoolId: {SchoolId}",
                classId, divisionId, academicYearId, schoolId);

            var sortOptionUsed = await _context.RollNoSort
        .Where(r => r.ClassId == classId && r.DivisionId == divisionId && r.AcademicYearId == academicYearId)
        .OrderByDescending(r => r.AssignedOn)
        .Select(r => r.SortOption)
        .FirstOrDefaultAsync() ?? "";

            _logger.LogDebug("Sort option used: {SortOption}", sortOptionUsed);

            var students = await _context.Students
            .Include(s => s.Class)
            .Include(s => s.Division)
            .Include(s => s.AcademicYear)
            .Include(s => s.School)
            .Include(s => s.ParentStudents)
                .ThenInclude(ps => ps.Parent)
            .Include(s => s.medications)
            .Where(s =>
                s.ClassId == classId &&
                s.DivisionId == divisionId &&
                !s.IsDeleted &&
                s.AcademicYearId == academicYearId &&
                s.SchoolId == schoolId)
            .ToListAsync();

            _logger.LogInformation("Found {StudentCount} students in class {ClassId}, division {DivisionId}", students.Count, classId, divisionId);

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateTime todayDateTime = DateTime.Today;

            var todayAttendanceLog = await _context.Attendancelogs
                .FirstOrDefaultAsync(al => al.Attendancedate == today
                                        && al.ClassId == classId
                                        && al.DivisionId == divisionId
                                        && al.schoolId == schoolId
                                        && al.academicyearId == academicYearId);

            List<int> absentStudentIds = new List<int>();
            if (todayAttendanceLog != null)
            {
                absentStudentIds = await _context.attendances
                    .Where(a => a.AttendancelogId == todayAttendanceLog.AttendanceLogId && a.studentid != null)
                    .Select(a => a.studentid)
                    .ToListAsync();

                _logger.LogDebug("Found {AbsentCount} absent students in attendance log", absentStudentIds.Count);
            }

            // ✅ FIX: Fetch all StudentSwipeAttendance records for today BEFORE the Select()
            var studentIds = students.Select(s => s.StudentId).ToList();
            _logger.LogDebug("Fetching StudentSwipeAttendance records for {StudentIdCount} students on {Date}", studentIds.Count, today);

            var todayAttendanceRecords = await _context.StudentSwipeAttendance
                .Where(a => a.Date.Date == todayDateTime
                         && studentIds.Contains(a.StudentId)
                         && !a.IsDeleted)
                .ToDictionaryAsync(a => a.StudentId, a => a.Status);

            _logger.LogInformation("Found {AttendanceRecordCount} StudentSwipeAttendance records for today", todayAttendanceRecords.Count);

            // Log attendance status breakdown
            var presentCount = todayAttendanceRecords.Count(r => r.Value == AttendanceStatus.Present);
            var absentCount = todayAttendanceRecords.Count(r => r.Value == AttendanceStatus.Absent);
            _logger.LogDebug("Attendance breakdown - Present: {PresentCount}, Absent in records: {AbsentCount}", presentCount, absentCount);

            var result = students
                .OrderBy(s => s.RollNo == null || s.RollNo == 0)
                .ThenBy(s => s.RollNo)
                .Select(s =>
                {
                    var parent = s.ParentStudents.FirstOrDefault()?.Parent;

                    // ✅ FIX: Use pre-fetched dictionary - check if record exists AND status is Present
                    AttendanceStatus studentAttendance;
                    if (todayAttendanceRecords.TryGetValue(s.StudentId, out var status))
                    {
                        // Record exists - use the status from StudentSwipeAttendance
                        studentAttendance = (status == AttendanceStatus.Present) ? AttendanceStatus.Present : AttendanceStatus.Absent;
                        _logger.LogTrace("Student {StudentId} ({Name}) - Attendance: {Status}",
                            s.StudentId, s.FirstName, studentAttendance);
                    }
                    else
                    {
                        // No record found - mark as Absent
                        studentAttendance = AttendanceStatus.Absent;
                        _logger.LogTrace("Student {StudentId} ({Name}) - No attendance record, marked Absent",
                            s.StudentId, s.FirstName);
                    }

                    var studentHouseAssignment = _context.StudentHouseAssignments.Where(
                        sh => sh.StudentId == s.StudentId && !sh.IsDeleted
                    )
                    .Include(sh => sh.House)
                    .FirstOrDefault();

                    return new GetStudentsClassInSchoolDto(
                        s.StudentId,
                        s.RollNo,
                        s.FirstName,
                        s.MiddelName ?? string.Empty,
                        s.LastName,
                        s.Gender,
                        s.dob,
                        s.ClassId,
                        s.Class?.Name ?? string.Empty,
                        s.DivisionId,
                        s.Division?.Name ?? string.Empty,
                        parent?.FirstName ?? string.Empty,
                        parent?.MiddleName ?? string.Empty,
                        parent?.LastName ?? string.Empty,
                        parent?.PhoneNumber ?? string.Empty,
                        s.AdmissionPrefix,
                        s.AdmissionNumber,
                        s.AdmissionDate,
                        s.Email,
                        s.Mobile,
                        s.medications != null && s.medications.Any() ? "Medication" : "Healthy",
                        s.ProfileImageName ?? string.Empty,
                        s.dob.HasValue &&
                        s.dob.Value.Month == today.Month &&
                        s.dob.Value.Day == today.Day,
                        sortOptionUsed,
                        studentAttendance,
                        studentHouseAssignment?.House?.HouseName ?? string.Empty,
                        studentHouseAssignment?.House?.HouseColor ?? string.Empty

                    );
                })
                .ToList();

            _logger.LogInformation("Returning {ResultCount} students with attendance data", result.Count);
            return result;
        }


        public async Task<Student?> DeleteStudentAsync(int studentId)
        {
            Student? dbStudent = await GetStudentByIdAsync(studentId);
            if (dbStudent == null) return null;

            var cacheKey = $"Students_{dbStudent.SchoolId}_{dbStudent.AcademicYearId}";

            dbStudent.IsDeleted = true;

            await _context.SaveChangesAsync();

            _cache.Remove(cacheKey);

            return dbStudent;
        }

        public async Task<List<Student>> GetStudentsByParentId(string parentId)
        {
            var studentresults = await _context.ParentStudents
                .Where(ps => ps.ParentId == parentId && !ps.Student.IsDeleted)
                .Include(ps => ps.Student.Class)
                    .ThenInclude(c => c.Assignteachers)
                        .ThenInclude(at => at.teacher)
                .Include(ps => ps.Student.Division)
                .Include(ps => ps.Student.AcademicYear).ThenInclude(ps => ps.School)
                .Include(ps => ps.Student.ParentStudents).ThenInclude(ps => ps.Parent)
                .Select(ps => ps.Student)
                .ToListAsync();

            return studentresults;
        }

        public async Task<List<GetStudentTeacherDto>> GetStudentTeachersAsync(int studentId)
        {
            // Check if student exists and get required fields
            var studentExists = await _context.Students
                .Where(s => s.StudentId == studentId && !s.IsDeleted)
                .Select(s => new { s.SchoolId, s.ClassId })
                .FirstOrDefaultAsync();

            if (studentExists == null) return null;

            // Get the list of teachers with associated subjects
            List<GetStudentTeacherDto> teachers = await _context.Teacher
                .Where(t => t.SchoolId == studentExists.SchoolId &&
                            t.classtimetables.Any(c => c.classId == studentExists.ClassId))
                .Select(t => new GetStudentTeacherDto
                {
                    TeacherId = t.Id,
                    TeacherCodePrefix = t.TeacherCodePrefix,
                    TeacherCodeNumber = t.TeacherCodeNumber,
                    Name = t.FirstName + " " + t.LastName,
                    Designation = t.Position,
                    Email = t.Email,
                    MobileNo = t.PhoneNumber,
                    Subjects = t.TeacherSubject
                        .Where(sub => sub.Subject.SchoolId == studentExists.SchoolId)
                        .Select(sub => sub.Subject.Name)
                        .ToList()
                })
                .ToListAsync();
            return teachers;
        }

        //Student Filter
        public async Task<List<Student>> GetFilteredStudentsAsync(string filterType, DateTime? admissionDate)
        {
            IQueryable<Student> query = _context.Students
                .Where(s => !s.IsDeleted)
                .Include(s => s.Class)
                .Include(s => s.Division);


            // Applying the filter based on filterType
            if (filterType == "Today")
            {
                var today = DateTime.Today;
                query = query.Where(s => s.AdmissionDate == today);
            }
            else if (filterType == "ThisWeek")
            {
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                var endOfWeek = startOfWeek.AddDays(7);
                query = query.Where(s => s.AdmissionDate >= startOfWeek && s.AdmissionDate < endOfWeek);
            }
            else if (filterType == "ThisMonth")
            {
                var startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                query = query.Where(s => s.AdmissionDate >= startOfMonth && s.AdmissionDate <= endOfMonth);
            }

            // Applying admissionDate filter if passed
            if (admissionDate.HasValue)
            {
                query = query.Where(s => s.AdmissionDate == admissionDate.Value.Date);
            }

            return await query.ToListAsync();
        }

        public async Task<List<Student>> SearchStudentsAsync(string? name, string? admissionNumber, string? studentCode)
        {
            // Generate a unique cache key based on all search parameters
            var cacheKey = $"Students_{name?.ToLower()}_{admissionNumber}_{studentCode}";

            // Check the cache
            if (_cache.TryGetValue(cacheKey, out List<Student> cachedStudents))
            {
                return cachedStudents;
            }

            // Build the query
            var query = _context.Students
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Hobbies)
                .Where(s => !s.IsDeleted) // Exclude deleted records
                .AsQueryable();

            // Filter by name (FirstName, LastName, or full name)
            if (!string.IsNullOrEmpty(name))
            {
                string nameLower = name.ToLower().Trim();

                if (nameLower.Contains(' '))
                {
                    var parts = nameLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var part in parts)
                    {
                        query = query.Where(s =>
                            EF.Functions.Like(
                                (s.FirstName + " " + (s.MiddelName ?? "") + " " + s.LastName).ToLower(),
                                $"%{part}%"
                            ));
                    }
                }
                else
                {
                    query = query.Where(s =>
                        EF.Functions.Like(s.FirstName.ToLower(), $"%{nameLower}%") ||
                        (s.MiddelName != null && EF.Functions.Like(s.MiddelName.ToLower(), $"%{nameLower}%")) ||
                        EF.Functions.Like(s.LastName.ToLower(), $"%{nameLower}%"));
                }
            }


            // Filter by admission number
            if (!string.IsNullOrEmpty(admissionNumber))
            {
                query = query.Where(s => s.AdmissionPrefix + s.AdmissionNumber == admissionNumber);
            }

            // Filter by student code (concatenated fields)
            if (!string.IsNullOrEmpty(studentCode))
            {
                query = query.Where(s => (s.StudentCodePrefix + s.StudentCodeNumber) == studentCode);
            }

            // Execute the query
            var students = await query.ToListAsync();

            // Cache the results
            if (students.Any())
            {
                _cache.Set(cacheKey, students, TimeSpan.FromMinutes(5));
            }

            return students;
        }

        public async Task<Student?> UpdateStudetAsync(int Id, Student student)
        {
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == Id && !s.IsDeleted);

            if (existingStudent is null) return null;

            // ✅ Null-safe Aadhaar check
            if (student.AadhaarCardNumber.HasValue && student.AadhaarCardNumber.Value != 0)
            {
                var studentAadhaarCard = await _context.Students
                    .FirstOrDefaultAsync(s =>
                        s.AadhaarCardNumber == student.AadhaarCardNumber &&
                        s.StudentId != Id);
                if (studentAadhaarCard != null)
                    throw new Exception("Aadhaar Card Number already exists");
            }

            var cacheKey = $"Students_{existingStudent.SchoolId}_{existingStudent.AcademicYearId}";

            // ✅ Update properties with null coalescing
            existingStudent.FirstName = student.FirstName ?? existingStudent.FirstName;
            existingStudent.MiddelName = student.MiddelName ?? existingStudent.MiddelName;
            existingStudent.LastName = student.LastName ?? existingStudent.LastName;
            existingStudent.dob = student.dob;
            existingStudent.Gender = student.Gender;
            existingStudent.AdmissionDate = student.AdmissionDate;

            // ✅ Handle optional foreign keys with default fallback
            if (!student.casteId.HasValue || student.casteId == 0)
                student.casteId = await GetDefaultIdAsync(_context.Castes);
            existingStudent.casteId = student.casteId;

            if (!student.nationalityId.HasValue || student.nationalityId == 0)
                student.nationalityId = await GetDefaultIdAsync(_context.Nationalities);
            existingStudent.nationalityId = student.nationalityId;

            if (!student.residentstatus.HasValue || student.residentstatus == 0)
                student.residentstatus = await GetDefaultIdAsync(_context.Residentstatuses);
            existingStudent.residentstatus = student.residentstatus;

            if (!student.mystateId.HasValue || student.mystateId == 0)
                student.mystateId = await GetDefaultIdAsync(_context.nameofstates);
            existingStudent.mystateId = student.mystateId;

            if (!student.mydistrictId.HasValue || student.mydistrictId == 0)
                student.mydistrictId = await GetDefaultIdAsync(_context.Districts);
            existingStudent.mydistrictId = student.mydistrictId;

            if (!student.mothertongueId.HasValue || student.mothertongueId == 0)
                student.mothertongueId = await GetDefaultIdAsync(_context.MotherTongues);
            existingStudent.mothertongueId = student.mothertongueId;

            if (!student.ReligionId.HasValue || student.ReligionId == 0)
                student.ReligionId = await GetDefaultIdAsync(_context.Religions);
            existingStudent.ReligionId = student.ReligionId;

            // ✅ Update other nullable fields with null coalescing
            existingStudent.category = student.category ?? existingStudent.category ?? "N/A";
            existingStudent.City = student.City ?? existingStudent.City ?? "N/A";
            existingStudent.BloodType = student.BloodType ?? existingStudent.BloodType ?? "N/A";
            existingStudent.Address = student.Address ?? existingStudent.Address ?? "N/A";
            existingStudent.Landmark = student.Landmark ?? existingStudent.Landmark ?? "N/A";
            existingStudent.PinCode = student.PinCode ?? existingStudent.PinCode;
            existingStudent.AadhaarCardNumber = student.AadhaarCardNumber ?? existingStudent.AadhaarCardNumber;

            // ✅ Only update file paths if new ones provided
            if (!string.IsNullOrEmpty(student.ProfileImageName))
                existingStudent.ProfileImageName = student.ProfileImageName;

            if (!string.IsNullOrEmpty(student.BirthCertificate))
                existingStudent.BirthCertificate = student.BirthCertificate;

            if (!string.IsNullOrEmpty(student.Ocicard))
                existingStudent.Ocicard = student.Ocicard;

            if (!string.IsNullOrEmpty(student.passportcopy))
                existingStudent.passportcopy = student.passportcopy;

            await _context.SaveChangesAsync();
            _context.Entry(existingStudent).State = EntityState.Detached;

            var updatedStudent = await _context.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.Divisions)
                .Include(s => s.AreaOfInteresets)
                .Include(s => s.Hobbies)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(s => s.StudentId == Id);

            _cache.Remove(cacheKey);
            return updatedStudent;
        }


        public async Task<List<Student>?> GetStudentsByAcademicYearAsync(int schoolId, int academicYearId)
        {
            return await _context.Students
                .Where(s => s.SchoolId == schoolId && s.AcademicYearId == academicYearId && !s.IsDeleted)
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .Include(s => s.AcademicYear)
                .OrderByDescending(s => s.CreatedDate)
                .ThenByDescending(s => s.AdmissionNumber)
                .ToListAsync();
        }


        public async Task<List<Student>?> GetSiblingsAsync(string parentId)
        {
            // Fetch all student IDs for the given parent
            var studentIds = await _context.ParentStudents
                .Where(ps => ps.ParentId == parentId)
                .Select(ps => ps.StudentId)
                .ToListAsync();

            // Fetch all students in a single query
            var students = await _context.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.Divisions)
                .Where(s => studentIds.Contains(s.StudentId))
                .ToListAsync();

            return students;
        }


        public IQueryable<Student> GetAllStudentsQueryable()
        {
            return _context.Students.AsQueryable();
        }

        public async Task<ImportResultDto> ImportStudentAsync(List<StudentBulkImportDto> students, int schoolId,
            int academicYearId)
        {
            var importResult = new ImportResultDto();

            var cacheKey = $"Students_{schoolId}";

            // Fetch required data in a single query
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == schoolId);
            if (school == null) throw new Exception("School details not found");

            var currentAcademicYear = await _context.AcademicYear
                .AsNoTracking()
                .FirstOrDefaultAsync(ay => ay.SchoolId == schoolId && ay.IsCurrentlyActive);
            if (currentAcademicYear == null)
            {
                return new ImportResultDto { ErrorMessage = "No active academic year found for the school." };
            }

            // Fetch existing students for duplicate checking
            var existingStudentKeys = new HashSet<string>(
                await _context.Students
                    .Where(s => s.SchoolId == schoolId)
                    .Select(s => $"{s.FirstName}-{s.LastName}-{s.dob:yyyy-MM-dd}")
                    .ToListAsync()
            );

            // Prepare bulk insert collections
            var newStudents = new List<Student>();
            var parentStudents = new List<ParentStudent>();
            var parentCache = new ConcurrentDictionary<string, Parent>();

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var student in students)
                {
                    // Validate input
                    if (string.IsNullOrWhiteSpace(student.StudentData.FirstName) ||
                        string.IsNullOrWhiteSpace(student.StudentData.LastName) ||
                        student.StudentData.dob == default(DateOnly))
                    {
                        importResult.FailedRows.Add(new ImportFailedCase
                        {
                            StudentName = $"{student.StudentData.FirstName} {student.StudentData.LastName}",
                            Reason = "Invalid input data"
                        });
                        continue;
                    }

                    // Check for duplicates
                    var studentKey =
                        $"{student.StudentData.FirstName}-{student.StudentData.LastName}-{student.StudentData.dob:yyyy-MM-dd}";
                    if (existingStudentKeys.Contains(studentKey))
                    {
                        importResult.FailedRows.Add(new ImportFailedCase
                        {
                            StudentName = $"{student.StudentData.FirstName} {student.StudentData.LastName}",
                            Reason = "Student already exists"
                        });
                        continue;
                    }

                    // Upsert parents
                    var primaryParent = await UpsertParentAsync(student.PrimaryParent, schoolId, parentCache);
                    var secondaryParent = student.SecondaryParent != null
                        ? await UpsertParentAsync(student.SecondaryParent, schoolId, parentCache)
                        : null;

                    // Generate a unique student code
                    var studentCode = await _generateCode.GenerateCodeAsync(school, 1);
                    if (string.IsNullOrEmpty(studentCode))
                        throw new Exception("Failed to generate student code.");

                    var StudentCodePrefix = school.StudentPrefix;
                    var StudentCodeNumber = studentCode;

                    // Generate roll number and admission number in one place
                    //var RollNo = await GenerateRollNumberAsync(student.ClassId, student.DivisionId);
                    //var AdmissionPrefix = school.AdmissionNumberPrefix;

                    // Generate and update the admission number
                    //var AdmissionNumber = await GenerateAdmissionNumber(school, student.StudentId, school.NumberOfDigit);

                    // Add the new student
                    var newStudent = new Student
                    {
                        FirstName = student.StudentData.FirstName,
                        LastName = student.StudentData.LastName,
                        dob = student.StudentData.dob,
                        AdmissionDate = student.StudentData.AdmissionDate,
                        //IsBusFacilityEnabled = student.StudentData.IsBusFacilityEnabled,
                        //RequestedPickupPoint = student.StudentData.RequestedPickupPoint,
                        SchoolId = schoolId,
                        AcademicYearId = currentAcademicYear.AcademicYearId,
                        StudentCodePrefix = StudentCodePrefix,
                        StudentCodeNumber = StudentCodeNumber
                    };
                    newStudents.Add(newStudent);

                    // Prepare parent-student relationships
                    if (primaryParent != null)
                    {
                        parentStudents.Add(new ParentStudent
                        {
                            ParentId = primaryParent.Id,
                            Student = newStudent
                        });
                    }

                    if (secondaryParent != null)
                    {
                        parentStudents.Add(new ParentStudent
                        {
                            ParentId = secondaryParent.Id,
                            Student = newStudent
                        });
                    }
                }

                // Bulk insert new students
                if (newStudents.Any())
                {
                    await _context.Students.AddRangeAsync(newStudents);
                    await _context.SaveChangesAsync(); // StudentIds are now available

                    // Bulk insert ParentStudent relationships
                    if (parentStudents.Any())
                    {
                        await _context.ParentStudents.AddRangeAsync(parentStudents);
                        await _context.SaveChangesAsync();
                    }
                }

                // Commit the transaction
                await transaction.CommitAsync();

                importResult.SuccessCount = students.Count - importResult.FailedRows.Count;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                importResult.ErrorMessage = ex.Message;
            }

            _cache.Remove(cacheKey);
            return importResult;
        }

        //=====================================================================================================================================
        // Private class 
        private async Task<(Parent parent, bool isNewParent, string password)> HandleParentAsync(
            CreateParentDTO parentDto,
            Student student, School school
        )
        {
            Parent? existingParent = null;

            //ONLY search for existing parent if we have Email, Phone, or Aadhaar
            bool hasIdentifier = !string.IsNullOrWhiteSpace(parentDto.Email) ||
                                 !string.IsNullOrWhiteSpace(parentDto.PhoneNumber) ||
                                 !string.IsNullOrWhiteSpace(parentDto.adharcard);

            if (hasIdentifier)
            {
                var baseQuery = _context.Parents
                    .Include(p => p.ParentStudents)
                    .Where(p => p.SchoolId == school.Id &&
                                p.Relationship == parentDto.Relationship &&
                                !p.IsDeleted);

                // Try Email match (only if provided)
                if (!string.IsNullOrWhiteSpace(parentDto.Email))
                {
                    var emailLower = parentDto.Email.Trim().ToLower();
                    existingParent = await baseQuery
                        .FirstOrDefaultAsync(p => p.Email != null && p.Email.ToLower() == emailLower);
                }

                // Try Phone match (only if provided and email didn't match)
                if (existingParent == null && !string.IsNullOrWhiteSpace(parentDto.PhoneNumber))
                {
                    var phone = parentDto.PhoneNumber.Trim();
                    existingParent = await baseQuery
                        .FirstOrDefaultAsync(p => p.PhoneNumber != null && p.PhoneNumber == phone);
                }

                // Try Aadhaar match (only if provided and still no match)
                if (existingParent == null && !string.IsNullOrWhiteSpace(parentDto.adharcard))
                {
                    existingParent = await baseQuery
                        .FirstOrDefaultAsync(p => p.AadhaarCard == parentDto.adharcard);
                }
            }

            bool isNewParent = false;
            var password = PasswordGenerator.GeneratePassword();

            if (existingParent != null)
            {
                // Update existing parent
                existingParent.FirstName = parentDto.FirstName?.Trim();
                existingParent.LastName = parentDto.LastName?.Trim();

                if (!string.IsNullOrWhiteSpace(parentDto.PhoneNumber))
                    existingParent.PhoneNumber = parentDto.PhoneNumber;

                if (!string.IsNullOrWhiteSpace(parentDto.Email))
                    existingParent.Email = parentDto.Email;

                existingParent.Qualification = parentDto.Qualification;
                existingParent.Profession = parentDto.Profession;
                existingParent.isParentLoginRequired = parentDto.isParentLoginRequired;
                existingParent.SchoolId = school.Id;
                existingParent.AadhaarCard = parentDto.adharcard;
                existingParent.AnnualIncome = parentDto.annualincome;

                await _context.SaveChangesAsync();

            }
            else
            {
                // ✅ Safe username generation (handles null email)
                var usernameBase = !string.IsNullOrWhiteSpace(parentDto.Email)
                    ? parentDto.Email.Split('@')[0]
                    : (!string.IsNullOrWhiteSpace(parentDto.PhoneNumber)
                        ? new string(parentDto.PhoneNumber.Where(char.IsDigit).ToArray())
                        : $"parent_{parentDto.Relationship.ToString().ToLower()}");

                var username = $"{usernameBase}_{Guid.NewGuid()}";

                var newParent = new Parent
                {
                    UserName = username,
                    FirstName = parentDto.FirstName?.Trim(),
                    LastName = parentDto.LastName?.Trim(),
                    PhoneNumber = parentDto.PhoneNumber,
                    Email = parentDto.Email,
                    Qualification = parentDto.Qualification,
                    Profession = parentDto.Profession,
                    Relationship = parentDto.Relationship,
                    isParentLoginRequired = parentDto.isParentLoginRequired,
                    SchoolId = school.Id,
                    AadhaarCard = parentDto.adharcard,
                    AnnualIncome = parentDto.annualincome,
                };

                var result = await _userManager.CreateAsync(newParent, password);
                if (!result.Succeeded) return (null, false, password);

                var roleResult = await _userManager.AddToRoleAsync(newParent, "Parent");
                if (!roleResult.Succeeded) return (null, false, password);

                existingParent = newParent;
                isNewParent = true;
            }

            // Link parent to student
            var isAlreadyLinked = await _context.ParentStudents
                .AnyAsync(ps => ps.ParentId == existingParent.Id && ps.StudentId == student.StudentId);

            if (!isAlreadyLinked)
            {
                _context.ParentStudents.Add(new ParentStudent
                {
                    ParentId = existingParent.Id,
                    StudentId = student.StudentId
                });
            }

            return (existingParent, isNewParent, password);
        }
        private async Task<(Parent parent, bool isNewParent, string password)> HandleGuardianAsync(
        CreateGuardianDTO guardianDto, Student student, School school)
        {
            // Try to find parent by email/phone
            var existingParent = await _context.Parents
                .FirstOrDefaultAsync(p => p.Email == guardianDto.Email && p.PhoneNumber == guardianDto.PhoneNumber);

            if (existingParent != null)
            {
                //  Do NOT overwrite login requirement if this is the same as the primary parent
                // Just add guardian-specific fields
                existingParent.relation = guardianDto.Relation;
                existingParent.GuardianType = guardianDto.GuardianType;

                // Important: only update login if the parent did not already have it set to true
                if (existingParent.isParentLoginRequired != true)
                {
                    existingParent.isParentLoginRequired = guardianDto.isParentLoginRequired;
                }

                await _context.SaveChangesAsync();
                return (existingParent, false, "");
            }

            // Otherwise create new parent account
            var (parent, isNew, password) = await HandleParentAsync(guardianDto, student, school);

            parent.relation = guardianDto.Relation;
            parent.GuardianType = guardianDto.GuardianType;
            await _context.SaveChangesAsync();

            return (parent, isNew, password);
        }



        private async Task<Parent> UpsertParentAsync(CreateParentDTO parentDto, int schoolId,
            ConcurrentDictionary<string, Parent> parentCache)
        {
            if (parentDto == null || string.IsNullOrWhiteSpace(parentDto.PhoneNumber))
                return null;

            // Check in cache
            if (parentCache.TryGetValue(parentDto.PhoneNumber, out var existingParent))
                return existingParent;

            // Check in database
            existingParent = await _context.Parents
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PhoneNumber == parentDto.PhoneNumber && p.SchoolId == schoolId);

            if (existingParent != null)
            {
                // Add to cache for future use
                parentCache[parentDto.PhoneNumber] = existingParent;
                return existingParent;
            }

            var username = $"{parentDto.Email.Split('@')[0]}_{Guid.NewGuid()}";

            // Create new parent and add to DB
            var newParent = new Parent
            {
                UserName = username,
                Email = parentDto.Email,
                PhoneNumber = parentDto.PhoneNumber,
                FirstName = parentDto.FirstName?.Trim(),
                LastName = parentDto.LastName?.Trim(),
                Relationship = parentDto.Relationship,
                SchoolId = schoolId,
                Profession = parentDto.Profession,
                Qualification = parentDto.Qualification,
                isParentLoginRequired = parentDto.isParentLoginRequired,
            };

            //await _context.Parents.AddAsync(newParent);
            var result = await _userManager.CreateAsync(newParent);
            if (!result.Succeeded) return null;

            var roleResult = await _userManager.AddToRoleAsync(newParent, "Parent");
            if (!roleResult.Succeeded) return null;

            await _context.SaveChangesAsync();

            // Safely add new parent to cache
            parentCache.TryAdd(parentDto.PhoneNumber, newParent);

            return newParent;
        }

        private void SendExistingParentNotificationInBackgroundAsync(Parent parent, Student student, School school)
        {
            _logger.LogInformation("📧 SendExistingParentNotificationInBackgroundAsync - Queueing notification for: {Email}", parent?.Email ?? "NULL");

            _ = Task.Run(async () =>
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var studentHelper = scope.ServiceProvider.GetRequiredService<StudentHelper>();
                        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var logger = scope.ServiceProvider.GetRequiredService<ILogger<StudentRepository>>();

                        logger.LogInformation("📤 Sending existing parent notification to: {Email}", parent.Email);
                        var mailResult = await studentHelper.SendExistingParentNotificationAsync(student, school, parent);

                        var emailLog = new EmailServiceLog
                        {
                            FromEmail = school.Email,
                            Role = "Parent",
                            ToEmail = parent.Email,
                            Description = mailResult.message,
                            IsFail = !mailResult.success,
                            IsSent = mailResult.success,
                            SendAt = DateTime.Now
                        };

                        dbContext.EmailServiceLogs.Add(emailLog);
                        await dbContext.SaveChangesAsync();

                        logger.LogInformation(mailResult.success
                            ? "✅ Existing parent notification sent to: {Email}"
                            : "❌ Failed to send existing parent notification to: {Email}", parent.Email);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "💥 Failed to send existing parent notification to: {Email}", parent.Email);

                    // Log failure to database in a separate scope
                    try
                    {
                        using (var scope = _serviceProvider.CreateScope())
                        {
                            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                            var emailLog = new EmailServiceLog
                            {
                                FromEmail = school.Email,
                                Role = "Parent",
                                ToEmail = parent.Email,
                                Description = $"Mail send failed: {ex.Message}",
                                IsFail = true,
                                IsSent = false,
                                SendAt = DateTime.Now
                            };

                            dbContext.EmailServiceLogs.Add(emailLog);
                            await dbContext.SaveChangesAsync();
                        }
                    }
                    catch (Exception dbEx)
                    {
                        _logger.LogError(dbEx, "💥 Failed to log email error to database for: {Email}", parent.Email);
                    }
                }
            });
        }

        private void SendEmailToParentAsync(bool isNewParent, Parent parent, Student student, School school,
        string password, bool forceSendEmail = false)
        {
            // ✅ Add comprehensive entry logging
            _logger.LogInformation("📧 SendEmailToParentAsync ENTRY - Parent: {Email}, Student: {StudentName}, School: {SchoolName}, IsNew: {IsNew}, LoginRequired: {LoginRequired}, Forced: {Forced}",
                parent?.Email ?? "NULL", $"{student?.FirstName} {student?.LastName}", school?.SchoolName, isNewParent, parent?.isParentLoginRequired, forceSendEmail);

            // ✅ Validate inputs
            if (parent == null)
            {
                _logger.LogError("❌ SendEmailToParentAsync - Parent is NULL");
                return;
            }

            if (student == null)
            {
                _logger.LogError("❌ SendEmailToParentAsync - Student is NULL");
                return;
            }

            if (school == null)
            {
                _logger.LogError("❌ SendEmailToParentAsync - School is NULL");
                return;
            }

            if (string.IsNullOrWhiteSpace(parent.Email))
            {
                _logger.LogWarning("⚠️ SendEmailToParentAsync - Parent email is empty for {ParentName}",
                    $"{parent.FirstName} {parent.LastName}");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("⚠️ SendEmailToParentAsync - Password is empty for parent {Email}", parent.Email);
                return;
            }

            // ✅ Check sending conditions
            bool shouldSend = (parent.isParentLoginRequired == true && isNewParent) || forceSendEmail;

            _logger.LogInformation("📊 Email Send Condition Check - ShouldSend: {ShouldSend}, LoginRequired: {LoginRequired}, IsNew: {IsNew}, Forced: {Forced}",
                shouldSend, parent.isParentLoginRequired, isNewParent, forceSendEmail);

            if (shouldSend)
            {
                _logger.LogInformation("🎯 Email conditions met - Queueing email task for: {Email}", parent.Email);

                _ = Task.Run(async () =>
                {
                    _logger.LogInformation("🚀 Email task STARTED for parent: {Email}", parent.Email);

                    try
                    {
                        using (var scope = _serviceProvider.CreateScope())
                        {
                            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                            var logger = scope.ServiceProvider.GetRequiredService<ILogger<StudentRepository>>();
                            var studentHelper = scope.ServiceProvider.GetRequiredService<StudentHelper>();

                            logger.LogInformation("🔧 Scoped services resolved successfully for: {Email}", parent.Email);

                            // ✅ Call email helper
                            logger.LogInformation("📤 Calling SendWelcomeEmailAsync for: {Email}", parent.Email);
                            var mailResult = await studentHelper.SendWelcomeEmailAsync(student, school, parent, password);

                            logger.LogInformation("📬 SendWelcomeEmailAsync returned - Success: {Success}, Message: '{Message}'",
                                mailResult.success, mailResult.message);

                            // ✅ Log to database
                            var emailLog = new EmailServiceLog
                            {
                                FromEmail = school.Email,
                                Role = "Parent",
                                ToEmail = parent.Email,
                                Description = mailResult.message,
                                IsFail = !mailResult.success,
                                IsSent = mailResult.success,
                                SendAt = DateTime.Now
                            };

                            dbContext.EmailServiceLogs.Add(emailLog);
                            await dbContext.SaveChangesAsync();

                            logger.LogInformation("💾 Email log saved to database for: {Email}", parent.Email);

                            if (mailResult.success)
                            {
                                logger.LogInformation("✅ Email sent successfully to parent: {Email}, Message: {Message}",
                                    parent.Email, mailResult.message);
                            }
                            else
                            {
                                logger.LogError("❌ Email failed to send to parent: {Email}, Error: {Error}",
                                    parent.Email, mailResult.message);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "💥 CRITICAL ERROR in email task for parent: {Email} - {ErrorMessage}",
                            parent.Email, ex.Message);

                        // ✅ Try to log failure to database even if main process failed
                        try
                        {
                            using (var scope = _serviceProvider.CreateScope())
                            {
                                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                                var emailLog = new EmailServiceLog
                                {
                                    FromEmail = school.Email,
                                    Role = "Parent",
                                    ToEmail = parent.Email,
                                    Description = $"Exception: {ex.Message}",
                                    IsFail = true,
                                    IsSent = false,
                                    SendAt = DateTime.Now
                                };

                                dbContext.EmailServiceLogs.Add(emailLog);
                                await dbContext.SaveChangesAsync();

                                _logger.LogInformation("💾 Error log saved to database for: {Email}", parent.Email);
                            }
                        }
                        catch (Exception dbEx)
                        {
                            _logger.LogError(dbEx, "💥 Failed to log email error to database for: {Email}", parent.Email);
                        }
                    }
                });

                _logger.LogInformation("⏰ Email task queued successfully for: {Email}", parent.Email);
            }
            else
            {
                _logger.LogWarning("🚫 Email NOT sent to parent: {Email} - LoginRequired: {LoginRequired}, IsNew: {IsNew}, Forced: {Forced}",
                    parent.Email, parent.isParentLoginRequired, isNewParent, forceSendEmail);
            }
        }
        //=================================================================================================================


        public async Task<List<StudentExamDTO>> GetStudentExamsAsync(int studentId, int academicyearId)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.AcademicYearId == academicyearId);

            int? classId = null;
            int? divisionId = null;

            if (student != null)
            {
                classId = student.ClassId;
                divisionId = student.DivisionId;
            }
            else
            {
                // Look into promotions table if not found in current Students table
                var promotion = await _context.promotion
                    .FirstOrDefaultAsync(p => p.studentId == studentId && p.fromAcademicyear == academicyearId);

                if (promotion != null)
                {
                    classId = promotion.fromClassId;
                    divisionId = promotion.fromDivisionId;
                }
            }

            if (classId == null || divisionId == null)
                return new List<StudentExamDTO>();

            // ✅ Get published result exams for that class/division/year
            var publishedExams = await _context.studentresultpublish
                .Where(p => p.classId == classId && p.divisionId == divisionId &&
                            p.AcademicYearId == academicyearId && p.IsPublished == true)
                .Select(p => new { p.ExamId, p.PublishedDate })
                .ToListAsync();

            if (!publishedExams.Any())
                return new List<StudentExamDTO>(); // No published results yet

            var publishedExamIds = publishedExams.Select(p => p.ExamId).ToList();

            // ✅ Get exam timetable data for only published exams
            var examData = await _context.examtimetables
                .Where(e => publishedExamIds.Contains(e.ExamID))
                .Include(e => e.examsubjects)
                .Include(e => e.Results)
                    .ThenInclude(r => r.studentsresults.Where(sr => sr.studentid == studentId))
                .AsNoTracking()
                .ToListAsync();

            // ✅ Get submission info
            var submissionData = await _context.StudentResultSubmission
                .Where(s => s.classId == classId && s.divisionId == divisionId && s.AcademicYearId == academicyearId)
                .ToListAsync();

            var exams = examData.Select(e =>
            {
                var submission = submissionData.FirstOrDefault(s => s.ExamId == e.ExamID);
                var publishInfo = publishedExams.FirstOrDefault(p => p.ExamId == e.ExamID);

                var totalMarks = e.examsubjects.Sum(es => es.ExamTotalMarks ?? 0);

                var achievedMarks = e.Results
                    .SelectMany(r => r.studentsresults)
                    .Where(sr => sr.studentid == studentId)
                    .Sum(sr =>
                    {
                        int wm = 0, pm = 0, im = 0, vm = 0;
                        int.TryParse(sr.WrittenMarks, out wm);
                        int.TryParse(sr.PracticalMarks, out pm);
                        int.TryParse(sr.InternalMarks, out im);
                        int.TryParse(sr.VivaMarks, out vm);
                        return wm + pm + im + vm;
                    });

                decimal? percentage = null;
                if (totalMarks > 0 && achievedMarks > 0)
                {
                    percentage = Math.Round((decimal)achievedMarks / totalMarks * 100, 2);
                }

                return new StudentExamDTO
                {
                    ExamId = e.ExamID,
                    ExamName = e.ExamName ?? "N/A",
                    ExamStartDate = e.fromdate,
                    ExamEndDate = e.todate,
                    TotalMarks = totalMarks,
                    TotalAchievedMarks = achievedMarks,
                    TotalPercentage = percentage,

                    //  Result submission info
                    IsSubmitted = submission?.IsSubmitted ?? false,
                    SubmissionDate = submission?.SubmissionDate,

                    // Result publication info
                    IsResultPublished = true,
                    ResultPublishedDate = publishInfo?.PublishedDate
                };
            }).ToList();

            return exams;
        }



        public async Task<List<GetStudentsInClassDto>> GetStudentsInClass(string teacherId, int classId, int divisionId)
        {
            var teacher = await _context.Teacher.FindAsync(teacherId);
            if (teacher is null) throw new Exception("Teacher details not found");

            // Check if the teacher is a class teacher for the given class and division
            var isClassTeacher = await _context.Assignteachers
                .AnyAsync(at => at.teacher_id == teacherId && at.class_id == classId && at.div_id == divisionId);

            // If the teacher is not a class teacher, get their first assigned class
            if (!isClassTeacher)
            {
                var firstAssignedClass = await _context.TeacherClasses
                    .Where(tc => tc.TeacherId == teacherId)
                    .OrderBy(tc => tc.ClassId) // Get the first assigned class
                    .FirstOrDefaultAsync();

                if (firstAssignedClass is null) throw new Exception("Teacher is not assigned to any class");

                // Override classId and divisionId with the teacher's first assigned class
                classId = firstAssignedClass.ClassId;
                divisionId = firstAssignedClass.DivisionId;
            }

            var students = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Include(s => s.ParentStudents!)
                    .ThenInclude(ps => ps.Parent)
                .Include(s => s.AcademicYear)
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && !s.IsDeleted) // Apply filtering
                .Select(s => new GetStudentsInClassDto
                (
                    s.StudentId,
                    s.RollNo,
                    s.FirstName,
                    s.MiddelName ?? string.Empty, // Fixed typo
                    s.LastName,
                    s.Gender,
                    s.dob, // Fixed typo
                    s.ClassId,
                    s.Class!.Name,
                    s.DivisionId,
                    s.Division!.Name ?? string.Empty,
                    s.ParentStudents.FirstOrDefault()!.Parent!.Id ?? string.Empty,
                    s.ParentStudents.FirstOrDefault()!.Parent!.FirstName ?? string.Empty,
                    s.ParentStudents.FirstOrDefault()!.Parent!.MiddleName ?? string.Empty,
                    s.ParentStudents.FirstOrDefault()!.Parent!.LastName ?? string.Empty,
                    s.ParentStudents.FirstOrDefault()!.Parent!.PhoneNumber ?? string.Empty,
                    s.AdmissionPrefix,
                    s.AdmissionNumber,
                    s.AdmissionDate,

                    s.Email,
                    s.Mobile
                ))
                .ToListAsync();

            return students;
        }

        public async Task<List<GetStudentTeachersDto>> GetTeachers(int studentId)
        {
            var parents = await _context.TeacherClasses
                .Where(ps => ps.Class.Students.First().StudentId == studentId)
                .Select(ps => new GetStudentTeachersDto
                {
                    TeacherId = ps.TeacherId,
                    TeacherName = ps.Teacher.FirstName + " " + ps.Teacher.LastName,
                    SubjectId = ps.Teacher.TeacherSubject.First().subjectId,
                    SubjectName = ps.Teacher.TeacherSubject.First().Subject.Name,
                    ProfileImage = ps.Teacher.ProfileImageName,

                })
                .ToListAsync();

            return parents;
        }
        public async Task<GetAdmissionParentDto?> UpdateParentDetailsAsync(int schoolId, int studentId, UpdateParentRequestDto dto)
        {
            var school = await _context.Schools.FindAsync(schoolId);
            var student = await _context.Students.FindAsync(studentId);

            if (school == null || student == null)
                throw new Exception("School or Student not found");
            // ---------- Update IsParentStaff flag ----------
            student.isparentstaff = dto.Isparentstaff;
            _context.Students.Update(student);

            // ---------- Fetch global login preference ----------
            var loginSetting = await _context.StudentParentLoginSettings
                .FirstOrDefaultAsync(x => x.StudentId == student.StudentId);

            bool sendLoginCredentials = loginSetting?.SendLoginCredentials ?? false;
            NotificationOption notifyBy = loginSetting?.NotifyBy ?? NotificationOption.Email;

            var response = new GetAdmissionParentDto();

            // ---------- Primary Parent Update ----------
            if (dto.PrimaryParent != null)
            {
                var result = string.IsNullOrEmpty(dto.PrimaryParent.ParentId)
                    ? await CreateParentAsync(dto.PrimaryParent, school, student)
                    : await UpdateParentAsync(dto.PrimaryParent, school, student);

                if (sendLoginCredentials && (result.UpdatedParent.isParentLoginRequired ?? false) && (result.ShouldSendEmail || result.LoginRequiredChanged))
                {
                    NotifyParent(result, student, school, notifyBy);
                }


                response.PrimaryParent = MapToParentDetails(result.UpdatedParent);
            }

            // ---------- Secondary Parent Update ----------
            //if (dto.SecondaryParent != null)
            //{
            //    var result = string.IsNullOrEmpty(dto.SecondaryParent.ParentId)
            //        ? await CreateParentAsync(dto.SecondaryParent, school, student)
            //        : await UpdateParentAsync(dto.SecondaryParent, school, student);

            //    if (sendLoginCredentials && (result.UpdatedParent.isParentLoginRequired ?? false) && result.ShouldSendEmail)
            //    {
            //        NotifyParent(result, student, school, notifyBy);
            //    }

            //    response.SecondaryParent = MapToParentDetails(result.UpdatedParent);
            //}

            //if (dto.SecondaryParent != null)
            //{
            //    var result = string.IsNullOrEmpty(dto.SecondaryParent.ParentId)
            //        ? await CreateParentAsync(dto.SecondaryParent, school, student)
            //        : await UpdateParentAsync(dto.SecondaryParent, school, student);

            //    if (sendLoginCredentials &&
            //        (result.UpdatedParent.isParentLoginRequired ?? false) &&
            //        (result.ShouldSendEmail || result.LoginRequiredChanged))
            //    {
            //        NotifyParent(result, student, school, notifyBy);
            //    }

            //    response.SecondaryParent = MapToParentDetails(result.UpdatedParent);
            //}
            if (dto.SecondaryParent != null)
            {
                var result = string.IsNullOrEmpty(dto.SecondaryParent.ParentId)
                    ? await CreateParentAsync(dto.SecondaryParent, school, student)
                    : await UpdateParentAsync(dto.SecondaryParent, school, student);

                if (sendLoginCredentials &&
                    (result.UpdatedParent.isParentLoginRequired ?? false) &&
                    (result.ShouldSendEmail || result.LoginRequiredChanged))
                {
                    NotifyParent(result, student, school, notifyBy);
                }

                response.SecondaryParent = MapToParentDetails(result.UpdatedParent);
            }


            // ---------- Guardian Parent Update ----------
            //            if (dto.Guardian != null)
            //            {
            //                var result = string.IsNullOrEmpty(dto.Guardian.ParentId)
            //                    ? await CreateParentAsync(dto.Guardian, school, student)
            //                    : await UpdateParentAsync(dto.Guardian, school, student);

            //                // set guardian-specific fields
            //                result.UpdatedParent.GuardianType = dto.Guardian.GuardianType;
            //                result.UpdatedParent.relation = dto.Guardian.Relation;

            //               if (sendLoginCredentials && (result.UpdatedParent.isParentLoginRequired ?? false) && result.ShouldSendEmail)
            //{
            //    NotifyParent(result, student, school, notifyBy);
            //}

            //                response.Guardian = MapToParentDetails(result.UpdatedParent, true);
            //            }
            //if (dto.Guardian != null)
            //{
            //    var result = string.IsNullOrEmpty(dto.Guardian.ParentId)
            //        ? await CreateParentAsync(dto.Guardian, school, student)
            //        : await UpdateParentAsync(dto.Guardian, school, student);

            //    // set guardian-specific fields
            //    result.UpdatedParent.GuardianType = dto.Guardian.GuardianType;
            //    result.UpdatedParent.relation = dto.Guardian.Relation;

            //    if (sendLoginCredentials &&
            //        (result.UpdatedParent.isParentLoginRequired ?? false) &&
            //        (result.ShouldSendEmail || result.LoginRequiredChanged))
            //    {
            //        NotifyParent(result, student, school, notifyBy);
            //    }

            //    response.Guardian = MapToParentDetails(result.UpdatedParent, true);
            //}
            // ---------- Guardian Update ----------
            // ---------- Guardian Update ----------
            if (dto.Guardian != null)
            {
                bool skipEmailCheck = false;
                Parent guardianParent = null;

                // CASE 1️⃣ : Guardian is FATHER — reuse existing father record
                if (dto.Guardian.GuardianType == GuardianType.Father && dto.PrimaryParent != null)
                {
                    guardianParent = await _context.Parents
                        .FirstOrDefaultAsync(p => p.Id == dto.PrimaryParent.ParentId && !p.IsDeleted);

                    if (guardianParent != null)
                    {
                        guardianParent.GuardianType = GuardianType.Father;
                        _context.Entry(guardianParent).Property(x => x.GuardianType).IsModified = true;
                    }
                }
                // CASE 2️⃣ : Guardian is MOTHER — reuse existing mother record
                else if (dto.Guardian.GuardianType == GuardianType.Mother && dto.SecondaryParent != null)
                {
                    guardianParent = await _context.Parents
                        .FirstOrDefaultAsync(p => p.Id == dto.SecondaryParent.ParentId && !p.IsDeleted);

                    if (guardianParent != null)
                    {
                        guardianParent.GuardianType = GuardianType.Mother;
                        _context.Entry(guardianParent).Property(x => x.GuardianType).IsModified = true;
                    }
                }
                // CASE 3️⃣ : Guardian is OTHER — create new parent record
                else if (dto.Guardian.GuardianType == GuardianType.Other)
                {
                    var result = string.IsNullOrEmpty(dto.Guardian.ParentId)
                        ? await CreateParentAsync(dto.Guardian, school, student, skipEmailCheck)
                        : await UpdateParentAsync(dto.Guardian, school, student, skipEmailCheck);

                    guardianParent = result.UpdatedParent;

                    if (result.UpdatedParent.GuardianType != dto.Guardian.GuardianType)
                    {
                        result.UpdatedParent.GuardianType = dto.Guardian.GuardianType;
                        _context.Entry(result.UpdatedParent).Property(x => x.GuardianType).IsModified = true;
                    }

                    if (!(result.UpdatedParent.isParentLoginRequired ?? false) && dto.Guardian.isParentLoginRequired)
                    {
                        result.UpdatedParent.isParentLoginRequired = true;
                    }

                    _context.Parents.Update(result.UpdatedParent);

                    if (sendLoginCredentials &&
                        (result.UpdatedParent.isParentLoginRequired ?? false) &&
                        (result.ShouldSendEmail || result.LoginRequiredChanged))
                    {
                        NotifyParent(result, student, school, notifyBy);
                    }
                }

                // ✅ Save updates to the reused or new parent
                if (guardianParent != null)
                {
                    _context.Parents.Update(guardianParent);
                    await _context.SaveChangesAsync();

                    response.Guardian = MapToParentDetails(guardianParent, true);
                }
            }



            await _context.SaveChangesAsync();
            return response;
        }

        private async Task<UpdateResult> UpdateParentAsync(UpdateParentstudentDTO dto, School school, Student student, bool skipEmailCheck = false)
        {
            var parent = await _context.Parents.FindAsync(dto.ParentId);
            if (parent == null)
                throw new Exception("Parent not found");

            bool emailChanged = parent.Email.Trim().ToLower() != dto.Email.Trim().ToLower();
            bool loginRequiredChanged = parent.isParentLoginRequired == false && dto.isParentLoginRequired == true;

            string generatedPassword = null;

            if (!skipEmailCheck && !string.Equals(parent.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingEmailParent = await _context.Parents
                    .FirstOrDefaultAsync(p => p.Email.ToLower() == dto.Email.ToLower() && p.Id != dto.ParentId);

                if (existingEmailParent != null)
                    throw new Exception("Email already exists with another parent.");

                parent.Email = dto.Email.Trim();
                parent.UserName = $"{dto.Email.Split('@')[0]}_{Guid.NewGuid()}";
                parent.NormalizedEmail = dto.Email.Trim().ToUpper();
                parent.NormalizedUserName = parent.UserName.ToUpper();
            }

            // Update other details
            parent.FirstName = dto.FirstName?.Trim();
            parent.LastName = dto.LastName?.Trim();
            parent.PhoneNumber = dto.PhoneNumber;
            parent.Qualification = dto.Qualification;
            parent.Profession = dto.Profession;
            parent.Relationship = dto.Relationship;
            //parent.isParentLoginRequired = dto.isParentLoginRequired;
            // Only set true if currently false; never overwrite true with false
            if (parent.isParentLoginRequired != dto.isParentLoginRequired)
            {
                parent.isParentLoginRequired = dto.isParentLoginRequired;
                _context.Entry(parent).Property(x => x.isParentLoginRequired).IsModified = true;
            }
            parent.AadhaarCard = dto.adharcard;
            parent.AnnualIncome = dto.annualincome;
            // Relationship update rules


            parent.SchoolId = school.Id;

            bool shouldSendEmail = false;

            // Send email when email changed or login toggled from false → true
            if (emailChanged || loginRequiredChanged)
            {
                generatedPassword = PasswordGenerator.GeneratePassword();
                shouldSendEmail = true;

                parent.PasswordHash = _userManager.PasswordHasher.HashPassword(parent, generatedPassword);
            }

            return new UpdateResult
            {
                UpdatedParent = parent,
                EmailChanged = emailChanged,
                GeneratedPassword = generatedPassword,
                ShouldSendEmail = shouldSendEmail,
                LoginRequiredChanged = loginRequiredChanged
            };
        }

        private class UpdateResult
        {
            public Parent UpdatedParent { get; set; }
            public bool EmailChanged { get; set; }
            public string GeneratedPassword { get; set; }
            public bool ShouldSendEmail { get; set; }
            public bool LoginRequiredChanged { get; set; }
        }

        private async Task<UpdateResult> CreateParentAsync(UpdateParentstudentDTO dto, School school, Student student, bool skipEmailCheck = false)
        {
            Parent parent;

            if (!skipEmailCheck)
            {
                parent = await _context.Parents
                    .FirstOrDefaultAsync(p => p.Email.ToLower() == dto.Email.ToLower() && p.SchoolId == school.Id && !p.IsDeleted);

                if (parent != null)
                {
                    // ✅ Reuse existing parent
                    var existingLink = await _context.ParentStudents
                        .FirstOrDefaultAsync(ps => ps.ParentId == parent.Id && ps.StudentId == student.StudentId);

                    if (existingLink == null)
                    {
                        _context.ParentStudents.Add(new ParentStudent
                        {
                            ParentId = parent.Id,
                            StudentId = student.StudentId
                        });
                        await _context.SaveChangesAsync();
                    }

                    // Return existing parent without error
                    return new UpdateResult
                    {
                        UpdatedParent = parent,
                        EmailChanged = false,
                        GeneratedPassword = null,
                        ShouldSendEmail = false,
                        LoginRequiredChanged = false
                    };
                }
            }

            // ✅ Create a new parent record if not found
            var generatedPassword = PasswordGenerator.GeneratePassword();
            var username = $"{dto.Email.Split('@')[0]}_{Guid.NewGuid()}";

            parent = new Parent
            {
                Id = Guid.NewGuid().ToString(),
                FirstName = dto.FirstName?.Trim(),
                LastName = dto.LastName?.Trim(),
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email.Trim(),
                UserName = username,
                NormalizedEmail = dto.Email.Trim().ToUpper(),
                NormalizedUserName = username.ToUpper(),
                Qualification = dto.Qualification,
                Profession = dto.Profession,
                Relationship = dto.Relationship,
                isParentLoginRequired = dto.isParentLoginRequired,
                SchoolId = school.Id,
                AadhaarCard = dto.adharcard,
                AnnualIncome = dto.annualincome,
            };

            var result = await _userManager.CreateAsync(parent, generatedPassword);
            if (!result.Succeeded)
                throw new Exception("Failed to create parent user");

            await _userManager.AddToRoleAsync(parent, "Parent");

            _context.ParentStudents.Add(new ParentStudent
            {
                ParentId = parent.Id,
                StudentId = student.StudentId
            });

            await _context.SaveChangesAsync();

            return new UpdateResult
            {
                UpdatedParent = parent,
                EmailChanged = true,
                GeneratedPassword = generatedPassword,
                ShouldSendEmail = true,
                LoginRequiredChanged = dto.isParentLoginRequired
            };
        }

        private void NotifyParent(UpdateResult result, Student student, School school, NotificationOption notifyBy)
        {
            if (notifyBy == NotificationOption.Email)
            {
                SendEmailToParentAsync(result.EmailChanged || result.GeneratedPassword != null,
                    result.UpdatedParent, student, school, result.GeneratedPassword);
            }
            else if (notifyBy == NotificationOption.Sms)
            {
                // SendSmsToParent(result.UpdatedParent, result.GeneratedPassword);
            }
        }

        private ParentDetails MapToParentDetails(Parent parent, bool isGuardian = false)
        {
            var details = new ParentDetails
            {
                ParentId = parent.Id,
                FirstName = parent.FirstName,
                LastName = parent.LastName,
                PhoneNumber = parent.PhoneNumber,
                Email = parent.Email,
                Qualification = parent.Qualification,
                Profession = parent.Profession,
                Relationship = parent.Relationship,
                ParentLoginAccept = parent.isParentLoginRequired,
                adharcard = parent.AadhaarCard,
                annualincome = parent.AnnualIncome,
            };

            if (isGuardian)
            {
                details.GuardianType = parent.GuardianType;
                details.Relation = parent.relation; // only when GuardianType == Other
            }

            return details;
        }




        //        public async Task<byte[]> GenerateStudentParentExcelTemplateAsync(int schoolId)
        //        {
        //            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //            using var package = new ExcelPackage();
        //            var worksheet = package.Workbook.Worksheets.Add("Student_Parent_Template");


        //            // Fetch classes and divisions
        //            var rawClasses = await _context.Classes.Where(c => c.SchoolId == schoolId).ToListAsync();
        //            // 🔍 Debug log: show all classes fetched from DB
        //            Console.WriteLine("=== RAW CLASSES FROM DB ===");
        //            foreach (var c in rawClasses)
        //            {
        //                Console.WriteLine($"ClassId={c.ClassId}, Name='{c.Name}', SchoolId={c.SchoolId}");
        //            }
        //            var classOrder = new List<string> { "PREKG", "LKG", "UKG", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
        //            string Normalize(string name) => (name ?? "").Trim().Replace(" ", "").Replace("-", "").Replace(".", "").ToUpper();
        //            var classes = rawClasses
        //                .OrderBy(c => { var idx = classOrder.IndexOf(Normalize(c.Name)); return idx == -1 ? int.MaxValue : idx; })
        //                .ThenBy(c => c.Name).ToList();
        //            // ✅ Debug output
        //            Console.WriteLine("=== RAW CLASSES FROM DB ===");
        //            foreach (var c in rawClasses)
        //            {
        //                Console.WriteLine($"ClassId={c.ClassId}, Name='{c.Name}'");
        //            }

        //            Console.WriteLine("=== SORTED + NORMALIZED CLASSES ===");
        //            foreach (var c in classes)
        //            {
        //                Console.WriteLine($"ClassId={c.ClassId}, Name='{c.Name}', Normalized='{Normalize(c.Name)}'");
        //            }
        //            var divisions = await _context.Divisions.Where(d => classes.Select(c => c.ClassId).Contains(d.ClassId)).ToListAsync();
        //            var nationalities = await _context.Nationalities.Where(n => n.Name != "N/A").ToListAsync();
        //            var residentstatus = await _context.Residentstatuses.Where(r => r.Name != "N/A").ToListAsync();
        //            var religion = await _context.Religions.Where(r => r.Name != "N/A").ToListAsync();
        //            var caste = await _context.Castes.Where(c => religion.Select(r => r.Id).Contains(c.ReligionId)).ToListAsync();
        //            var mothertongue = await _context.MotherTongues.Where(m => m.Name != "N/A").ToListAsync();
        //            var state = await _context.nameofstates.Where(n => n.Name != "N/A").ToListAsync();
        //            var districts = await _context.Districts.Where(d => state.Select(s => s.Id).Contains(d.StateId)).ToListAsync();

        //            // Required fields
        //            var requiredFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        //    {
        //        "StudentFirstName","StudentLastName","StudentDOB","StudentGender",
        //        "Nationality","AdmissionDate","StudentAddress",
        //        "EmergencyContactName","EmergencyContactRelationship","EmergencyContactAddress",
        //        "EmergencyContactMobile","Class"
        //    };

        //            // Headers
        //            var headers = new[]
        //            {
        //        "StudentFirstName","StudentMiddleName","StudentLastName","StudentDOB","StudentGender",
        //        "Admission No","AdmissionDate","AadhaarCardNumber","Nationality","Residentstatus","StudentAddress",
        //        "StudentState","StudentDistrict","StudentCity","Religion","Caste","Category","MotherTongue",
        //        "StudentPincode","Landmark","BloodType","Class","Division","ProfileImageName","OCI Card","PassportCopy",
        //        "BirthCertificate","PreviousSchoolName","LastclassAttende","ClassTo","Year From","Year To","Syllabus",
        //        "Specify Syllabus","PreviousAdmissionNo.","Reason For leaving PreviousSchool","First Language","Language Known",
        //        "TC No.","Transfer Certificate",
        //        "Transpotation Mode","IsBusFacilityRequired","RequestedPickupPoint","Isparent Employed in School","Login Required","Communication Mode",
        //        "FatherFirstName","FatherLastName","FatherEmail","FatherPhoneNumber","FatherProfession",
        //        "FatherQualification","FatherEmailforCommunication","Father AadharCard","Father AnnualIncome","MotherFirstName","MotherLastName",
        //        "MotherEmail","MotherPhoneNumber","MotherProfession","MotherQualification","MotherEmailforCommunication","Mother AadharCard","Mother AnnualIncome","Guardian Type",
        //        "GuardianFirstName","GuardianLastName","GuardianEmail","GuardianPhoneNumber",
        //        "GuardianProfession","GuardianQualification","GuardianEmailforCommunication","Guardian AadharCard","Guardian Relation","EmergencyContactName",
        //        "EmergencyContactRelationship","EmergencyContactAddress","EmergencyContactMobile",
        //        "EmergencyContactEmail","Co-Curricular Activities", "LongTermMedicalCondition" ,"Allergies","SpecialNeeds","Sibling1Name","Sibling1Class","Sibling1Division",
        //    "Sibling2Name","Sibling2Class","Sibling2Division",
        //    "Sibling3Name","Sibling3Class","Sibling3Division",
        //    };

        //            // Write headers
        //            // Write headers correctly
        //            // Write headers safely
        //            for (int i = 0; i < headers.Length; i++)
        //            {
        //                var cell = worksheet.Cells[1, i + 1];
        //                cell.Style.Font.Bold = true;
        //                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        //                // Always set the main header text
        //                if (headers[i].Equals("Guardian Type", StringComparison.OrdinalIgnoreCase))
        //                {
        //                    // Add instruction in brackets
        //                    cell.Value = "Guardian Type (Enter the Guardian details only if you choose guardian type Other.)";
        //                }
        //                else
        //                {
        //                    cell.Value = headers[i];
        //                }

        //                // Add red asterisk for required fields
        //                if (requiredFields.Contains(headers[i]))
        //                {
        //                    // Append RichText asterisk without clearing the header text
        //                    var rt = cell.RichText.Add(" *");
        //                    rt.Bold = true;
        //                    rt.Color = Color.Red;
        //                }
        //            }
        //            var yesNoColumns = new[]
        //{
        //    "AP", // IsBusFacilityRequired
        //    "AR", // isparentemployed
        //    "AS", //loginrequired
        //    "BA", // Father Email / YesNo
        //    "BJ", // Mother Email / YesNo
        //    "BT"  // Guardian Email / YesNo
        //};

        //            foreach (var col in yesNoColumns)
        //            {
        //                worksheet.DataValidations.AddListValidation($"{col}2:{col}1000").Formula.ExcelFormula = "YesNoList";
        //            }

        //            // Autofit columns after all headers
        //            worksheet.Cells[1, 1, 1, headers.Length].AutoFitColumns();
        //            // --- Lookup sheet ---
        //            var lookupSheet = package.Workbook.Worksheets.Add("Lookups");
        //            lookupSheet.Hidden = eWorkSheetHidden.VeryHidden;

        //            // Gender5
        //            var genderOptions = new[] { "Male", "Female", "Others" };
        //            for (int i = 0; i < genderOptions.Length; i++) lookupSheet.Cells[i + 1, 1].Value = genderOptions[i];
        //            package.Workbook.Names.Add("GenderList", lookupSheet.Cells[1, 1, genderOptions.Length, 1]);

        //            // Blood types
        //            var bloodOptions = new[] { "A+ve", "A-ve", "B+ve", "B-ve", "AB+ve", "AB-ve", "O+ve", "O-ve" };
        //            for (int i = 0; i < bloodOptions.Length; i++) lookupSheet.Cells[i + 1, 2].Value = bloodOptions[i];
        //            package.Workbook.Names.Add("BloodList", lookupSheet.Cells[1, 2, bloodOptions.Length, 2]);

        //            // Yes/No
        //            var yesNoOptions = new[] { "Yes", "No" };
        //            for (int i = 0; i < yesNoOptions.Length; i++) lookupSheet.Cells[i + 1, 3].Value = yesNoOptions[i];
        //            package.Workbook.Names.Add("YesNoList", lookupSheet.Cells[1, 3, yesNoOptions.Length, 3]);

        //            // Nationalities
        //            for (int i = 0; i < nationalities.Count; i++) lookupSheet.Cells[i + 1, 4].Value = nationalities[i].Name;
        //            package.Workbook.Names.Add("NationalityList", lookupSheet.Cells[1, 4, nationalities.Count, 4]);

        //            // Resident status
        //            for (int i = 0; i < residentstatus.Count; i++) lookupSheet.Cells[i + 1, 5].Value = residentstatus[i].Name;
        //            package.Workbook.Names.Add("ResidentstatusList", lookupSheet.Cells[1, 5, residentstatus.Count, 5]);

        //            // Class
        //            for (int i = 0; i < classes.Count; i++) lookupSheet.Cells[i + 1, 6].Value = classes[i].Name;
        //            package.Workbook.Names.Add("ClassList", lookupSheet.Cells[1, 6, classes.Count, 6]);

        //            // --- DIVISIONS PER CLASS ---
        //            int divCol = 7; // starting column for divisions
        //            foreach (var classEntity in classes)
        //            {
        //                var classDivisions = divisions.Where(d => d.ClassId == classEntity.ClassId).ToList();
        //                var validName = $"Divisions__{MakeValidExcelName(classEntity.Name)}";

        //                int row = 1;

        //                if (classDivisions.Any())
        //                {
        //                    foreach (var div in classDivisions)
        //                        lookupSheet.Cells[row++, divCol].Value = div.Name;
        //                }
        //                else
        //                {
        //                    lookupSheet.Cells[row++, divCol].Value = ""; // at least one blank cell
        //                }

        //                // Add named range exactly for used rows
        //                package.Workbook.Names.Add(validName, lookupSheet.Cells[1, divCol, row - 1, divCol]);

        //                divCol++; // move to next column
        //            }
        //            // States
        //            for (int i = 0; i < state.Count; i++) lookupSheet.Cells[i + 1, 12].Value = state[i].Name;
        //            package.Workbook.Names.Add("StateList", lookupSheet.Cells[1, 12, state.Count, 12]);

        //            // District per State
        //            int districtCol = divCol + 5; // ensure no overlap with divisions
        //            foreach (var group in districts.GroupBy(d => d.StateId))
        //            {
        //                var stateEntity = state.FirstOrDefault(s => s.Id == group.Key);
        //                if (stateEntity == null) continue;

        //                var validName = $"Districts_{MakeValidExcelName(stateEntity.Name)}";
        //                int row = 1;

        //                foreach (var dist in group)
        //                    lookupSheet.Cells[row++, districtCol].Value = dist.Name;

        //                package.Workbook.Names.Add(validName,
        //                    lookupSheet.Cells[1, districtCol, Math.Max(row - 1, 1), districtCol]);

        //                districtCol++;
        //            }


        //            // Religion
        //            for (int i = 0; i < religion.Count; i++) lookupSheet.Cells[i + 1, 15].Value = religion[i].Name;
        //            package.Workbook.Names.Add("ReligionList", lookupSheet.Cells[1, 15, religion.Count, 15]);

        //            int casteCol = 50; // use a free column far away from other data
        //            foreach (var group in caste.GroupBy(c => c.ReligionId))
        //            {
        //                var religionEntity = religion.FirstOrDefault(r => r.Id == group.Key);
        //                if (religionEntity == null) continue;

        //                var validName = $"Caste__{MakeValidExcelName(religionEntity.Name)}";
        //                int row = 1;

        //                foreach (var c in group)
        //                    lookupSheet.Cells[row++, casteCol].Value = c.Name;

        //                package.Workbook.Names.Add(validName, lookupSheet.Cells[1, casteCol, row - 1, casteCol]);
        //                casteCol++;
        //            }


        //            // MotherTongue
        //            for (int i = 0; i < mothertongue.Count; i++) lookupSheet.Cells[i + 1, 18].Value = mothertongue[i].Name;
        //            package.Workbook.Names.Add("MothertongueList", lookupSheet.Cells[1, 18, mothertongue.Count, 18]);

        //            //First language
        //            var languageoptions = new[] { "Hindi","English","Bengali","Telugu","Marathi","Tamil","Urdu","Gujarati",
        //                                          "Kannada","Odia","Malayalam","Punjabi","Assamese","Sanskrit" };
        //            for (int i = 0; i < languageoptions.Length; i++) lookupSheet.Cells[i + 1, 37].Value = languageoptions[i];
        //            package.Workbook.Names.Add("languageList", lookupSheet.Cells[1, 37, languageoptions.Length, 37]);

        //            //Syllabus

        //            var syllabusoptions = new[] { "CBSE","ICSE"," STATEBOARD"," NIOS","InternationalCurriculum","InternationalBaccalaureate",
        //                                          " Montessori","Waldorf"," ReligiousCurriculum"," SpecializedCurriculum"," MixedorBlendedCurriculum"," Other" };
        //            for (int i = 0; i < syllabusoptions.Length; i++) lookupSheet.Cells[i + 1, 33].Value = syllabusoptions[i];
        //            package.Workbook.Names.Add("syllabusList", lookupSheet.Cells[1, 33, syllabusoptions.Length, 33]);

        //            //Communication mode
        //            var communicationoptions = new[] {  "Email"," Sms"
        //        };
        //            for (int i = 0; i < communicationoptions.Length; i++) lookupSheet.Cells[i + 1, 46].Value = communicationoptions[i];
        //            package.Workbook.Names.Add("communicationList", lookupSheet.Cells[1, 46, communicationoptions.Length, 46]);


        //            //Guardian type
        //            var guardiantype = new[] {  "Father"," Mother","Other"
        //        };
        //            for (int i = 0; i < guardiantype.Length; i++) lookupSheet.Cells[i + 1, 65].Value = guardiantype[i];
        //            package.Workbook.Names.Add("guardianList", lookupSheet.Cells[1, 65, guardiantype.Length, 65]);



        //            // --- Apply dropdowns in main sheet ---
        //            worksheet.DataValidations.AddListValidation("E2:E1000").Formula.ExcelFormula = "GenderList";
        //            worksheet.DataValidations.AddListValidation("U2:U1000").Formula.ExcelFormula = "BloodList";
        //            worksheet.DataValidations.AddListValidation("V2:V1000").Formula.ExcelFormula = "ClassList";
        //            worksheet.DataValidations.AddListValidation("AK2:AK1000").Formula.ExcelFormula = "languageList";
        //            worksheet.DataValidations.AddListValidation("AG2:AG1000").Formula.ExcelFormula = "syllabusList";
        //            worksheet.DataValidations.AddListValidation("AT2:AT1000").Formula.ExcelFormula = "communicationList";
        //            worksheet.DataValidations.AddListValidation("BM2:BM1000").Formula.ExcelFormula = "guardianList";



        //            // Class → Division
        //            for (int row = 2; row <= 1000; row++)
        //            {
        //                var divValidation = worksheet.DataValidations.AddListValidation($"W{row}");
        //                divValidation.Formula.ExcelFormula =
        //                    $"=IF(TRIM(V{row})=\"\", \"\", INDIRECT(\"Divisions__\" & SUBSTITUTE(TRIM(V{row}),\" \",\"_\") & \"_\" & VLOOKUP(V{row},ClassIdRange,2,FALSE)))";





        //                worksheet.DataValidations.AddListValidation("I2:I1000").Formula.ExcelFormula = "NationalityList";
        //                worksheet.DataValidations.AddListValidation("J2:J1000").Formula.ExcelFormula = "ResidentstatusList";
        //                worksheet.DataValidations.AddListValidation("R2:R1000").Formula.ExcelFormula = "MothertongueList";
        //                worksheet.DataValidations.AddListValidation("O2:O1000").Formula.ExcelFormula = "ReligionList";
        //                // Dependent dropdown: Caste (O depends on Religion in N)
        //                for (int row = 2; row <= 1000; row++)
        //                {
        //                    var casteValidation = worksheet.DataValidations.AddListValidation($"P{row}");
        //                    casteValidation.Formula.ExcelFormula =
        //                        $"=INDIRECT(\"Caste__\" & SUBSTITUTE(O{row},\" \",\"_\"))";
        //                }



        //                worksheet.DataValidations.AddListValidation("L2:L1000").Formula.ExcelFormula = "StateList";

        //                for (int row = 2; row <= 1000; row++)
        //                {
        //                    var distValidation = worksheet.DataValidations.AddListValidation($"M{row}");
        //                    distValidation.Formula.ExcelFormula =
        //                        $"=INDIRECT(\"Districts_\" & SUBSTITUTE(SUBSTITUTE(L{row},\" \",\"_\"),\"-\",\"_\"))";
        //                }
        //                // Sibling1 (Class → BU, Division → BV)
        //                worksheet.DataValidations.AddListValidation("CJ2:CJ1000").Formula.ExcelFormula = "ClassList";
        //                for (int row = 2; row <= 1000; row++)
        //                {
        //                    var validation = worksheet.DataValidations.AddListValidation($"CK{row}");
        //                    validation.Formula.ExcelFormula = $"=INDIRECT(SUBSTITUTE(SUBSTITUTE(CJ{row},\" \",\"_\"),\"-\",\"_\"))";
        //                }

        //                // Sibling2 (Class → BX, Division → BY)
        //                worksheet.DataValidations.AddListValidation("CM2:CM1000").Formula.ExcelFormula = "ClassList";
        //                for (int row = 2; row <= 1000; row++)
        //                {
        //                    var validation = worksheet.DataValidations.AddListValidation($"CN{row}");
        //                    validation.Formula.ExcelFormula = $"=INDIRECT(SUBSTITUTE(SUBSTITUTE(CM{row},\" \",\"_\"),\"-\",\"_\"))";
        //                }

        //                // Sibling3 (Class → CA, Division → CB)
        //                worksheet.DataValidations.AddListValidation("CG2:CG1000").Formula.ExcelFormula = "ClassList";
        //                for (int row = 2; row <= 1000; row++)
        //                {
        //                    var validation = worksheet.DataValidations.AddListValidation($"CH{row}");
        //                    validation.Formula.ExcelFormula = $"=INDIRECT(SUBSTITUTE(SUBSTITUTE(CG{row},\" \",\"_\"),\"-\",\"_\"))";
        //                }
        //                foreach (var name in package.Workbook.Names)
        //                {
        //                    Console.WriteLine(name.Name);
        //                }
        //                Console.WriteLine("=== WORKBOOK NAMED RANGES ===");
        //                foreach (var name in package.Workbook.Names)
        //                {
        //                    Console.WriteLine($"{name.Name} -> {name.Address}");
        //                }


        //                return package.GetAsByteArray();
        //            }
        //        }


        //        private string MakeValidExcelName(string name)
        //        {
        //            if (string.IsNullOrWhiteSpace(name))
        //                return "NA";

        //            var sb = new StringBuilder();
        //            foreach (char c in name)
        //                sb.Append(char.IsLetterOrDigit(c) ? c : "_");

        //            return sb.ToString();
        //        }

        public async Task<byte[]> GenerateStudentParentExcelTemplateAsync(int schoolId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Student_Parent_Template");

            // Fetch data from DB
            var rawClasses = await _context.Classes.Where(c => c.SchoolId == schoolId).ToListAsync();
            var classOrder = new List<string> { "PREKG", "LKG", "UKG", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            string Normalize(string name) => (name ?? "").Trim().Replace(" ", "").Replace("-", "").Replace(".", "").ToUpper();

            var classes = rawClasses
                .OrderBy(c => { var idx = classOrder.IndexOf(Normalize(c.Name)); return idx == -1 ? int.MaxValue : idx; })
                .ThenBy(c => c.Name).ToList();

            var divisions = await _context.Divisions.Where(d => classes.Select(c => c.ClassId).Contains(d.ClassId)).ToListAsync();
            var nationalities = await _context.Nationalities.Where(n => n.Name != null &&
                !EF.Functions.Like(n.Name.Trim().ToUpper(), "A/N") &&
                !EF.Functions.Like(n.Name.Trim().ToUpper(), "AN")).ToListAsync();
            var residentstatus = await _context.Residentstatuses.Where(r => r.Name != "N/A").ToListAsync();
            var religion = await _context.Religions.Where(r => r.Name != "N/A").ToListAsync();
            // var caste = await _context.Castes.Where(c => religion.Select(r => r.Id).Contains(c.ReligionId)).ToListAsync();
            var mothertongue = await _context.MotherTongues.Where(m => m.Name != "N/A").ToListAsync();
            var state = await _context.nameofstates.Where(n => n.Name != "N/A").ToListAsync();
            var districts = await _context.Districts.Where(d => state.Select(s => s.Id).Contains(d.StateId)).ToListAsync();
            // Academic Years
            var academicYears = await _context.AcademicYear
                .Where(a => a.SchoolId == schoolId)
                .ToListAsync();


            //        // Required fields
            //        var requiredFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            //{
            //    "StudentFirstName","StudentLastName","StudentDOB","StudentGender",
            //    "Nationality","AdmissionDate","StudentAddress",
            //    "EmergencyContactName","EmergencyContactRelationship","EmergencyContactAddress",
            //    "EmergencyContactMobile","Class","Religion","Caste","Category","MotherTongue","Academic Year Admission Sought for"
            //};
            var requiredFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "StudentFirstName",
    "Class",
    "Academic Year Admission Sought for"
};

            // Headers
            var headers = new[]
            {
        "StudentFirstName","StudentMiddleName","StudentLastName","StudentDOB","StudentGender",
        "Admission No","AdmissionDate","AadhaarCardNumber","Nationality","Residentstatus","StudentAddress",
        "StudentState","StudentDistrict","StudentCity","Religion","Caste","Category","MotherTongue",
        "StudentPincode","Landmark","BloodType","Class","Division","ProfileImageName","OCI Card","PassportCopy",
        "BirthCertificate","Academic Year Admission Sought for","PreviousSchoolName","LastclassAttende","ClassTo","Year From","Year To","Syllabus",
        "Specify Syllabus","Reason For leaving PreviousSchool",
        "TC No.","Transfer Certificate",
        "Transpotation Mode","IsBusFacilityRequired","RequestedPickupPoint","Isparent Employed in School","Communication Mode",
        "FatherFirstName","FatherLastName","FatherEmail","FatherPhoneNumber","FatherProfession",
        "FatherQualification","FatherEmailforCommunication","Father AadharCard","Father AnnualIncome","MotherFirstName","MotherLastName",
        "MotherEmail","MotherPhoneNumber","MotherProfession","MotherQualification","MotherEmailforCommunication","Mother AadharCard","Mother AnnualIncome","Guardian Type",
        "GuardianFirstName","GuardianLastName","GuardianEmail","GuardianPhoneNumber",
        "GuardianProfession","GuardianQualification","GuardianEmailforCommunication","Guardian AadharCard","Guardian Relation","EmergencyContactName",
        "EmergencyContactRelationship","EmergencyContactAddress","EmergencyContactMobile",
        "EmergencyContactEmail","Co-Curricular Activities", "LongTermMedicalCondition" ,"Allergies","SpecialNeeds","Sibling1Name","Sibling1Class","Sibling1Division",
        "Sibling2Name","Sibling2Class","Sibling2Division",
        "Sibling3Name","Sibling3Class","Sibling3Division","RollNO"
    };

            // Write headers
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Style.Font.Bold = true;
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                string headerText = headers[i];
                // Add special instructions for certain fields
                if (headers[i].Equals("Guardian Type", StringComparison.OrdinalIgnoreCase))
                {
                    headerText = "Guardian Type (Enter Guardian details only if you choose guardian type Other.)";
                }
                else if (headers[i].Equals("Residentstatus", StringComparison.OrdinalIgnoreCase))
                {
                    headerText = "Resident Status (If not Indian, provide Resident Status, Passport, and OCI Card.)";
                }
                // Assign the formatted header text
                cell.Value = headerText;

                if (requiredFields.Contains(headers[i]))
                {
                    var rt = cell.RichText.Add(" *");
                    rt.Bold = true;
                    rt.Color = System.Drawing.Color.Red;

                }
            }

            // Yes/No columns
            var yesNoColumns = new[] { "AN", "AP", "AX", "BG", "BQ" };
            foreach (var col in yesNoColumns)
                worksheet.DataValidations.AddListValidation($"{col}2:{col}1000").Formula.ExcelFormula = "YesNoList";

            worksheet.Cells[1, 1, 1, headers.Length].AutoFitColumns();

            // --- Lookup sheet ---
            var lookupSheet = package.Workbook.Worksheets.Add("Lookups");
            lookupSheet.Hidden = eWorkSheetHidden.VeryHidden;

            int colIndex = 1;

            // Gender
            var genderOptions = new[] { "Male", "Female", "Others" };
            for (int r = 0; r < genderOptions.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = genderOptions[r];
            package.Workbook.Names.Add("GenderList", lookupSheet.Cells[1, colIndex, genderOptions.Length, colIndex]);
            colIndex++;
            // //  First language
            //var languageoptions = new[] { "Hindi","English","Bengali","Telugu","Marathi","Tamil","Urdu","Gujarati",
            //                                          "Kannada","Odia","Malayalam","Punjabi","Assamese","Sanskrit" };
            //for (int r = 0; r < languageoptions.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = languageoptions[r];
            //package.Workbook.Names.Add("languageList", lookupSheet.Cells[1, colIndex, languageoptions.Length, colIndex]);
            //colIndex++;

            //Syllabus

            var syllabusoptions = new[] { "CBSE","ICSE"," STATEBOARD"," NIOS","InternationalCurriculum","InternationalBaccalaureate",
                                                      " Montessori","Waldorf"," ReligiousCurriculum"," SpecializedCurriculum"," MixedorBlendedCurriculum"," Other" };
            for (int r = 0; r < syllabusoptions.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = syllabusoptions[r];
            package.Workbook.Names.Add("syllabusList", lookupSheet.Cells[1, colIndex, syllabusoptions.Length, colIndex]);
            colIndex++;
            //Communication mode
            var communicationoptions = new[] {  "Email"," Sms"
                    };
            for (int r = 0; r < communicationoptions.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = communicationoptions[r];
            package.Workbook.Names.Add("communicationList", lookupSheet.Cells[1, colIndex, communicationoptions.Length, colIndex]);
            colIndex++;


            //Guardian type
            var guardiantype = new[] {  "Father"," Mother","Other"
                    };
            for (int r = 0; r < guardiantype.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = guardiantype[r];
            package.Workbook.Names.Add("guardianList", lookupSheet.Cells[1, colIndex, guardiantype.Length, colIndex]);
            colIndex++;



            // Blood
            var bloodOptions = new[] { "A+ve", "A-ve", "B+ve", "B-ve", "AB+ve", "AB-ve", "O+ve", "O-ve" };
            for (int r = 0; r < bloodOptions.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = bloodOptions[r];
            package.Workbook.Names.Add("BloodList", lookupSheet.Cells[1, colIndex, bloodOptions.Length, colIndex]);
            colIndex++;

            // Yes/No
            var yesNoOptions = new[] { "Yes", "No" };
            for (int r = 0; r < yesNoOptions.Length; r++) lookupSheet.Cells[r + 1, colIndex].Value = yesNoOptions[r];
            package.Workbook.Names.Add("YesNoList", lookupSheet.Cells[1, colIndex, yesNoOptions.Length, colIndex]);
            colIndex++;

            // Nationalities
            for (int r = 0; r < nationalities.Count; r++) lookupSheet.Cells[r + 1, colIndex].Value = nationalities[r].Name;
            package.Workbook.Names.Add("NationalityList", lookupSheet.Cells[1, colIndex, nationalities.Count, colIndex]);
            colIndex++;

            // Residentstatus
            for (int r = 0; r < residentstatus.Count; r++) lookupSheet.Cells[r + 1, colIndex].Value = residentstatus[r].Name;
            package.Workbook.Names.Add("ResidentstatusList", lookupSheet.Cells[1, colIndex, residentstatus.Count, colIndex]);
            colIndex++;

            // Classes
            for (int r = 0; r < classes.Count; r++) lookupSheet.Cells[r + 1, colIndex].Value = classes[r].Name;
            package.Workbook.Names.Add("ClassList", lookupSheet.Cells[1, colIndex, classes.Count, colIndex]);
            int classCol = colIndex;
            colIndex++;

            // Divisions per class
            foreach (var classEntity in classes)
            {
                var classDivisions = divisions.Where(d => d.ClassId == classEntity.ClassId).ToList();
                var validName = $"Divisions__{MakeValidExcelName(classEntity.Name)}";
                int r = 1;
                foreach (var div in classDivisions.Any() ? classDivisions : new List<Division> { null })
                    lookupSheet.Cells[r++, colIndex].Value = div?.Name ?? "";
                package.Workbook.Names.Add(validName, lookupSheet.Cells[1, colIndex, r - 1, colIndex]);
                colIndex++;
            }

            // States
            for (int r = 0; r < state.Count; r++) lookupSheet.Cells[r + 1, colIndex].Value = state[r].Name;
            package.Workbook.Names.Add("StateList", lookupSheet.Cells[1, colIndex, state.Count, colIndex]);
            int stateCol = colIndex;
            colIndex++;

            // Districts per state
            foreach (var group in districts.GroupBy(d => d.StateId))
            {
                var stateEntity = state.FirstOrDefault(s => s.Id == group.Key);
                if (stateEntity == null) continue;

                var validName = $"Districts_{MakeValidExcelName(stateEntity.Name)}";
                int r = 1;
                foreach (var dist in group)
                    lookupSheet.Cells[r++, colIndex].Value = dist.Name;
                package.Workbook.Names.Add(validName, lookupSheet.Cells[1, colIndex, r - 1, colIndex]);
                colIndex++;
            }

            // Religion
            for (int r = 0; r < religion.Count; r++) lookupSheet.Cells[r + 1, colIndex].Value = religion[r].Name;
            package.Workbook.Names.Add("ReligionList", lookupSheet.Cells[1, colIndex, religion.Count, colIndex]);
            int religionCol = colIndex;
            colIndex++;

            //// Caste per religion
            //foreach (var group in caste.GroupBy(c => c.ReligionId))
            //{
            //    var religionEntity = religion.FirstOrDefault(r => r.Id == group.Key);
            //    if (religionEntity == null) continue;

            //    var validName = $"Caste__{MakeValidExcelName(religionEntity.Name)}";
            //    int r = 1;
            //    foreach (var c in group)
            //        lookupSheet.Cells[r++, colIndex].Value = c.Name;
            //    package.Workbook.Names.Add(validName, lookupSheet.Cells[1, colIndex, r - 1, colIndex]);
            //    colIndex++;
            //}

            // MotherTongue
            for (int r = 0; r < mothertongue.Count; r++) lookupSheet.Cells[r + 1, colIndex].Value = mothertongue[r].Name;
            package.Workbook.Names.Add("MothertongueList", lookupSheet.Cells[1, colIndex, mothertongue.Count, colIndex]);
            colIndex++;
            // Academic Year (e.g., "01 June 2024 - 31 March 2025")
            for (int r = 0; r < academicYears.Count; r++)
            {
                var start = academicYears[r].StartDate.ToDateTime(TimeOnly.MinValue).ToString("dd-MM-yyyy");
                var end = academicYears[r].EndDate.ToDateTime(TimeOnly.MinValue).ToString("dd-MM-yyyy");
                lookupSheet.Cells[r + 1, colIndex].Value = $"{start} - {end}";
            }
            package.Workbook.Names.Add("AcademicYearList", lookupSheet.Cells[1, colIndex, academicYears.Count, colIndex]);
            colIndex++;



            // --- Apply dropdowns in main sheet ---
            worksheet.DataValidations.AddListValidation("E2:E1000").Formula.ExcelFormula = "GenderList";
            worksheet.DataValidations.AddListValidation("U2:U1000").Formula.ExcelFormula = "BloodList";
            worksheet.DataValidations.AddListValidation("V2:V1000").Formula.ExcelFormula = "ClassList";
            worksheet.DataValidations.AddListValidation("I2:I1000").Formula.ExcelFormula = "NationalityList";
            worksheet.DataValidations.AddListValidation("J2:J1000").Formula.ExcelFormula = "ResidentstatusList";
            worksheet.DataValidations.AddListValidation("R2:R1000").Formula.ExcelFormula = "MothertongueList";
            worksheet.DataValidations.AddListValidation("AB2:AB1000").Formula.ExcelFormula = "AcademicYearList";
            worksheet.DataValidations.AddListValidation("O2:O1000").Formula.ExcelFormula = "ReligionList";
            //worksheet.DataValidations.AddListValidation("AK2:AK1000").Formula.ExcelFormula = "languageList";
            worksheet.DataValidations.AddListValidation("AH2:AH1000").Formula.ExcelFormula = "syllabusList";
            worksheet.DataValidations.AddListValidation("AQ2:AQ1000").Formula.ExcelFormula = "communicationList";
            worksheet.DataValidations.AddListValidation("BJ2:BJ1000").Formula.ExcelFormula = "guardianList";

            // State → District
            worksheet.DataValidations.AddListValidation("L2:L1000").Formula.ExcelFormula = "StateList"; // <-- Assign StateList




            // Dependent dropdowns
            for (int r = 2; r <= 1000; r++)
            {
                // Class → Division
                var divValidation = worksheet.DataValidations.AddListValidation($"W{r}");
                divValidation.Formula.ExcelFormula = $"=IF(TRIM(V{r})=\"\", \"\", INDIRECT(\"Divisions__\" & SUBSTITUTE(SUBSTITUTE(SUBSTITUTE(TRIM(V{r}),\" \",\"_\"),\"+\",\"_\"),\"-\",\"_\")))";


                // State → District
                var distValidation = worksheet.DataValidations.AddListValidation($"M{r}");
                distValidation.Formula.ExcelFormula = $"=INDIRECT(\"Districts_\" & SUBSTITUTE(SUBSTITUTE(L{r},\" \",\"_\"),\"-\",\"_\"))";

                //// Religion → Caste
                //var casteValidation = worksheet.DataValidations.AddListValidation($"P{r}");
                //casteValidation.Formula.ExcelFormula = $"=INDIRECT(\"Caste__\" & SUBSTITUTE(O{r},\" \",\"_\"))";

                // Sibling 1 Class → Division
                worksheet.DataValidations.AddListValidation($"CD{r}").Formula.ExcelFormula = "ClassList";
                var sib1DivValidation = worksheet.DataValidations.AddListValidation($"CE{r}");
                sib1DivValidation.Formula.ExcelFormula =
                    $"=IF(TRIM(CD{r})=\"\", \"\", INDIRECT(\"Divisions__\" & SUBSTITUTE(SUBSTITUTE(SUBSTITUTE(TRIM(CD{r}),\" \",\"_\"),\"+\",\"_\"),\"-\",\"_\")))";

                // Sibling 2 Class → Division
                worksheet.DataValidations.AddListValidation($"CG{r}").Formula.ExcelFormula = "ClassList";
                var sib2DivValidation = worksheet.DataValidations.AddListValidation($"CH{r}");
                sib2DivValidation.Formula.ExcelFormula =
                    $"=IF(TRIM(CG{r})=\"\", \"\", INDIRECT(\"Divisions__\" & SUBSTITUTE(SUBSTITUTE(SUBSTITUTE(TRIM(CG{r}),\" \",\"_\"),\"+\",\"_\"),\"-\",\"_\")))";

                // Sibling 3 Class → Division
                worksheet.DataValidations.AddListValidation($"CJ{r}").Formula.ExcelFormula = "ClassList";
                var sib3DivValidation = worksheet.DataValidations.AddListValidation($"CK{r}");
                sib3DivValidation.Formula.ExcelFormula =
                    $"=IF(TRIM(CJ{r})=\"\", \"\", INDIRECT(\"Divisions__\" & SUBSTITUTE(SUBSTITUTE(SUBSTITUTE(TRIM(CJ{r}),\" \",\"_\"),\"+\",\"_\"),\"-\",\"_\")))";


            }

            // Done, return bytes
            return package.GetAsByteArray();
        }

        // Helper
        private string MakeValidExcelName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "NA";
            var sb = new StringBuilder();
            foreach (char c in name) sb.Append(char.IsLetterOrDigit(c) ? c : "_");
            return sb.ToString();
        }


        private string NormalizeForExcelFormula(string className)
        {
            if (string.IsNullOrWhiteSpace(className))
                return "NA";

            var sb = new StringBuilder();
            foreach (char c in className.Trim())
            {
                if (char.IsLetterOrDigit(c))
                    sb.Append(c);
                else
                    sb.Append("_");
            }
            return sb.ToString();
        }







        public async Task<(bool success, List<string> errors)> ImportStudentsFromExcelAsync(IFormFile file, int schoolId)
        {
            var correlationId = Guid.NewGuid().ToString("N")[..8];
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            _logger.LogInformation("[{CorrelationId}] ========== IMPORT STARTED ==========", correlationId);
            _logger.LogInformation("[{CorrelationId}] File: {FileName}, Size: {FileSize} bytes, SchoolId: {SchoolId}",
                correlationId, file.FileName, file.Length, schoolId);

            var errors = new List<string>();
            var validStudents = new List<(
          StudentImportDTO dto,
          Class selectedClass,
          Division? selectedDivision,
          Nationality nationality,
          ResidentStatuses? residentStatus,
          nameofstates state,
          District district,
          Religion religion,
          Caste caste,
          MotherTongue? mothertongue,
          AcademicYear academicYear
      )>();
            var excelAdmissionNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // Track Excel duplicates

            try
            {
                using var package = new ExcelPackage(file.OpenReadStream());

                var worksheet = package.Workbook.Worksheets[0];

                _logger.LogInformation("[{CorrelationId}] Excel loaded. Sheet: '{SheetName}', Rows: {RowCount}",
                    correlationId, worksheet.Name, worksheet.Dimension?.End.Row ?? 0);
                // Validate header row
                //            var expectedHeaders = new List<string>
                //{
                //    "StudentFirstName", "StudentMiddleName", "StudentLastName", "StudentDOB", "StudentGender",
                //    "AdmissionNumber", "AdmissionDate", "AadhaarCardNumber", "StudentNationality", "ResidentStatus",
                //    "StudentAddress", "StudentState", "StudentDistrict", "StudentCity", "Religion", "Caste",
                //    "category", "mothertongue", "StudentPincode", "Landmark", "BloodType",
                //    "classes", "Division", "previousschoolname", "lastclassattende", "classto", "yearfrom",
                //    "yearto", "syllabus", "specificsyllabus", "previousadmissionnumber", "reason", "firstlanguage",
                //    "languageknown", "TCno", "transfercertificate", "Transportmode", "IsBusFacilityRequired",
                //    "RequestedPickupPoint", "isparentemployed", "loginrequired", "communicationmode",

                //    // Father info
                //    "FatherFirstName", "FatherLastName", "FatherEmail", "FatherPhoneNumber", "FatherProfession",
                //    "FatherQualification", "FatherLoginRequired", "FatherAadharcard", "FatherAnnualincome",

                //    // Mother info
                //    "MotherFirstName", "MotherLastName", "MotherEmail", "MotherPhoneNumber", "MotherProfession",
                //    "MotherQualification", "MotherLoginRequired", "MotherAadharcard", "MotherAnnualincome",

                //    // Guardian info
                //    "guardiantype", "GuardianFirstName", "GuardianLastName", "GuardianEmail", "GuardianPhoneNumber",
                //    "GuardianProfession", "GuardianQualification", "GuardianLoginRequired", "GuardianAadharcard", "relation",

                //    // Emergency & Misc
                //    "EmergencyContactName", "EmergencyContactRelationship", "EmergencyContactAddress", "EmergencyContactMobile",
                //    "EmergencyContactEmail", "AreaOfInterest", "longtermmedicalcondtion", "Allergies", "specialneeds"
                //};

                //            // Get actual headers from Excel (first row)
                //            var actualHeaders = new List<string>();
                //            for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                //            {
                //                actualHeaders.Add(worksheet.Cells[1, col].Text.Trim());
                //            }

                //            // Compare headers
                //            if (expectedHeaders.Count != actualHeaders.Count)
                //            {
                //                errors.Add($"It looks like the Excel file format has been changed. The system expected {expectedHeaders.Count} columns, but found extra coloumns. " +
                //           "Please make sure you're using the latest student import template and haven't added, removed, or renamed any columns.");

                //                return (false, errors);
                //            }

                //            for (int i = 0; i < expectedHeaders.Count; i++)
                //            {
                //                if (!string.Equals(expectedHeaders[i], actualHeaders[i], StringComparison.OrdinalIgnoreCase))
                //                {
                //                    errors.Add($"Header mismatch at column {i + 1}: Expected '{expectedHeaders[i]}', Found '{actualHeaders[i]}'");
                //                }
                //            }

                if (errors.Any())
                {
                    _logger.LogWarning("[{CorrelationId}] Header validation failed", correlationId);
                    errors.Insert(0, "Invalid or modified Excel header. Please use the official import template.");
                    return (false, errors);
                }


                if (worksheet.Dimension.End.Row < 2)
                {
                    _logger.LogWarning("[{CorrelationId}] Empty Excel file (no data rows)", correlationId);
                    errors.Add("The Excel file contains no data.");
                    return (false, errors);
                }

                // ===== FETCH REFERENCE DATA =====
                _logger.LogInformation("[{CorrelationId}] Fetching reference data from database...", correlationId);
                var refDataStopwatch = System.Diagnostics.Stopwatch.StartNew();

                var existingStudents = await _context.Students
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
                .Select(s => new
                {
                    s.AdmissionPrefix,
                    s.AdmissionNumber,
                    FullAdmissionNo = ((s.AdmissionPrefix ?? "") + (s.AdmissionNumber ?? "")).Trim().ToUpper()
                })
                .ToListAsync();

                var dbAdmissionNos = existingStudents
                    .Select(s => s.FullAdmissionNo)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);


                var schools = await _context.Schools.FindAsync(schoolId);

                refDataStopwatch.Stop();
                _logger.LogInformation("[{CorrelationId}] Reference data loaded in {ElapsedMs}ms",
                    correlationId, refDataStopwatch.ElapsedMilliseconds);
                _logger.LogInformation("[{CorrelationId}] - Existing students: {StudentCount}", correlationId, existingStudents.Count);
                _logger.LogInformation("[{CorrelationId}] - School: {SchoolName}", correlationId, schools?.SchoolName ?? "NOT FOUND");

                // ===== ROW-BY-ROW VALIDATION =====
                _logger.LogInformation("[{CorrelationId}] Starting row validation...", correlationId);
                int totalRows = worksheet.Dimension.End.Row;
                int validatedRows = 0;
                int skippedRows = 0;
                int errorRows = 0;

                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    if (row % 50 == 0)
                    {
                        _logger.LogInformation("[{CorrelationId}] Progress: {CurrentRow}/{TotalRows} rows processed",
                            correlationId, row, totalRows);
                    }

                    try
                    {
                        var dto = ExtractStudentDto(worksheet, row);
                        //// 🔍 Check if student already exists in database (by name + dob + school)
                        //var existingStudent = await _context.Students
                        //    .AsNoTracking()
                        //    .FirstOrDefaultAsync(s =>
                        //        s.FirstName.Trim().ToLower() == dto.StudentFirstName.Trim().ToLower() &&
                        //        s.LastName.Trim().ToLower() == dto.StudentLastName.Trim().ToLower() &&
                        //        s.SchoolId == schoolId &&
                        //        s.dob == dto.StudentDOB &&
                        //        !s.IsDeleted);

                        //if (existingStudent != null)
                        //{
                        //  //  errors.Add($"Row {row}: Student '{dto.StudentFirstName} {dto.StudentLastName}' with DOB {dto.StudentDOB:dd-MM-yyyy} already exists — skipped.");
                        //    continue; // ✅ Skip this student
                        //}
                        bool isEmptyRow =
                        string.IsNullOrWhiteSpace(dto.StudentFirstName) &&
                        string.IsNullOrWhiteSpace(dto.StudentLastName) &&
                        string.IsNullOrWhiteSpace(dto.StudentGender) &&
                        dto.StudentDOB == default &&
                        string.IsNullOrWhiteSpace(dto.academicyearId);

                        if (isEmptyRow)
                        {
                            skippedRows++;
                            continue;
                        }
                        AcademicYear? academicYear = null;
                        if (!string.IsNullOrWhiteSpace(dto.academicyearId))
                        {
                            var yearParts = dto.academicyearId.Split(" - ", StringSplitOptions.TrimEntries);
                            if (yearParts.Length == 2 &&
                                DateOnly.TryParseExact(yearParts[0], "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) &&
                                DateOnly.TryParseExact(yearParts[1], "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
                            {
                                academicYear = await _context.AcademicYear
                                    .FirstOrDefaultAsync(a =>
                                        a.SchoolId == schoolId &&
                                        a.StartDate == startDate &&
                                        a.EndDate == endDate);

                                if (academicYear == null)
                                {
                                    errors.Add($"Row {row}: Academic Year '{dto.academicyearId}' not found in database.");
                                    continue;
                                }
                            }
                            else
                            {
                                errors.Add($"Row {row}: Academic Year '{dto.academicyearId}' has invalid format. Use 'dd-MM-yyyy - dd-MM-yyyy'.");
                                continue;
                            }
                        }
                        else
                        {
                            errors.Add($"Row {row}: Academic Year is required.");
                            continue;
                        }


                        //bool isEmptyRow = string.IsNullOrWhiteSpace(dto.StudentFirstName) &&
                        //                  string.IsNullOrWhiteSpace(dto.StudentLastName) &&
                        //                  string.IsNullOrWhiteSpace(dto.StudentGender) &&
                        //                  dto.StudentDOB == default;

                        //if (isEmptyRow)
                        //    continue; [not needed]

                        //var missingFields = GetMissingRequiredFields(dto, row);
                        //if (missingFields.Any())
                        //{
                        //    errors.Add($"Row {row}: Missing required fields: {string.Join(", ", missingFields)}");
                        //    continue;
                        //}

                        //var parentValidationErrors = ValidateParentInfo(dto, row);
                        //if (parentValidationErrors.Any())
                        //{
                        //    errors.AddRange(parentValidationErrors);
                        //    continue;
                        //}

                        //var validationResults = ValidateDto(dto);
                        //if (validationResults.Any())
                        //{
                        //    foreach (var validationResult in validationResults)
                        //        errors.Add($"Row {row}: {validationResult.ErrorMessage}");
                        //    continue;
                        //}
                        //  Check duplicate Admission Number in Excel
                        //  Check duplicate Admission Number in Excel
                        // ✅ Admission number normalization & duplicate check
                        // ----- Admission Prefix + Number Logic -----
                        if (!string.IsNullOrWhiteSpace(dto.AdmissionNumber))
                        {
                            if (!string.IsNullOrWhiteSpace(dto.AdmissionNumber))
                            {
                                string prefix;
                                string number;
                                var match = Regex.Match(dto.AdmissionNumber.Trim(), @"^([A-Za-z]*)(\d+)$");
                                if (match.Success)
                                {
                                    prefix = match.Groups[1].Success && !string.IsNullOrWhiteSpace(match.Groups[1].Value)
                                        ? match.Groups[1].Value.ToUpper()
                                        : schools.AdmissionNumberPrefix?.ToUpper() ?? "";
                                    number = match.Groups[2].Value;
                                }
                                else
                                {
                                    prefix = schools.AdmissionNumberPrefix?.ToUpper() ?? "";
                                    number = dto.AdmissionNumber.Trim();
                                }

                                var combinedAdmissionNo = (prefix + number).Trim().ToUpper();

                                // ---- Excel duplicate check ----
                                if (!excelAdmissionNumbers.Add(combinedAdmissionNo))
                                {
                                    errors.Add($"Row {row}: Duplicate Admission Number '{combinedAdmissionNo}' found in Excel.");
                                    continue;
                                }

                                // ---- DB duplicate check ----
                                // Case 1: exact match (prefix + number)
                                if (dbAdmissionNos.Contains(combinedAdmissionNo))
                                {
                                    errors.Add($"Row {row}: Admission Number '{combinedAdmissionNo}' already exists in database.");
                                    continue;
                                }

                                // ✅ Case 2: number part already exists (any prefix)
                                if (existingStudents.Any(s => s.AdmissionNumber == number))
                                {
                                    errors.Add($"Row {row}: Admission Number '{number}' already exists in database (with same or different prefix).");
                                    continue;
                                }

                                // Save parsed values back into DTO
                                dto.AdmissionPrefix = prefix;
                                dto.AdmissionNumber = number;
                            }

                            //// ✅ Local duplicate check
                            //if (existingStudents.Any(s =>
                            //    s.FirstName.Equals(dto.StudentFirstName, StringComparison.OrdinalIgnoreCase) &&
                            //    s.LastName.Equals(dto.StudentLastName, StringComparison.OrdinalIgnoreCase) &&
                            //    s.dob == dto.StudentDOB))
                            //{
                            //    errors.Add($"Row {row}: This student already exists.");
                            //    continue;
                            //}
                        }
                        // ===== Parse Academic Year from Excel =====
                        var selectedClass = await _context.Classes
                            .FirstOrDefaultAsync(c => c.SchoolId == schoolId && c.Name == dto.classes);
                        if (selectedClass == null)
                        {
                            errors.Add($"Row {row}: Invalid class '{dto.classes}'");
                            continue;
                        }

                        Division? selectedDivision = null;

                        //  Only validate if Division cell has a value
                        if (!string.IsNullOrWhiteSpace(dto.Division))
                        {
                            selectedDivision = await _context.Divisions
                                .FirstOrDefaultAsync(d => d.ClassId == selectedClass.ClassId && d.Name == dto.Division);

                            if (selectedDivision == null)
                            {
                                errors.Add($"Row {row}: Invalid division '{dto.Division}' for class '{dto.classes}'");
                                continue;
                            }
                        }
                        //  else skip division validation entirely (optional field)



                        ////  Nationality check
                        //var nationality = await _context.Nationalities
                        //        .FirstOrDefaultAsync(n => n.Name == dto.StudentNationality);
                        //if (nationality == null)
                        //{
                        //    errors.Add($"Row {row}: Invalid nationality '{dto.StudentNationality}'");
                        //    continue;
                        //}
                        Nationality? nationality = null;
                        if (!string.IsNullOrWhiteSpace(dto.StudentNationality))
                        {
                            nationality = await _context.Nationalities
                                .FirstOrDefaultAsync(n => n.Name == dto.StudentNationality.Trim());
                            if (nationality == null)
                            {
                                errors.Add($"Row {row}: Invalid nationality '{dto.StudentNationality}'.");
                                continue;
                            }
                        }


                        ////  Resident Status check
                        //ResidentStatuses? residentStatus;
                        //    var residentValue = string.IsNullOrWhiteSpace(dto.ResidentStatus) ? null : dto.ResidentStatus.Trim();

                        //    if (residentValue == null)
                        //    {
                        //        // fallback to "N/A"
                        //        residentStatus = await _context.Residentstatuses
                        //            .FirstOrDefaultAsync(r => r.Name == "N/A");
                        //        if (residentStatus == null)
                        //        {
                        //            errors.Add($"Row {row}: Default Resident Status 'N/A' not found in database.");
                        //            continue;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        residentStatus = await _context.Residentstatuses
                        //            .FirstOrDefaultAsync(r => r.Name == residentValue);
                        //        if (residentStatus == null)
                        //        {
                        //            errors.Add($"Row {row}: Invalid resident status '{residentValue}'");
                        //            continue;
                        //        }
                        //    }
                        ResidentStatuses? residentStatus = null;
                        if (!string.IsNullOrWhiteSpace(dto.ResidentStatus))
                        {
                            var residentValue = dto.ResidentStatus.Trim();
                            residentStatus = await _context.Residentstatuses.FirstOrDefaultAsync(r => r.Name == residentValue);
                            if (residentStatus == null)
                            {
                                errors.Add($"Row {row}: Invalid resident status '{residentValue}'.");
                                continue;
                            }
                        }


                        //// ===== State =====
                        //nameofstates? state;
                        //    var stateValue = string.IsNullOrWhiteSpace(dto.StudentState) ? null : dto.StudentState.Trim();

                        //    if (stateValue == null)
                        //    {
                        //        // fallback to "N/A"
                        //        state = await _context.nameofstates.FirstOrDefaultAsync(s => s.Name == "N/A");
                        //        if (state == null)
                        //        {
                        //            errors.Add($"Row {row}: Default State 'N/A' not found in database.");
                        //            continue;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        state = await _context.nameofstates.FirstOrDefaultAsync(s => s.Name == stateValue);
                        //        if (state == null)
                        //        {
                        //            errors.Add($"Row {row}: Invalid state '{stateValue}'");
                        //            continue;
                        //        }
                        //    }
                        nameofstates? state = null;
                        if (!string.IsNullOrWhiteSpace(dto.StudentState))
                        {
                            var stateValue = dto.StudentState.Trim();
                            state = await _context.nameofstates.FirstOrDefaultAsync(s => s.Name == stateValue);
                            if (state == null)
                            {
                                errors.Add($"Row {row}: Invalid state '{stateValue}'.");
                                continue;
                            }
                        }


                        //// ===== District =====
                        //District? district;
                        //    var districtValue = string.IsNullOrWhiteSpace(dto.StudentDistrict) ? null : dto.StudentDistrict.Trim();

                        //    if (districtValue == null)
                        //    {
                        //        district = await _context.Districts.FirstOrDefaultAsync(d => d.Name == "N/A");
                        //        if (district == null)
                        //        {
                        //            errors.Add($"Row {row}: Default District 'N/A' not found in database.");
                        //            continue;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        district = await _context.Districts.FirstOrDefaultAsync(d => d.Name == districtValue);
                        //        if (district == null)
                        //        {
                        //            errors.Add($"Row {row}: Invalid district '{districtValue}'");
                        //            continue;
                        //        }
                        //    }
                        District? district = null;
                        if (!string.IsNullOrWhiteSpace(dto.StudentDistrict))
                        {
                            var districtValue = dto.StudentDistrict.Trim();
                            district = await _context.Districts.FirstOrDefaultAsync(d => d.Name == districtValue);
                            if (district == null)
                            {
                                errors.Add($"Row {row}: Invalid district '{districtValue}'.");
                                continue;
                            }
                        }


                        //// ===== Religion =====
                        //Religion? religion;
                        //    var religionValue = string.IsNullOrWhiteSpace(dto.Religion) ? null : dto.Religion.Trim();

                        //    if (religionValue == null)
                        //    {
                        //        religion = await _context.Religions.FirstOrDefaultAsync(r => r.Name == "N/A");
                        //        if (religion == null)
                        //        {
                        //            errors.Add($"Row {row}: Default Religion 'N/A' not found in database.");
                        //            continue;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        religion = await _context.Religions.FirstOrDefaultAsync(r => r.Name == religionValue);
                        //        if (religion == null)
                        //        {
                        //            errors.Add($"Row {row}: Invalid religion '{religionValue}'");
                        //            continue;
                        //        }
                        //    }
                        Religion? religion = null;
                        if (!string.IsNullOrWhiteSpace(dto.Religion))
                        {
                            var religionValue = dto.Religion.Trim();
                            religion = await _context.Religions.FirstOrDefaultAsync(r => r.Name == religionValue);
                            if (religion == null)
                            {
                                errors.Add($"Row {row}: Invalid religion '{religionValue}'.");
                                continue;
                            }
                        }


                        //// ===== Caste =====
                        //Caste? caste;
                        //    var casteValue = string.IsNullOrWhiteSpace(dto.Caste) ? null : dto.Caste.Trim();

                        //    if (casteValue == null)
                        //    {
                        //        caste = await _context.Castes.FirstOrDefaultAsync(c => c.Name == "N/A");
                        //        if (caste == null)
                        //        {
                        //            errors.Add($"Row {row}: Default Caste 'N/A' not found in database.");
                        //            continue;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        caste = await _context.Castes.FirstOrDefaultAsync(c => c.Name == casteValue);
                        //        if (caste == null)
                        //        {
                        //        //errors.Add($"Row {row}: Invalid caste '{casteValue}'");
                        //        caste = new Caste
                        //        {
                        //            Name = casteValue,
                        //            ReligionId = religion.Id
                        //        };
                        //        _context.Castes.Add(caste);
                        //        await _context.SaveChangesAsync();
                        //        caste = await _context.Castes.FirstOrDefaultAsync(c => c.Name == casteValue);
                        //        continue;
                        //        }
                        //    }


                        Caste? caste = null;
                        if (!string.IsNullOrWhiteSpace(dto.Caste))
                        {
                            var casteValue = dto.Caste.Trim();
                            caste = await _context.Castes.FirstOrDefaultAsync(c => c.Name == casteValue);

                            if (caste == null)
                            {
                                // ✅ Check if religion exists before creating caste
                                if (religion == null || religion.Id == 0)
                                {
                                    _logger.LogWarning("[{CorrelationId}] Row {RowNumber}: Cannot create caste '{Caste}' without a valid religion",
                                        correlationId, row, casteValue);
                                    errors.Add($"Row {row}: Cannot create caste '{casteValue}' without specifying a valid religion first.");
                                    errorRows++;
                                    continue;
                                }

                                // ✅ Create new caste with validated religion
                                _logger.LogInformation("[{CorrelationId}] Row {RowNumber}: Creating new caste '{Caste}' for religion '{Religion}'",
                                    correlationId, row, casteValue, religion.Name);

                                caste = new Caste
                                {
                                    Name = casteValue,
                                    ReligionId = religion.Id  // ✅ Use .Value since we validated it's not null
                                };

                                _context.Castes.Add(caste);

                                try
                                {
                                    await _context.SaveChangesAsync();
                                    _logger.LogInformation("[{CorrelationId}] Row {RowNumber}: Caste '{Caste}' created successfully (ID: {CasteId})",
                                        correlationId, row, casteValue, caste.Id);
                                }
                                catch (Exception casteEx)
                                {
                                    _logger.LogError(casteEx, "[{CorrelationId}] Row {RowNumber}: Failed to save new caste '{Caste}'",
                                        correlationId, row, casteValue);
                                    errors.Add($"Row {row}: Failed to create caste '{casteValue}' - {casteEx.Message}");
                                    errorRows++;
                                    continue;
                                }
                            }
                        }

                        //// ===== Mother Tongue =====
                        //MotherTongue? motherTongue;
                        //    var mtValue = string.IsNullOrWhiteSpace(dto.mothertongue) ? null : dto.mothertongue.Trim();

                        //    if (mtValue == null)
                        //    {
                        //        motherTongue = await _context.MotherTongues.FirstOrDefaultAsync(m => m.Name == "N/A");
                        //        if (motherTongue == null)
                        //        {
                        //            errors.Add($"Row {row}: Default Mother Tongue 'N/A' not found in database.");
                        //            continue;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        motherTongue = await _context.MotherTongues.FirstOrDefaultAsync(m => m.Name == mtValue);
                        //        if (motherTongue == null)
                        //        {
                        //            errors.Add($"Row {row}: Invalid mother tongue '{mtValue}'");
                        //            continue;
                        //        }
                        //    }
                        MotherTongue? motherTongue = null;
                        if (!string.IsNullOrWhiteSpace(dto.mothertongue))
                        {
                            var mtValue = dto.mothertongue.Trim();
                            motherTongue = await _context.MotherTongues.FirstOrDefaultAsync(m => m.Name == mtValue);
                            if (motherTongue == null)
                            {
                                errors.Add($"Row {row}: Invalid mother tongue '{mtValue}'.");
                                continue;
                            }
                        }



                        validStudents.Add((dto, selectedClass, selectedDivision, nationality, residentStatus, state, district, religion, caste, motherTongue, academicYear));
                        validatedRows++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[{CorrelationId}] Row {RowNumber} ERROR: {ErrorMessage}",
                            correlationId, row, ex.Message);
                        errors.Add($"Row {row}: {ex.Message}");
                        var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                        errors.Add($"Row {row}: Internal error occurred: {innerMessage}");
                        errorRows++;
                    }
                }

                _logger.LogInformation("[{CorrelationId}] Validation complete: Valid={ValidRows}, Errors={ErrorRows}, Skipped={SkippedRows}",
                    correlationId, validatedRows, errorRows, skippedRows);

                if (errors.Any() || validStudents.Count == 0)
                {
                    if (!errors.Any())
                        errors.Add("No valid student records found in the Excel file.");

                    _logger.LogWarning("[{CorrelationId}] ❌ IMPORT FAILED: {ErrorCount} errors", correlationId, errors.Count);
                    return (false, errors);
                }

                // ===== DATABASE TRANSACTION =====
                _logger.LogInformation("[{CorrelationId}] Starting database transaction...", correlationId);
                var transactionStopwatch = System.Diagnostics.Stopwatch.StartNew();

                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var school = await _context.Schools.FindAsync(schoolId);
                    var newStudents = new List<Student>();
                    //  Get last student code from DB once
                    var lastStudentCode = await _generateCode.GetLastStudentCodeAsync(school);

                    _logger.LogInformation("[{CorrelationId}] Creating {StudentCount} student records...", correlationId, validStudents.Count);

                    // 1️⃣ Create student objects
                    foreach (var (dto, selectedClass, selectedDivision, nationality, residentStatus, state, district, religion, caste, mothertongue, academicYear) in validStudents)
                    {


                        lastStudentCode++;
                        var student = new Student
                        {
                            FirstName = dto.StudentFirstName,
                            MiddelName = dto.StudentMiddleName,
                            LastName = dto.StudentLastName,
                            dob = dto.StudentDOB,
                            Gender = Enum.TryParse<Gender>(dto.StudentGender?.Trim(), true, out var g) ? g : default,

                            AdmissionDate = dto.AdmissionDate,
                            Address = dto.StudentAddress,
                            //City = dto.StudentCity,
                            //State = dto.StudentState,
                            PinCode = dto.StudentPincode ?? 0,
                            RollNo = dto.RollNo ?? 0,

                            Landmark = dto.Landmark,
                            AadhaarCardNumber = long.TryParse(dto.AadhaarCardNumber, out var aadhaar)
                            ? aadhaar
                            : (long?)null,

                            //Religion = dto.Religion,
                            BloodType = dto.BloodType,
                            IsBusFacilityEnabled = dto.IsBusFacilityRequired,
                            RequestedPickupPoint = dto.RequestedPickupPoint,
                            AcademicYearId = academicYear?.AcademicYearId,

                            SchoolId = schoolId,
                            ClassId = selectedClass.ClassId,
                            DivisionId = selectedDivision?.DivisionId,
                            PreviousSchoolName = dto.previousschoolname,
                            specificsyllabus = dto.specificsyllabus,
                            curriculums = Enum.TryParse<curriculum>(dto.syllabus?.Trim(), true, out var cur)
                            ? cur
                            : curriculum.NA,   // 0 = N/A

                            //             language = Enum.TryParse<firstlanguage>(dto.firstlanguage?.Trim(), true, out var lang)
                            //? lang
                            //: firstlanguage.NA,   // 0 = N/A

                            StudentCodePrefix = school.StudentPrefix,
                            AdmissionPrefix = school.AdmissionNumberPrefix,
                            nationalityId = nationality?.NationalityId,
                            residentstatus = residentStatus?.ResidentStatusId,
                            mystateId = state?.Id,
                            mydistrictId = district?.Id,
                            ReligionId = religion?.Id,
                            casteId = caste?.Id,
                            mothertongueId = mothertongue?.Id,
                            classto = dto.classto,
                            lastclassattende = dto.lastclassattende,
                            yearfrom = dto.yearfrom,
                            yearto = dto.yearto,
                            reasonforleaving = dto.reason,
                            transportmode = dto.Transportmode,
                            category = dto.category,
                            StudentCodeNumber = lastStudentCode.ToString($"D{school.NumberOfDigit}"),

                            City = dto.StudentCity,
                            transfercertificateno = dto.TCno,
                            isparentstaff = dto.isparentemployed


                        };


                        //student.AdmissionNumber = await GenerateAdmissionNumber(school, student.StudentId, school.NumberOfDigit);
                        //  Admission Number logic
                        // Admission Number logic
                        if (!string.IsNullOrWhiteSpace(dto.AdmissionNumber))
                        {
                            student.AdmissionPrefix = dto.AdmissionPrefix ?? school.AdmissionNumberPrefix;
                            student.AdmissionNumber = dto.AdmissionNumber;

                            // Update admission counter
                            if (long.TryParse(student.AdmissionNumber, out var admissionNum))
                            {
                                var admissionCounter = await _context.AdmissionNumberCounters
                                    .FirstOrDefaultAsync(s => s.SchoolId == school.Id);

                                if (admissionCounter == null)
                                {
                                    admissionCounter = new AdmissionNumberCounter
                                    {
                                        SchoolId = school.Id,
                                        LastAdmissionNumber = admissionNum
                                    };
                                    _context.AdmissionNumberCounters.Add(admissionCounter);
                                }
                                else if (admissionNum > admissionCounter.LastAdmissionNumber)
                                {
                                    admissionCounter.LastAdmissionNumber = admissionNum;
                                    _context.AdmissionNumberCounters.Update(admissionCounter);
                                }
                            }
                        }
                        else
                        {
                            student.AdmissionPrefix = school.AdmissionNumberPrefix;
                            student.AdmissionNumber = await GenerateAdmissionNumber(school, student.StudentId, school.NumberOfDigit);
                        }

                        if (!string.IsNullOrWhiteSpace(dto.ProfileImageName))
                        {
                            student.ProfileImageName = $"Uploads/Profile/{student.FirstName}_{dto.ProfileImageName}";
                        }

                        if (!string.IsNullOrWhiteSpace(dto.BirthCertificate))
                        {
                            student.BirthCertificate = $"Uploads/Birth_Certificate/{student.FirstName}{student.LastName}_{dto.BirthCertificate}";
                        }

                        if (!string.IsNullOrWhiteSpace(dto.OCIcard))
                        {
                            student.Ocicard = $"Uploads/OCICard_Certificate/{student.FirstName + student.LastName}_{dto.OCIcard}";
                        }
                        if (!string.IsNullOrWhiteSpace(dto.passportcopy))
                        {
                            student.Ocicard = $"Uploads/Passport_Certificate/{student.FirstName + student.LastName}_{dto.passportcopy}";
                        }


                        newStudents.Add(student);
                    }

                    // 2 Save students first (generate StudentId)
                    _logger.LogInformation("[{CorrelationId}] Saving {StudentCount} students...", correlationId, newStudents.Count);
                    await _context.Students.AddRangeAsync(newStudents);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("[{CorrelationId}] Students saved successfully", correlationId);

                    // 3️⃣ Now add related entities with StudentId available
                    _logger.LogInformation("[{CorrelationId}] Creating related entities (parents, emergency contacts, etc.)...", correlationId);
                    var newEmergencyContacts = new List<EmergencyContact>();
                    var newInterests = new List<AreaOfIntereset>();
                    var newlanguages = new List<studentlanguage>();
                    var newmedical = new List<medicalinformation>();
                    var newSiblings = new List<Studentsibiling>();
                    int parentCount = 0;

                    foreach (var studentTuple in validStudents)
                    {
                        var dto = studentTuple.dto;
                        var student = newStudents.FirstOrDefault(s =>
                            s.FirstName.Equals(dto.StudentFirstName, StringComparison.OrdinalIgnoreCase) &&
                            s.LastName.Equals(dto.StudentLastName, StringComparison.OrdinalIgnoreCase) &&
                            s.dob == dto.StudentDOB);

                        if (student == null)
                            continue;

                        async Task AddSiblingIfExistsAsync(string? name, string? className, string? divisionName)
                        {
                            if (!string.IsNullOrWhiteSpace(name))
                            {
                                //  Find matching class and division by name
                                var siblingClass = await _context.Classes
                                    .FirstOrDefaultAsync(c =>
                                        c.Name.Trim().ToLower() == className!.Trim().ToLower() &&
                                        c.SchoolId == schoolId);

                                Division? siblingDivision = null;
                                if (!string.IsNullOrWhiteSpace(divisionName))
                                {
                                    siblingDivision = await _context.Divisions
                                        .FirstOrDefaultAsync(d =>
                                            d.Name.Trim().ToLower() == divisionName.Trim().ToLower() &&
                                            d.Class.SchoolId == schoolId);
                                }

                                newSiblings.Add(new Studentsibiling
                                {
                                    StudentId = student.StudentId,
                                    sibilingname = name.Trim(),
                                    ClassId = siblingClass?.ClassId,
                                    divisionId = siblingDivision?.DivisionId
                                });
                            }
                        }

                        // ✅ Add up to 3 siblings dynamically
                        await AddSiblingIfExistsAsync(dto.Sibling1Name, dto.Sibling1Class, dto.Sibling1Division);
                        await AddSiblingIfExistsAsync(dto.Sibling2Name, dto.Sibling2Class, dto.Sibling2Division);
                        await AddSiblingIfExistsAsync(dto.Sibling3Name, dto.Sibling3Class, dto.Sibling3Division);
                    }

                    // ✅ Save all siblings
                    if (newSiblings.Any())
                    {
                        await _context.Studentsibiling.AddRangeAsync(newSiblings);
                    }


                    foreach (var studentTuple in validStudents)
                    {
                        var dto = studentTuple.dto; // access only dto

                        var student = newStudents.First(s =>
                            s.FirstName.Equals(dto.StudentFirstName, StringComparison.OrdinalIgnoreCase) &&
                            s.LastName.Equals(dto.StudentLastName, StringComparison.OrdinalIgnoreCase) &&
                            s.dob == dto.StudentDOB);


                        newEmergencyContacts.Add(new EmergencyContact
                        {
                            Name = dto.EmergencyContactName,
                            Relationship = dto.EmergencyContactRelationship,
                            Address = dto.EmergencyContactAddress,
                            Mobile = dto.EmergencyContactMobile,
                            Email = dto.EmergencyContactEmail,
                            StudentId = student.StudentId
                        });

                        newmedical.Add(new medicalinformation
                        {
                            longtermmedicalcondition = dto.longtermmedicalcondtion,
                            Allergies = dto.Allergies,
                            specialneeds = dto.Allergies,
                            studentid = student.StudentId
                        });

                        if (!string.IsNullOrWhiteSpace(dto.AreaOfInterest))
                        {
                            var interests = dto.AreaOfInterest.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            foreach (var interest in interests)
                                newInterests.Add(new AreaOfIntereset { Areaofinterest = interest, StudentId = student.StudentId });
                        }

                        //if (!string.IsNullOrWhiteSpace(dto.languageknown))
                        //{
                        //    var languages = dto.languageknown.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        //    foreach (var lan in languages)
                        //        newlanguages.Add(new studentlanguage { languages = lan, StudentId = student.StudentId });
                        //}
                        //  Save Login Setting
                        // Always create login setting (no need to check dto.loginrequired)
                        NotificationOption notifyBy;
                        if (!Enum.TryParse<NotificationOption>(dto.communicationmode, true, out notifyBy))
                        {
                            notifyBy = NotificationOption.Email; // default
                        }

                        var loginSetting = new StudentParentLoginSetting
                        {
                            StudentId = student.StudentId,
                            SendLoginCredentials = true, // always true
                            NotifyBy = notifyBy
                        };

                        _context.StudentParentLoginSettings.Add(loginSetting);
                        await _context.SaveChangesAsync();


                        //                   // Parents
                        //                   bool isGuardianFather = dto.guardiantype?.Equals("Father", StringComparison.OrdinalIgnoreCase) ?? false;
                        //                   bool isGuardianMother = dto.guardiantype?.Equals("Mother", StringComparison.OrdinalIgnoreCase) ?? false;
                        //                   if (!string.IsNullOrWhiteSpace(dto.FatherFirstName)
                        //|| !string.IsNullOrWhiteSpace(dto.FatherLastName)
                        //|| !string.IsNullOrWhiteSpace(dto.FatherEmail)
                        //|| !string.IsNullOrWhiteSpace(dto.FatherPhoneNumber))
                        //                   {
                        //                       var fatherDto = new CreateParentDTO
                        //                       {
                        //                           FirstName = dto.FatherFirstName,
                        //                           LastName = dto.FatherLastName,
                        //                           PhoneNumber = dto.FatherPhoneNumber,
                        //                           Email = dto.FatherEmail,
                        //                           Qualification = dto.FatherQualification,
                        //                           Profession = dto.FatherProfession,
                        //                           Relationship = RelationShip.Father,
                        //                           isParentLoginRequired = dto.FatherLoginRequired,
                        //                           adharcard=dto.FatherAadharcard,
                        //                           annualincome=dto.FatherAnnualincome,
                        //                       };
                        //                       var (father, isNewFather, fatherPassword) = await HandleParentAsync(fatherDto, student, school);
                        //                       if (isGuardianFather)
                        //                       {
                        //                           await MarkAsGuardianAsync(father.Id, GuardianType.Father); // a helper method to update DB
                        //                       }
                        //                       SendEmailToParentAsync(isNewFather, father, student, school, fatherPassword);
                        //                   }

                        //                   if (!string.IsNullOrWhiteSpace(dto.MotherEmail))
                        //                   {
                        //                       var motherDto = new CreateParentDTO
                        //                       {
                        //                           FirstName = dto.MotherFirstName,
                        //                           LastName = dto.MotherLastName,
                        //                           PhoneNumber = dto.MotherPhoneNumber,
                        //                           Email = dto.MotherEmail,
                        //                           Qualification = dto.MotherQualification,
                        //                           Profession = dto.MotherProfession,
                        //                           Relationship = RelationShip.Mother,
                        //                           isParentLoginRequired = dto.MotherLoginRequired,
                        //                           adharcard=dto.MotherAadharcard,
                        //                           annualincome=dto.MotherAnnualincome
                        //                       };
                        //                       var (mother, isNewMother, motherPassword) = await HandleParentAsync(motherDto, student, school);
                        //                       if (isGuardianMother)
                        //                       {
                        //                           await MarkAsGuardianAsync(mother.Id, GuardianType.Mother); // ✅ use ParentId
                        //                       }
                        //                       SendEmailToParentAsync(isNewMother, mother, student, school, motherPassword);
                        //                   }

                        //                   // Determine if Guardian is Father or Mother


                        //                   if (!string.IsNullOrWhiteSpace(dto.GuardianEmail))
                        //                   {
                        //                       // Normal guardian case
                        //                       var guardianDto = new CreateGuardianDTO
                        //                    {
                        //                           FirstName = dto.GuardianFirstName,
                        //                           LastName = dto.GuardianLastName,
                        //                           PhoneNumber = dto.GuardianPhoneNumber,
                        //                           Email = dto.GuardianEmail,
                        //                           Qualification = dto.GuardianQualification,
                        //                           Profession = dto.GuardianProfession,
                        //                           Relationship = RelationShip.Guardian,
                        //                           isParentLoginRequired = dto.GuardianLoginRequired,
                        //                           adharcard = dto.GuardianAadharcard,
                        //                           Relation = dto.relation,
                        //                           GuardianType = Enum.Parse<GuardianType>(dto.guardiantype),
                        //                       };
                        //                       var (guardian, isNewGuardian, guardianPassword) = await HandleGuardianAsync(guardianDto, student, school);
                        //                       SendEmailToParentAsync(isNewGuardian, guardian, student, school, guardianPassword);
                        //                   }
                        // Determine guardian type flags
                        var isGuardianFather = string.Equals(dto.guardiantype, "Father", StringComparison.OrdinalIgnoreCase);
                        var isGuardianMother = string.Equals(dto.guardiantype, "Mother", StringComparison.OrdinalIgnoreCase);

                        // Detect data presence
                        bool hasFatherData =
                            !string.IsNullOrWhiteSpace(dto.FatherEmail) ||
                            !string.IsNullOrWhiteSpace(dto.FatherPhoneNumber) ||
                            !string.IsNullOrWhiteSpace(dto.FatherFirstName) ||
                            !string.IsNullOrWhiteSpace(dto.FatherLastName);

                        bool hasMotherData =
                            !string.IsNullOrWhiteSpace(dto.MotherEmail) ||
                            !string.IsNullOrWhiteSpace(dto.MotherPhoneNumber) ||
                            !string.IsNullOrWhiteSpace(dto.MotherFirstName) ||
                            !string.IsNullOrWhiteSpace(dto.MotherLastName);

                        bool hasGuardianData =
                            !string.IsNullOrWhiteSpace(dto.GuardianEmail) ||
                            !string.IsNullOrWhiteSpace(dto.GuardianPhoneNumber) ||
                            !string.IsNullOrWhiteSpace(dto.GuardianFirstName) ||
                            !string.IsNullOrWhiteSpace(dto.GuardianLastName);


                        var dataMigrationStatus = await _entityConfigurationRepository.GetDataMigrationCurrentStatusAsync(CancellationToken.None);

                        // ✅ Safe parsing with fallback
                        bool dataMigrationEnabled = false;
                        if (!string.IsNullOrWhiteSpace(dataMigrationStatus.Data))
                        {
                            if (bool.TryParse(dataMigrationStatus.Data, out bool result))
                            {
                                dataMigrationEnabled = result;
                            }
                            else
                            {
                                // Handle string values like "waiting", "enabled", "disabled"
                                dataMigrationEnabled = dataMigrationStatus.Data.ToLower().Trim() switch
                                {
                                    "enabled" or "active" or "on" or "yes" => true,
                                    "disabled" or "inactive" or "off" or "no" => false,
                                    "waiting" or "pending" => true, // Treat waiting as enabled
                                    _ => false // Default to disabled for unknown values
                                };
                            }
                        }

                        // ========================
                        // 1️⃣  HANDLE FATHER
                        // ========================
                        if (hasFatherData)
                        {
                            _logger.LogDebug("[{CorrelationId}] Creating father for student {StudentId}", correlationId, student.StudentId);
                            var fatherDto = new CreateParentDTO
                            {
                                FirstName = dto.FatherFirstName,
                                LastName = dto.FatherLastName,
                                PhoneNumber = dto.FatherPhoneNumber,
                                Email = dto.FatherEmail,
                                Qualification = dto.FatherQualification,
                                Profession = dto.FatherProfession,
                                Relationship = RelationShip.Father,
                                isParentLoginRequired = dto.FatherLoginRequired,
                                adharcard = dto.FatherAadharcard,
                                annualincome = dto.FatherAnnualincome,
                            };

                            var (father, isNewFather, fatherPassword) = await HandleParentAsync(fatherDto, student, school);
                            parentCount++;

                            // ✅ If guardian type = Father, mark father as guardian
                            if (isGuardianFather)
                                await MarkAsGuardianAsync(father.Id, GuardianType.Father);

                            if (!isNewFather)
                            {
                                SendExistingParentNotificationInBackgroundAsync(father, student, school);
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(dto.FatherEmail)) //&&  !dataMigrationEnabled
                                    SendEmailToParentAsync(isNewFather, father, student, school, fatherPassword);
                            }

                        }


                        // ========================
                        // 2️⃣  HANDLE MOTHER
                        // ========================
                        if (hasMotherData)
                        {
                            _logger.LogDebug("[{CorrelationId}] Creating mother for student {StudentId}", correlationId, student.StudentId);
                            var motherDto = new CreateParentDTO
                            {
                                FirstName = dto.MotherFirstName,
                                LastName = dto.MotherLastName,
                                PhoneNumber = dto.MotherPhoneNumber,
                                Email = dto.MotherEmail,
                                Qualification = dto.MotherQualification,
                                Profession = dto.MotherProfession,
                                Relationship = RelationShip.Mother,
                                isParentLoginRequired = dto.MotherLoginRequired,
                                adharcard = dto.MotherAadharcard,
                                annualincome = dto.MotherAnnualincome,
                            };

                            var (mother, isNewMother, motherPassword) = await HandleParentAsync(motherDto, student, school);
                            parentCount++;

                            // ✅ If guardian type = Mother, mark mother as guardian
                            if (isGuardianMother)
                                await MarkAsGuardianAsync(mother.Id, GuardianType.Mother);

                            if (!isNewMother)
                            {
                                SendExistingParentNotificationInBackgroundAsync(mother, student, school);
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(dto.MotherEmail) && !dataMigrationEnabled)
                                    SendEmailToParentAsync(isNewMother, mother, student, school, motherPassword);
                            }
                        }


                        // ========================
                        // 3️⃣  HANDLE SEPARATE GUARDIAN ENTRY
                        // ========================
                        if (hasGuardianData)
                        {
                            // Only proceed if guardian type is NOT 'Father' or 'Mother'
                            if (!isGuardianFather && !isGuardianMother)
                            {
                                _logger.LogDebug("[{CorrelationId}] Creating guardian for student {StudentId}", correlationId, student.StudentId);
                                if (!Enum.TryParse<GuardianType>(dto.guardiantype, true, out var gType))
                                {
                                    errors.Add($"Row : Invalid or missing guardian type. Use 'Father', 'Mother', or valid type.");
                                }
                                else
                                {
                                    var guardianDto = new CreateGuardianDTO
                                    {
                                        FirstName = dto.GuardianFirstName,
                                        LastName = dto.GuardianLastName,
                                        PhoneNumber = dto.GuardianPhoneNumber,
                                        Email = dto.GuardianEmail,
                                        Qualification = dto.GuardianQualification,
                                        Profession = dto.GuardianProfession,
                                        Relationship = RelationShip.Guardian,
                                        isParentLoginRequired = dto.GuardianLoginRequired,
                                        adharcard = dto.GuardianAadharcard,
                                        Relation = dto.relation,
                                        GuardianType = gType, // Example: Uncle, Grandparent, etc.
                                    };

                                    var (guardian, isNewGuardian, guardianPassword) = await HandleGuardianAsync(guardianDto, student, school);
                                    parentCount++;

                                    if (!isNewGuardian)
                                    {
                                        SendExistingParentNotificationInBackgroundAsync(guardian, student, school);
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrWhiteSpace(dto.GuardianEmail) && !dataMigrationEnabled)
                                            SendEmailToParentAsync(isNewGuardian, guardian, student, school, guardianPassword);
                                    }
                                }
                            }
                        }
                    }

                    _logger.LogInformation("[{CorrelationId}] Saving related entities: Siblings={SiblingCount}, Emergency={EmergencyCount}, Medical={MedicalCount}, Interests={InterestCount}, Parents={ParentCount}",
                        correlationId, newSiblings.Count, newEmergencyContacts.Count, newmedical.Count, newInterests.Count, parentCount);

                    // 4️⃣ Bulk insert related entities
                    if (newSiblings.Any())
                        await _context.Studentsibiling.AddRangeAsync(newSiblings);

                    await _context.EmergencyContacts.AddRangeAsync(newEmergencyContacts);
                    await _context.AreaOfInteresets.AddRangeAsync(newInterests);
                    await _context.studentlanguage.AddRangeAsync(newlanguages);
                    await _context.medicalinformation.AddRangeAsync(newmedical);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    transactionStopwatch.Stop();
                    _logger.LogInformation("[{CorrelationId}] Transaction committed in {ElapsedMs}ms",
                        correlationId, transactionStopwatch.ElapsedMilliseconds);

                    _cache.Remove($"Students_{schoolId}_{newStudents.First().AcademicYearId}");

                    stopwatch.Stop();
                    _logger.LogInformation("[{CorrelationId}] ========== IMPORT COMPLETED ==========", correlationId);
                    _logger.LogInformation("[{CorrelationId}] Total Duration: {TotalSeconds:F2}s",
                        correlationId, stopwatch.Elapsed.TotalSeconds);
                    _logger.LogInformation("[{CorrelationId}] Students Created: {StudentCount}",
                        correlationId, newStudents.Count);
                    _logger.LogInformation("[{CorrelationId}] Parents Created: {ParentCount}",
                        correlationId, parentCount);

                    return (true, new List<string>());
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "[{CorrelationId}] ❌ TRANSACTION ROLLBACK: {ErrorMessage}",
                        correlationId, ex.Message);
                    return (false, new List<string> { "Internal error occurred during import: " + ex.Message });
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "[{CorrelationId}] ❌ CRITICAL ERROR: {ErrorMessage}",
                    correlationId, ex.Message);
                return (false, new List<string> { $"Critical error: {ex.Message}" });
            }
        }
        private StudentImportDTO ExtractStudentDto(ExcelWorksheet sheet, int row)
        {
            return new StudentImportDTO
            {
                StudentFirstName = sheet.Cells[row, 1].Text,
                StudentMiddleName = sheet.Cells[row, 2].Text,
                StudentLastName = sheet.Cells[row, 3].Text,
                StudentDOB = ParseDateOnly(sheet.Cells[row, 4]) ?? default,
                StudentGender = sheet.Cells[row, 5].Text,
                AdmissionNumber = sheet.Cells[row, 6].Text,
                AdmissionDate = ParseDate(sheet.Cells[row, 7]),
                AadhaarCardNumber = sheet.Cells[row, 8].Text,
                StudentNationality = sheet.Cells[row, 9].Text,
                ResidentStatus = sheet.Cells[row, 10].Text,
                StudentAddress = sheet.Cells[row, 11].Text,
                StudentState = sheet.Cells[row, 12].Text,
                StudentDistrict = sheet.Cells[row, 13].Text,
                StudentCity = sheet.Cells[row, 14].Text,
                Religion = sheet.Cells[row, 15].Text,
                Caste = sheet.Cells[row, 16].Text,
                category = sheet.Cells[row, 17].Text,
                mothertongue = sheet.Cells[row, 18].Text,
                //StudentCity = sheet.Cells[row, 11].Text,
                StudentPincode = int.TryParse(sheet.Cells[row, 19].Text, out var pin) ? pin : (int?)null,


                Landmark = sheet.Cells[row, 20].Text,

                BloodType = sheet.Cells[row, 21].Text,


                classes = sheet.Cells[row, 22].Text,
                Division = sheet.Cells[row, 23].Text,
                academicyearId = sheet.Cells[row, 28].Text,
                previousschoolname = sheet.Cells[row, 29].Text,
                lastclassattende = sheet.Cells[row, 30].Text,
                classto = sheet.Cells[row, 31].Text,
                yearfrom = sheet.Cells[row, 32].Text,
                yearto = sheet.Cells[row, 33].Text,
                syllabus = sheet.Cells[row, 34].Text,
                specificsyllabus = sheet.Cells[row, 35].Text,
                //previousadmissionnumber =  sheet.Cells[row, 35].Text,
                reason = sheet.Cells[row, 36].Text,
                //firstlanguage= sheet.Cells[row, 37].Text,
                //languageknown = sheet.Cells[row,38].Text,
                TCno = sheet.Cells[row, 37].Text,
                transfercertificate = sheet.Cells[row, 38].Text,
                Transportmode = sheet.Cells[row, 39].Text,
                IsBusFacilityRequired = sheet.Cells[row, 40].Text.ToLower() == "yes",
                RequestedPickupPoint = sheet.Cells[row, 41].Text,
                isparentemployed = sheet.Cells[row, 42].Text.ToLower() == "yes",
                //loginrequired = sheet.Cells[row, 45].Text.ToLower() == "yes",
                communicationmode = sheet.Cells[row, 43].Text,

                FatherFirstName = sheet.Cells[row, 44].Text,
                //FatherMiddleName = sheet.Cells[row, 48].Text,
                FatherLastName = sheet.Cells[row, 45].Text,
                FatherEmail = sheet.Cells[row, 46].Text,
                FatherPhoneNumber = sheet.Cells[row, 47].Text,
                FatherProfession = sheet.Cells[row, 48].Text,
                FatherQualification = sheet.Cells[row, 49].Text,
                FatherLoginRequired = sheet.Cells[row, 50].Text.ToLower() == "yes",
                FatherAadharcard = sheet.Cells[row, 51].Text,
                FatherAnnualincome = sheet.Cells[row, 52].Text,

                MotherFirstName = sheet.Cells[row, 53].Text,
                //MotherMiddleName = sheet.Cells[row, 57].Text,
                MotherLastName = sheet.Cells[row, 54].Text,
                MotherEmail = sheet.Cells[row, 55].Text,
                MotherPhoneNumber = sheet.Cells[row, 56].Text,
                MotherProfession = sheet.Cells[row, 57].Text,
                MotherQualification = sheet.Cells[row, 58].Text,
                MotherLoginRequired = sheet.Cells[row, 59].Text.ToLower() == "yes",
                MotherAadharcard = sheet.Cells[row, 60].Text,
                MotherAnnualincome = sheet.Cells[row, 61].Text,


                guardiantype = sheet.Cells[row, 62].Text,
                GuardianFirstName = sheet.Cells[row, 63].Text,
                //GuardianMiddleName = sheet.Cells[row, 69].Text,
                GuardianLastName = sheet.Cells[row, 64].Text,
                GuardianEmail = sheet.Cells[row, 65].Text,
                GuardianPhoneNumber = sheet.Cells[row, 66].Text,
                GuardianProfession = sheet.Cells[row, 67].Text,
                GuardianQualification = sheet.Cells[row, 68].Text,
                GuardianLoginRequired = sheet.Cells[row, 69].Text.ToLower() == "yes",
                GuardianAadharcard = sheet.Cells[row, 70].Text,
                relation = sheet.Cells[row, 71].Text,


                EmergencyContactName = sheet.Cells[row, 72].Text,
                EmergencyContactRelationship = sheet.Cells[row, 73].Text,
                EmergencyContactAddress = sheet.Cells[row, 74].Text,
                EmergencyContactMobile = sheet.Cells[row, 75].Text,
                EmergencyContactEmail = sheet.Cells[row, 76].Text,
                AreaOfInterest = sheet.Cells[row, 77].Text,
                longtermmedicalcondtion = sheet.Cells[row, 78].Text,
                Allergies = sheet.Cells[row, 79].Text,
                specialneeds = sheet.Cells[row, 80].Text,
                Sibling1Name = sheet.Cells[row, 81].Text,
                Sibling1Class = sheet.Cells[row, 82].Text,
                Sibling1Division = sheet.Cells[row, 83].Text,

                Sibling2Name = sheet.Cells[row, 84].Text,
                Sibling2Class = sheet.Cells[row, 85].Text,
                Sibling2Division = sheet.Cells[row, 86].Text,

                Sibling3Name = sheet.Cells[row, 87].Text,
                Sibling3Class = sheet.Cells[row, 88].Text,
                Sibling3Division = sheet.Cells[row, 89].Text,
                RollNo = int.TryParse(sheet.Cells[row, 90].Text, out var roll) ? roll : (int?)null,


            };

        }
        private List<string> GetMissingRequiredFields(StudentImportDTO dto, int row)
        {
            //var missingFields = new List<string>();

            //if (string.IsNullOrWhiteSpace(dto.StudentFirstName)) missingFields.Add("StudentFirstName");
            //if (string.IsNullOrWhiteSpace(dto.StudentLastName)) missingFields.Add("StudentLastName");
            //if (string.IsNullOrWhiteSpace(dto.StudentGender)) missingFields.Add("StudentGender");
            //if (dto.StudentDOB == default) missingFields.Add("StudentDOB");
            //if (dto.AdmissionDate == null) missingFields.Add("AdmissionDate");
            //if (string.IsNullOrWhiteSpace(dto.StudentAddress)) missingFields.Add("StudentAddress");
            ////if (string.IsNullOrWhiteSpace(dto.StudentState)) missingFields.Add("StudentState");
            ////if (string.IsNullOrWhiteSpace(dto.StudentCity)) missingFields.Add("StudentCity");
            ////if (dto.StudentPincode == null) missingFields.Add("StudentPinCode");
            ////if (string.IsNullOrWhiteSpace(dto.Landmark)) missingFields.Add("Landmark");
            //if (string.IsNullOrWhiteSpace(dto.EmergencyContactName)) missingFields.Add("EmergencyContactName");
            //if (string.IsNullOrWhiteSpace(dto.EmergencyContactRelationship)) missingFields.Add("EmergencyContactRelationship");
            //if (string.IsNullOrWhiteSpace(dto.EmergencyContactAddress)) missingFields.Add("EmergencyContactAddress");
            //if (string.IsNullOrWhiteSpace(dto.EmergencyContactMobile)) missingFields.Add("EmergencyContactMobile");
            ////if (string.IsNullOrWhiteSpace(dto.EmergencyContactEmail)) missingFields.Add("EmergencyContactEmail");
            //if (string.IsNullOrWhiteSpace(dto.classes)) missingFields.Add("Class");
            //if (string.IsNullOrWhiteSpace(dto.Religion)) missingFields.Add("Religion");
            //if (string.IsNullOrWhiteSpace(dto.Caste)) missingFields.Add("Caste");
            //if (string.IsNullOrWhiteSpace(dto.category)) missingFields.Add("category");
            //if (string.IsNullOrWhiteSpace(dto.mothertongue)) missingFields.Add("mothertongue");
            //if (string.IsNullOrWhiteSpace(dto.academicyearId)) missingFields.Add("academicyearId");
            var missingFields = new List<string>();

            // Student name
            if (string.IsNullOrWhiteSpace(dto.StudentFirstName)) missingFields.Add("StudentFirstName");

            // Class
            if (string.IsNullOrWhiteSpace(dto.classes)) missingFields.Add("Class");

            // Academic year
            if (string.IsNullOrWhiteSpace(dto.academicyearId)) missingFields.Add("academicyearId");

            return missingFields;
        }
        public async Task<List<ExportStudentParentDTO>> GetStudentsWithParentAndEmergencyDetailsAsync(int schoolId, int? academicyearId = null, int? classId = null, int? divisionId = null)
        {
            var stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();
            Console.WriteLine($"[Repo] Query started at: {DateTime.Now:HH:mm:ss.fff}");
            var query = _context.Students
         .Include(s => s.Class)
         .Include(s => s.Division)
         .Include(s => s.AcademicYear)
         .Include(s => s.EmergencyContacts)
         .Include(s => s.ParentStudents).ThenInclude(ps => ps.Parent)
         .Include(s => s.StudentParentLoginSettings)
         .Include(s => s.Studentsibilings)
         .Include(s => s.AreaOfInteresets)
         .Include(s => s.studentlanguages)
         .Include(s => s.Nationality)
         .Include(s => s.ResidentStatuses)
         .Include(s => s.nameofstates)
         .Include(s => s.District)
         .Include(s => s.Religion)
         .Include(s => s.Caste)
         .Include(s => s.MotherTongue)
         .AsQueryable();

            query = query.Where(s => s.SchoolId == schoolId && !s.IsDeleted);

            if (academicyearId.HasValue)
                query = query.Where(s => s.AcademicYearId == academicyearId.Value);

            if (classId.HasValue)
                query = query.Where(s => s.ClassId == classId.Value);

            if (divisionId.HasValue)
                query = query.Where(s => s.DivisionId == divisionId.Value);

            var students = await query.ToListAsync();

            stopwatch.Stop();
            Console.WriteLine($"[Repo] Query completed at: {DateTime.Now:HH:mm:ss.fff} | Duration: {stopwatch.ElapsedMilliseconds} ms");

            var exportList = new List<ExportStudentParentDTO>();

            foreach (var student in students)
            {
                var father = student.ParentStudents?
                    .FirstOrDefault(p => p.Parent.FirstName.ToLower().Contains("father") || p.Parent.Relationship == RelationShip.Father);

                var mother = student.ParentStudents?
                    .FirstOrDefault(p => p.Parent.FirstName.ToLower().Contains("mother") || p.Parent.Relationship == RelationShip.Mother);
                //var guardian = student.ParentStudents?.FirstOrDefault(p => p.Parent.FirstName.ToLower().Contains("guardian") || p.Parent.Relationship == RelationShip.Guardian || p.Parent.GuardianType == GuardianType.Father);

                var emergency = student.EmergencyContacts?.FirstOrDefault();
                // Check if student has login enabled
                bool loginRequired = student.StudentParentLoginSettings?.Any(s => s.SendLoginCredentials) ?? false;

                // Pick emails of parents who need login
                var loginEmails = student.ParentStudents?
                    .Where(ps => ps.Parent.isParentLoginRequired == true)
                    .Select(ps => ps.Parent.Email)
                    .Where(e => !string.IsNullOrWhiteSpace(e))
                    .ToList();

                string preferredEmail = loginEmails != null && loginEmails.Any()
                    ? string.Join(", ", loginEmails)
                    : "";

                // --- Siblings ---
                string siblings = student.Studentsibilings != null && student.Studentsibilings.Any()
                    ? string.Join(", ", student.Studentsibilings.Select(sb =>
                        $"{sb.Student.FirstName}({sb.Student.Class?.Name}{sb.Student.Division?.Name})"))
                    : "";

                var guardians = student.ParentStudents?
                       .Where(ps =>
                           (ps.Parent.Relationship == RelationShip.Guardian && ps.Parent.GuardianType == GuardianType.Other) ||
                           ((ps.Parent.Relationship == RelationShip.Father || ps.Parent.Relationship == RelationShip.Mother)
                            && ps.Parent.GuardianType.HasValue && ps.Parent.GuardianType != GuardianType.Other))
                       .Select(ps => new
                       {
                           Name = string.Join(" ", new[] { ps.Parent.FirstName, ps.Parent.MiddleName, ps.Parent.LastName }.Where(n => !string.IsNullOrWhiteSpace(n))),
                           Mobile = ps.Parent.PhoneNumber ?? "",
                           Email = ps.Parent.Email ?? "",
                           Qualification = ps.Parent.Qualification ?? "",
                           Profession = ps.Parent.Profession ?? "",
                           Aadhaar = ps.Parent.AadhaarCard ?? ""
                       })
                       .ToList();

                exportList.Add(new ExportStudentParentDTO
                {
                    FullName = $"{student.FirstName} {CleanValue(student.MiddelName)} {student.LastName}".Trim(),
                    RollNo = student.RollNo,
                    academicyear = $"{student.AcademicYear.StartDate} to {student.AcademicYear.EndDate}",

                    ClassName = student.Class?.Name,
                    DivisionName = CleanValue(student.Division?.Name),
                    Dob = student.dob,
                    nationality = CleanValue(student.Nationality?.Name),
                    State = CleanValue(student.nameofstates?.Name),
                    District = CleanValue(student.District?.Name),
                    residentstatus = CleanValue(student.ResidentStatuses?.Name),
                    mothertongue = CleanValue(student.MotherTongue?.Name),
                    religion = CleanValue(student.Religion?.Name),
                    caste = CleanValue(student.Caste?.Name),
                    category = CleanValue(student.category),
                    City = CleanValue(student.City),
                    AdmissionDate = student.AdmissionDate.HasValue
    ? DateOnly.FromDateTime(student.AdmissionDate.Value)
    : default(DateOnly),

                    Gender = student.Gender,
                    Aadhaar = student.AadhaarCardNumber,
                    //religion=student.Religion,
                    isbusfacilityrequired = student.IsBusFacilityEnabled,


                    FatherName = string.Join(" ", new[]
{
    father?.Parent?.FirstName,
    father?.Parent?.MiddleName,
    father?.Parent?.LastName
}.Where(s => !string.IsNullOrWhiteSpace(s))),

                    FatherMobile = father?.Parent?.PhoneNumber ?? "",
                    FatherEmail = father?.Parent?.Email ?? "",
                    FatherQualification = father?.Parent?.Qualification ?? "",
                    FatherProfession = father?.Parent?.Profession ?? "",
                    Adharcard = father?.Parent?.AadhaarCard ?? "",
                    MotherName = $"{mother?.Parent?.FirstName} {mother?.Parent?.MiddleName} {mother?.Parent?.LastName}".Trim(),
                    MotherMobile = mother?.Parent?.PhoneNumber ?? "",
                    MotherEmail = mother?.Parent?.Email ?? "",
                    MotherQualification = mother?.Parent?.Qualification ?? "",
                    MotherProfession = mother?.Parent?.Profession ?? "",
                    Adharcardmother = father?.Parent?.AadhaarCard ?? "",

                    Address = CleanValue(student.Address),
                    //State=student.State,
                    //city=student.City,
                    pincode = student.PinCode,

                    landmark = CleanValue(student.Landmark),
                    bloodtype = CleanValue(student.BloodType),
                    requestedpickuppoint = CleanValue(student.RequestedPickupPoint),
                    transportmode = CleanValue(student.transportmode),


                    EmergencyContactName = emergency?.Name ?? "",
                    EmergencyContactRelationship = emergency?.Relationship ?? "",
                    EmergencyContactMobile = emergency?.Mobile ?? "",
                    EmergencyContactEmail = emergency?.Email ?? "",
                    previousschool = CleanValue(student.PreviousSchoolName),
                    firstlanguage = student.language == firstlanguage.NA ? "" : student.language.ToString(),

                    specificsyllabbus = student.specificsyllabus,
                    syllabus = student.curriculums == curriculum.NA ? "" : student.curriculums.ToString(),

                    lastclassattende = CleanValue(student.lastclassattende),
                    classto = CleanValue(student.classto),
                    yearfrom = CleanValue(student.yearfrom),
                    yearto = CleanValue(student.yearto),
                    reasonforleavingschool = CleanValue(student.reasonforleaving),
                    previousadmissionnumber = CleanValue(student.previousadmissionnumber),
                    loginrequired = loginRequired,
                    preferredemail = preferredEmail,
                    Siblings = siblings,
                    // --- Guardians ---
                    Name = guardians != null && guardians.Any() ? string.Join(", ", guardians.Select(g => g.Name)) : "",
                    Mobile = guardians != null && guardians.Any() ? string.Join(", ", guardians.Select(g => g.Mobile)) : "",
                    Email = guardians != null && guardians.Any() ? string.Join(", ", guardians.Select(g => g.Email)) : "",
                    Qualification = guardians != null && guardians.Any() ? string.Join(", ", guardians.Select(g => g.Qualification)) : "",
                    Profession = guardians != null && guardians.Any() ? string.Join(", ", guardians.Select(g => g.Profession)) : "",
                    Adharcardguardian = guardians != null && guardians.Any() ? string.Join(", ", guardians.Select(g => g.Aadhaar)) : "",


                    AreaOfInterest = student.AreaOfInteresets != null
    ? string.Join(", ", student.AreaOfInteresets.Select(a => a.Areaofinterest))
    : "",
                    languageknown = student.studentlanguages != null
    ? string.Join(", ", student.studentlanguages.Select(a => a.languages))
    : "",


                });
            }

            return exportList;
        }
        private static string CleanValue(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            var cleaned = value.Trim();
            return cleaned.Equals("N/A", StringComparison.OrdinalIgnoreCase) ? "" : cleaned;
        }



        private List<ValidationResult> ValidateDto(StudentImportDTO dto)
        {
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(dto, context, results, validateAllProperties: true);
            return results;
        }
        private List<string> ValidateParentInfo(StudentImportDTO dto, int row)
        {
            var parentErrors = new List<string>();

            bool isFatherProvided = !string.IsNullOrWhiteSpace(dto.FatherFirstName)
                                    && !string.IsNullOrWhiteSpace(dto.FatherLastName)
                                    && !string.IsNullOrWhiteSpace(dto.FatherEmail)
                                    && !string.IsNullOrWhiteSpace(dto.FatherPhoneNumber);

            bool isMotherProvided = !string.IsNullOrWhiteSpace(dto.MotherFirstName)
                                    && !string.IsNullOrWhiteSpace(dto.MotherLastName)
                                    && !string.IsNullOrWhiteSpace(dto.MotherEmail)
                                    && !string.IsNullOrWhiteSpace(dto.MotherPhoneNumber);

            if (!isFatherProvided && !isMotherProvided)
            {
                parentErrors.Add($"Row {row}: Either father's or mother's full details must be provided.");
            }

            return parentErrors;
        }
        private async Task<bool> IsDuplicateStudentAsync(StudentImportDTO dto)
        {
            return await _context.Students
                .Include(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .AnyAsync(s =>
                    s.FirstName.ToLower() == dto.StudentFirstName.ToLower() &&
                    s.MiddelName.ToLower() == dto.StudentMiddleName.ToLower() &&
                    s.LastName.ToLower() == dto.StudentLastName.ToLower() &&
                    s.ParentStudents.Any(ps =>
                        (ps.Parent.Relationship == RelationShip.Father &&
                         ps.Parent.Email.ToLower() == dto.FatherEmail.ToLower() &&
                         ps.Parent.PhoneNumber == dto.FatherPhoneNumber)
                        ||
                        (ps.Parent.Relationship == RelationShip.Mother &&
                         ps.Parent.Email.ToLower() == dto.MotherEmail.ToLower() &&
                         ps.Parent.PhoneNumber == dto.MotherPhoneNumber)
                    )
                );
        }
        public async Task<medicalinformation?> AddmedicalDetailsAsync(int Id, medicalinformation medInfo)
        {
            var existingStudent = await _context.Students
                .Include(s => s.Medicalinformations)
                .FirstOrDefaultAsync(s => s.StudentId == Id && !s.IsDeleted);

            if (existingStudent is null) throw new Exception("Student details are not found");

            var cacheKey = $"Students_{existingStudent.SchoolId}_{existingStudent.AcademicYearId}";

            // Find existing medical record for this student
            var existingMedical = await _context.medicalinformation
                .FirstOrDefaultAsync(m => m.studentid == Id);

            if (existingMedical != null)
            {
                // Update existing record
                existingMedical.longtermmedicalcondition = medInfo.longtermmedicalcondition;
                existingMedical.Allergies = medInfo.Allergies;
                existingMedical.specialneeds = medInfo.specialneeds;

                // Only update medicaldocuments if a new one is provided
                if (!string.IsNullOrEmpty(medInfo.medicaldocuments))
                {
                    existingMedical.medicaldocuments = medInfo.medicaldocuments;
                }

                _context.medicalinformation.Update(existingMedical);
            }
            else
            {
                // Create new record if none exists
                var newMedical = new medicalinformation
                {
                    longtermmedicalcondition = medInfo.longtermmedicalcondition,
                    Allergies = medInfo.Allergies,
                    specialneeds = medInfo.specialneeds,
                    medicaldocuments = medInfo.medicaldocuments,
                    studentid = existingStudent.StudentId
                };

                await _context.medicalinformation.AddAsync(newMedical);
            }

            await _context.SaveChangesAsync();

            _cache.Remove(cacheKey);

            // Return latest medical info
            return await _context.medicalinformation
                .FirstOrDefaultAsync(s => s.studentid == Id);
        }
        public async Task<List<Nationality>> GetNationalitiesAsync()
        {
            return await _context.Nationalities
                .Where(n => n.Name != "N/A" && n.Name != "A/N")
                .ToListAsync();
        }

        public async Task<List<MotherTongue>> GetMothertongueAsync()
        {
            return await _context.MotherTongues.Where(n => n.Name != "N/A").ToListAsync();
        }
        public async Task<List<Religion>> GetreligionAsync()
        {
            return await _context.Religions.Where(n => n.Name != "N/A").ToListAsync();
        }
        public async Task<List<Caste>> GetcasteAsync(int religionId)
        {
            return await _context.Castes.Where(c => c.ReligionId == religionId && c.Name != "N/A").ToListAsync();
        }
        public async Task<List<ResidentStatuses>> GetresidentstatusAsync()
        {
            return await _context.Residentstatuses.Where(n => n.Name != "N/A") // hide the default
                         .ToListAsync();
        }
        public async Task<List<nameofstates>> GetstatesAsync()
        {
            return await _context.nameofstates.Where(n => n.Name != "N/A").ToListAsync();
        }
        public async Task<List<District>> GetDistrictsAsync(int stateId)
        {
            return await _context.Districts.Where(c => c.StateId == stateId && c.Name != "N/A").ToListAsync();
        }
        public async Task<List<medicalinformation>> GetStudentMedicalinformationAsync(int studentId)
        {
            var medicalHistories = await _context.medicalinformation
                                    .Where(mh => mh.studentid == studentId)
                                    .ToListAsync();
            return medicalHistories;
        }
        private async Task<int> GetDefaultIdAsync<TEntity>(DbSet<TEntity> dbSet) where TEntity : class
        {
            // 1. Find entity where Name == "N/A"
            var entity = await dbSet.FirstOrDefaultAsync(e => EF.Property<string>(e, "Name") == "N/A");
            if (entity == null)
                throw new Exception($"Default 'N/A' record missing in {typeof(TEntity).Name} table");

            // 2. Use EF metadata to get PK
            var entityType = _context.Model.FindEntityType(typeof(TEntity));
            var pk = entityType?.FindPrimaryKey();
            if (pk == null || pk.Properties.Count == 0)
                throw new Exception($"No primary key found for {typeof(TEntity).Name}");

            var pkProperty = pk.Properties[0].PropertyInfo;

            // 3. Return value of PK property
            return (int)pkProperty.GetValue(entity)!;
        }

        public async Task<List<GetStudentlistDTO>> GetAllStudentV2Async(int schoolId, int academicYearId)
        {
            var startTime = DateTime.Now;
            Console.WriteLine("V2  Query Start Time: " + startTime);

            try
            {
                // Test the database schema first - check AspNetUsers columns
                var schemaTestQuery = @"
                    SELECT TOP 1 COLUMN_NAME 
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'AspNetUsers' 
                    ORDER BY COLUMN_NAME";

                var columns = await _context.Database.SqlQueryRaw<string>(schemaTestQuery).ToListAsync();
                Console.WriteLine($"Available columns in AspNetUsers: {string.Join(", ", columns)}");

                // Simple query without AspNetUsers join for now
                var sql = @"
                    SELECT 
                        s.StudentId,
                        s.StudentCodePrefix,
                        s.StudentCodeNumber,
                        s.AdmissionPrefix,
                        s.AdmissionNumber,
                        s.RollNo,
                        s.FirstName,
                        s.MiddelName,
                        s.LastName,
                        s.Gender,
                        s.AdmissionDate,
                        s.ClassId,
                        s.DivisionId,
                        c.Name AS ClassName,
                        d.Name AS DivisionName,
                        s.CreatedDate,
                        
                        -- Placeholder values for parent contact info (will be populated later)
                        CAST(NULL AS NVARCHAR(MAX)) AS FatherPhone,
                        CAST(NULL AS NVARCHAR(MAX)) AS FatherEmail,
                        CAST(NULL AS NVARCHAR(MAX)) AS FirstParentPhone,
                        CAST(NULL AS NVARCHAR(MAX)) AS FirstParentEmail
                    
                    FROM Students s
                    LEFT JOIN Classes c ON s.ClassId = c.ClassId
                    LEFT JOIN Divisions d ON s.DivisionId = d.DivisionId
                    
                    WHERE s.SchoolId = {0} 
                      AND s.IsDeleted = 0 
                      AND s.AcademicYearId = {1}
                    
                    ORDER BY s.CreatedDate DESC, s.AdmissionNumber DESC";

                // Execute raw SQL for maximum performance
                var results = await _context.Database.SqlQueryRaw<StudentRawResult>(sql, schoolId, academicYearId).ToListAsync();

                // Fast in-memory transformation
                var studentDTOs = results.Select(r => new GetStudentlistDTO
                {
                    StudentId = r.StudentId,
                    StudentCodePrefix = r.StudentCodePrefix,
                    StudentCodeNumber = r.StudentCodeNumber,
                    AdmissionPrefix = r.AdmissionPrefix,
                    AdmissionNumber = r.AdmissionNumber,
                    RollNo = r.RollNo,
                    FirstName = r.FirstName,
                    MiddleName = r.MiddelName,
                    LastName = r.LastName,
                    Gender = r.Gender,
                    AdmissionDate = r.AdmissionDate,
                    Mobile = r.FatherPhone ?? r.FirstParentPhone ?? string.Empty,
                    Email = r.FatherEmail ?? r.FirstParentEmail ?? string.Empty,
                    Class = new GetClassDTO
                    {
                        ClassId = r.ClassId ?? 0,
                        Name = r.ClassName ?? "No Class Assigned"
                    },
                    Division = new GetDivisionDTO
                    {
                        DivisionId = r.DivisionId ?? 0,
                        Name = r.DivisionName ?? "No Division Assigned"
                    },
                    AttendanceStatus = "Not Marked"
                }).ToList();

                var endTime = DateTime.Now;
                Console.WriteLine("V2 Optimized Query End Time: " + endTime);
                var duration = endTime - startTime;
                Console.WriteLine("V2 Optimized Query Duration: " + duration.TotalMilliseconds + " ms");

                return studentDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllStudentV2Async: {ex.Message}");
                throw new Exception($"Error in GetAllStudentV2Async: {ex.Message}", ex);
            }
        }
        private async Task MarkAsGuardianAsync(string studentParentId, GuardianType type)
        {
            var parent = await _context.Parents.FindAsync(studentParentId);
            if (parent != null)
            {
                parent.GuardianType = type;
                _context.Parents.Update(parent);
                await _context.SaveChangesAsync();
            }
        }
        public DateTime? ParseDate(ExcelRange cell)
        {
            if (cell == null || string.IsNullOrWhiteSpace(cell.Text))
                return null;

            // ✅ Case 1: System-recognized date (right aligned)
            if (cell.Value is DateTime dt)
                return dt;

            // ✅ Case 2: Text date (left aligned, e.g. "12-05-2015" or "12/05/2015")
            string text = cell.Text.Trim();

            // Try multiple formats safely
            string[] formats = { "dd-MM-yyyy", "MM-dd-yyyy", "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy" };
            if (DateTime.TryParseExact(text, formats, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime parsed))
            {
                return parsed;
            }

            // ✅ Fallback: Try general parsing (for Excel regional date formats)
            if (DateTime.TryParse(text, out parsed))
                return parsed;

            // ❌ Invalid date
            throw new Exception($"Invalid date format: '{text}'. Please use a valid date (e.g., 12-05-2015).");
        }
        public DateOnly? ParseDateOnly(ExcelRange cell)
        {
            if (cell == null || string.IsNullOrWhiteSpace(cell.Text))
                return null;

            // Case 1: System-recognized Excel date
            if (cell.Value is DateTime dt)
                return DateOnly.FromDateTime(dt);

            // Case 2: Text-based date like "12-05-2015"
            string text = cell.Text.Trim();
            string[] formats = { "dd-MM-yyyy", "MM-dd-yyyy", "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy" };

            if (DateTime.TryParseExact(
                text, formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsed))
            {
                return DateOnly.FromDateTime(parsed);
            }

            if (DateTime.TryParse(text, out parsed))
                return DateOnly.FromDateTime(parsed);

            throw new Exception($"Invalid date format: '{text}'. Please use a valid date (e.g., 12-05-2015).");
        }

        public async Task<List<Student>> GetStudentsListByAcademicYearAsync(int schoolId, int academicYearId)
        {
            return await _context.Students
                .Where(s => s.SchoolId == schoolId && s.AcademicYearId == academicYearId && !s.IsDeleted)
                .OrderBy(s => s.FirstName)
                .ToListAsync();
        }
        public async Task<StudentProfileCompletionDTO> GetStudentProfileCompletionAsync(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Nationality)
                .Include(s => s.nameofstates)
                .Include(s => s.Religion)
                .Include(s => s.Class)
                .Include(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
            {
                return new StudentProfileCompletionDTO
                {
                    StudentId = studentId,
                    CompletionPercentage = 0,
                    Message = "Student not found."
                };
            }

            // collect all parents (could be null)
            var parents = student.ParentStudents?.Select(ps => ps.Parent).Where(p => p != null).ToList() ?? new List<Parent>();

            // More robust parent detection:
            Parent? father = parents.FirstOrDefault(p =>
                p.Relationship == RelationShip.Father ||
                (p.Relationship == RelationShip.Guardian && p.GuardianType == GuardianType.Father)
            );

            Parent? mother = parents.FirstOrDefault(p =>
                p.Relationship == RelationShip.Mother ||
                (p.Relationship == RelationShip.Guardian && p.GuardianType == GuardianType.Mother)
            );

            // Guardian (only when GuardianType == Other)
            Parent? guardianOther = parents.FirstOrDefault(p =>
                p.Relationship == RelationShip.Guardian && p.GuardianType == GuardianType.Other
            );

            // Now actualFather/actualMother/actualGuardian are set
            var actualFather = father;
            var actualMother = mother;
            var actualGuardian = guardianOther;

            // Helper: whether a parent record has ANY data (so we include it in required fields if present)
            bool ParentHasAnyData(Parent? p)
            {
                if (p == null) return false;
                return !string.IsNullOrWhiteSpace(p.FirstName) ||
                       !string.IsNullOrWhiteSpace(p.LastName) ||
                       !string.IsNullOrWhiteSpace(p.PhoneNumber) ||
                       !string.IsNullOrWhiteSpace(p.Email) ||
                       (!string.IsNullOrWhiteSpace(p.AadhaarCard) && p.AadhaarCard != "NA");
            }

            // Evaluate completeness for each (your existing rules: if any data provided then all required fields must be present)
            bool isFatherComplete = IsCompleteParentInfo(actualFather);
            bool isMotherComplete = IsCompleteParentInfo(actualMother);
            bool isGuardianComplete = IsCompleteParentInfo(actualGuardian);

            // Define base student fields
            var requiredFields = new Dictionary<string, bool>
    {
        { "FirstName", !string.IsNullOrWhiteSpace(student.FirstName) && student.FirstName != "N/A" },
        { "LastName", !string.IsNullOrWhiteSpace(student.LastName) && student.LastName != "N/A" },
        { "dob", student.dob.HasValue },
        { "Gender", student.Gender.HasValue },
        { "Address", !string.IsNullOrWhiteSpace(student.Address) && student.Address != "N/A" },
        { "Category", !string.IsNullOrWhiteSpace(student.category) && student.category != "N/A" },
        { "ClassId", IsValidEntity(student.Class, student.ClassId) },
        { "mystateId", IsValidEntity(student.nameofstates, student.mystateId) },
        { "mydistrictId", IsValidEntity(student.District, student.mydistrictId) },
        { "mothertongueId", IsValidEntity(student.MotherTongue, student.mothertongueId) },
        { "Nationality", IsValidEntity(student.Nationality, student.nationalityId) },
        { "Religion", IsValidEntity(student.Religion, student.ReligionId) },
        { "AdmissionDate", student.AdmissionDate.HasValue },
        { "AdmissionNumber", !string.IsNullOrWhiteSpace(student.AdmissionNumber) }
    };

            // Only add parent entries to requiredFields if that parent record exists (or if parent's any data exists)
            // This ensures that if you typed father's name (parent record present) it will be counted in the total and evaluated.
            if (actualFather != null || ParentHasAnyData(father))
            {
                requiredFields.Add("FatherDetails", isFatherComplete);
            }

            if (actualMother != null || ParentHasAnyData(mother))
            {
                requiredFields.Add("MotherDetails", isMotherComplete);
            }

            if (actualGuardian != null || ParentHasAnyData(guardianOther))
            {
                requiredFields.Add("GuardianDetails", isGuardianComplete);
            }

            // Debug logging - helpful to see what was found
            Console.WriteLine($"Student: {student.FirstName} {student.LastName} | ClassId: {student.ClassId} | DivisionId: {student.DivisionId}");

            foreach (var kv in requiredFields)
            {
                Console.WriteLine($"Field: {kv.Key}, Filled: {kv.Value}");
            }

            void LogParent(string label, Parent? p)
            {
                if (p == null)
                {
                    Console.WriteLine($"{label}: not provided.");
                    return;
                }

                Console.WriteLine($"{label}: Relationship='{p.Relationship}', GuardianType='{p.GuardianType}', FirstName='{p.FirstName}', LastName='{p.LastName}', Phone='{p.PhoneNumber}', Email='{p.Email}', Aadhaar='{p.AadhaarCard}'");
                bool anyData = ParentHasAnyData(p);
                Console.WriteLine($"{label}: anyData={anyData}, isComplete={IsCompleteParentInfo(p)}");
            }

            LogParent("Father", actualFather);
            LogParent("Mother", actualMother);
            LogParent("GuardianOther", actualGuardian);

            int totalFields = requiredFields.Count;
            int filledFields = requiredFields.Count(f => f.Value);
            var missingFields = requiredFields.Where(f => !f.Value).Select(f => f.Key).ToList();

            // rounding rule: >= .5 up, < .5 down
            double rawPercentage = (filledFields / (double)totalFields) * 100;
            int completionPercentage = (int)Math.Floor(rawPercentage + 0.5);

            Console.WriteLine($"Total fields considered = {totalFields}");
            Console.WriteLine($"Filled fields = {filledFields}");
            Console.WriteLine($"Missing fields count = {missingFields.Count}");
            Console.WriteLine($"Missing fields: {string.Join(", ", missingFields)}");
            Console.WriteLine($"Calculated completion percentage = {completionPercentage}%");

            string message = completionPercentage < 100
                ? $"Your profile is {completionPercentage}% complete. Please complete your profile."
                : "Your profile is 100% complete.";

            return new StudentProfileCompletionDTO
            {
                StudentId = student.StudentId,
                CompletionPercentage = completionPercentage,
                Message = message,
                MissingFields = missingFields
            };
        }

        // Helper methods (unchanged)
        private bool IsValidEntity(object? entity, int? id)
        {
            if (id == null || id == 0)
                return false;

            var nameProp = entity?.GetType().GetProperty("Name");
            if (nameProp != null)
            {
                var nameValue = nameProp.GetValue(entity)?.ToString()?.Trim()?.ToUpper();
                if (nameValue == "N/A" || nameValue == "A/N" || nameValue == "NOT APPLICABLE")
                    return false;
            }

            return true;
        }

        private bool IsCompleteParentInfo(Parent? parent)
        {
            if (parent == null)
                return false;

            // Check if any data exists
            bool anyData =
                !string.IsNullOrWhiteSpace(parent.FirstName) ||
                !string.IsNullOrWhiteSpace(parent.LastName) ||
                !string.IsNullOrWhiteSpace(parent.PhoneNumber) ||
                !string.IsNullOrWhiteSpace(parent.Email) ||
                (!string.IsNullOrWhiteSpace(parent.AadhaarCard) && parent.AadhaarCard != "NA");

            if (!anyData)
                return false;

            // Require all main fields if any data exists
            bool allRequiredFilled =
                !string.IsNullOrWhiteSpace(parent.FirstName) &&
                !string.IsNullOrWhiteSpace(parent.LastName) &&
                !string.IsNullOrWhiteSpace(parent.PhoneNumber) &&
                !string.IsNullOrWhiteSpace(parent.Email) &&
                (!string.IsNullOrWhiteSpace(parent.AadhaarCard) && parent.AadhaarCard != "NA");

            return allRequiredFilled;
        }

        public async Task<bool> UpdateStudentRollNumbersAsync(UpdateRollNumbersRequest request)
        {
            if (request.StudentRollNumbers == null || !request.StudentRollNumbers.Any())
                throw new ArgumentException("No student roll numbers provided.");

            var studentIds = request.StudentRollNumbers.Select(s => s.StudentId).ToList();

            var students = await _context.Students
                .Where(s => studentIds.Contains(s.StudentId) && !s.IsDeleted)
                .ToListAsync();

            if (!students.Any())
                throw new KeyNotFoundException("No matching students found for the provided student IDs.");

            foreach (var item in request.StudentRollNumbers)
            {
                var student = students.FirstOrDefault(s => s.StudentId == item.StudentId);
                if (student != null)
                {
                    //  Check if any other student in the same class/division already has this roll number
                    bool duplicateExists = await _context.Students.AnyAsync(s =>
                        s.StudentId != student.StudentId &&
                        s.ClassId == student.ClassId &&
                        s.DivisionId == student.DivisionId &&
                        s.AcademicYearId == student.AcademicYearId &&
                        s.RollNo == item.RollNo &&
                        !s.IsDeleted);

                    if (duplicateExists)
                    {
                        throw new KeyNotFoundException(
                            $"Duplicate roll number {item.RollNo} found in Class {student.ClassId}, Division {student.DivisionId}.");
                    }

                    student.RollNo = item.RollNo;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }


    }


}

