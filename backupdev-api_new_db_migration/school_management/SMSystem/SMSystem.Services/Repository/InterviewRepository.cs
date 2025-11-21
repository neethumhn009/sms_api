using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.InterviewDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository.Utility;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.Utility;
using SMSystem.Services.Service.WelcomemailService;

public class InterviewRepository : IInterviewRepository
{
    private readonly ApplicationDbContext _context;
    private readonly StudentInterface _studentInterface;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly UserManager<Applicationuser> _userManager;
    private readonly Welcomemail _welcomemail;
    private readonly StudentHelper _studentHelper;

    public InterviewRepository(ApplicationDbContext context, StudentInterface studentInterface, IEmailService emailService, IConfiguration configuration, UserManager<Applicationuser> userManager, Welcomemail welcomemail, StudentHelper studentHelper)
    {
        _context = context;
        _studentInterface = studentInterface;
        _emailService = emailService;
        _configuration = configuration;
        _userManager = userManager;
        _welcomemail = welcomemail;
        _studentHelper = studentHelper;
    }

    // Helper: collect all valid parent/guardian emails
    private static IEnumerable<string> GetApplicantContactEmails(Applicants applicant)
    {
        return new[]
        {
            applicant.FatherEmailAddress,
            applicant.MotherEmailAddress,
            applicant.GuardianEmailAddress
        }
        .Where(e => !string.IsNullOrWhiteSpace(e) && !e.Equals("N/A", StringComparison.OrdinalIgnoreCase))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
    }

    // Helper: send same email body to multiple recipients
    private async Task<(bool success, string message)> SendToMultipleAsync(
        School school,
        Applicants applicant,
        Func<string, EmailRequest> buildEmail)
    {
        var recipients = GetApplicantContactEmails(applicant).ToList();
        if (!recipients.Any())
        {
            return (false, "No valid father/mother/guardian email addresses found.");
        }

        var failures = new List<string>();
        foreach (var to in recipients)
        {
            try
            {
                var email = buildEmail(to);
                await _emailService.SendEmailAsync(email);
            }
            catch (Exception ex)
            {
                failures.Add($"{to}: {ex.Message}");
            }
        }

        if (failures.Any())
        {
            return (false, $"Partial success. Sent to: {string.Join(", ", recipients.Except(failures.Select(f => f.Split(':')[0])))}. Failures: {string.Join("; ", failures)}");
        }

        return (true, $"Email sent to: {string.Join(", ", recipients)}");
    }

    // Centralized base query with includes and optional school filter
    private IQueryable<Interview> BuildInterviewQuery(int? schoolId = null)
    {
        var query = _context.Interviews
            .Include(i => i.Applicant)
                .ThenInclude(a => a.Class)
            .Include(i => i.Applicant)
                .ThenInclude(a => a.School)
            .Include(i => i.Applicant)
                .ThenInclude(a => a.AcademicYear)
            .AsQueryable();

        if (schoolId.HasValue)
        {
            query = query.Where(i => i.Applicant.SchoolId == schoolId.Value);
        }

        return query;
    }

    //  Schedule Interview (ApplicationStatus: Shortlisted → Scheduled)
    public async Task<Interview> AddInterviewAsync(CreateInterviewDTO dto)
    {
        var applicant = await _context.Applicants
            .FirstOrDefaultAsync(a => a.ApplicantId == dto.ApplicationId && !a.IsDeleted);

        if (applicant == null)
        {
            throw new InvalidOperationException(
                $"Applicant with ID {dto.ApplicationId} not found."
            );
        }

        if (applicant.ApplicationStatus != ApplicationStatus.Shortlisted)
        {
            throw new InvalidOperationException(
                $"Cannot schedule interview. Applicant status is '{applicant.ApplicationStatus}'. " +
                "Interviews can only be scheduled for 'Shortlisted' applicants."
            );
        }

        //if (applicant.ApplicationFeePaymentStatus != "Captured" &&
        //    applicant.ApplicationFeePaymentStatus != "captured")
        //{
        //    throw new InvalidOperationException(
        //        "Cannot schedule interview. Application fee has not been paid."
        //    );
        //}

        var existingInterview = await _context.Interviews
            .FirstOrDefaultAsync(i => i.ApplicantId == dto.ApplicationId);

        if (existingInterview != null)
        {
            throw new InvalidOperationException(
                $"Interview already exists for this applicant (Interview ID: {existingInterview.InterviewId})."
            );
        }

        if (dto.InterviewDateTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                "Interview date and time must be in the future."
            );
        }

        var interview = new Interview
        {
            ApplicantId = dto.ApplicationId,
            InterviewDateTime = dto.InterviewDateTime,
            Panel = dto.Panel
        };

        _context.Interviews.Add(interview);
        applicant.ApplicationStatus = ApplicationStatus.Scheduled;
        _context.Applicants.Update(applicant);

        await _context.SaveChangesAsync();

        return interview;
    }

    /// <summary>
    /// Update Interview Status (Pass/Failed/Reject) - Supports Reevaluation
    /// </summary>
    public async Task<bool> UpdateInterviewAsync(UpdateInterviewDTO dto)
    {
        var interview = await _context.Interviews
            .Include(i => i.Applicant)
            .FirstOrDefaultAsync(i => i.InterviewId == dto.InterviewId);

        if (interview == null)
            return false;

        var applicant = interview.Applicant;

        // ==========================================
        // VALIDATION RULES
        // ==========================================

        // 1. Cannot update if already passed and paid
        if (applicant.ApplicationStatus == ApplicationStatus.Pass &&
            !string.IsNullOrWhiteSpace(applicant.AdmissionFeePaymentId))
        {
            throw new InvalidOperationException(
                "Cannot update interview. Applicant has already paid admission fee and is being converted to student."
            );
        }

        // 5. Must be scheduled (or being reevaluated) before Pass/Failed/Rejected
        if (dto.ApplicationStatus == ApplicationStatus.Pass ||
            dto.ApplicationStatus == ApplicationStatus.Failed ||
            dto.ApplicationStatus == ApplicationStatus.Rejected)
        {
            if (applicant.ApplicationStatus != ApplicationStatus.Scheduled &&
                applicant.ApplicationStatus != ApplicationStatus.Rejected &&
                applicant.ApplicationStatus != ApplicationStatus.Failed)
            {
                throw new InvalidOperationException(
                    $"Cannot set interview result. Current status is '{applicant.ApplicationStatus}'. " +
                    "Interview must be in 'Scheduled', 'Rejected', or 'Failed' status."
                );
            }

            if (applicant.ApplicationStatus == ApplicationStatus.Scheduled &&
                interview.InterviewDateTime.Date > DateTime.Now.Date)
            {
                throw new InvalidOperationException(
                    $"Cannot set interview result before scheduled time ({interview.InterviewDateTime:dd-MM-yyyy HH:mm}). " +
                    "Please wait until the interview has occurred."
                );
            }

            if (dto.ApplicationStatus == ApplicationStatus.Pass ||
                dto.ApplicationStatus == ApplicationStatus.Failed)
            {
                if (!interview.IsPresent)
                {
                    throw new InvalidOperationException(
                        "Cannot set Pass/Failed status. Applicant was not marked as present for the interview. " +
                        "Please mark attendance first using the 'mark-attendance' endpoint."
                    );
                }

                if (!dto.Score.HasValue || dto.Score.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "Interview score is required and must be greater than 0 when setting Pass/Failed."
                    );
                }

                if (dto.Score.Value > 100)
                {
                    throw new InvalidOperationException(
                        "Interview score cannot exceed 100."
                    );
                }
            }
        }

        // 6. Allow backwards movement from Rejected/Failed for reevaluation
        var currentStatus = (int)applicant.ApplicationStatus;
        var newStatus = (int)dto.ApplicationStatus;

        bool isReevaluation = applicant.ApplicationStatus == ApplicationStatus.Rejected ||
                              applicant.ApplicationStatus == ApplicationStatus.Failed;

        if (newStatus < currentStatus && !isReevaluation &&
            dto.ApplicationStatus != ApplicationStatus.Rejected &&
            dto.ApplicationStatus != ApplicationStatus.Failed)
        {
            throw new InvalidOperationException(
                $"Cannot move backwards from '{applicant.ApplicationStatus}' to '{dto.ApplicationStatus}'."
            );
        }

        if (dto.ApplicationStatus == ApplicationStatus.Rejected)
        {
            if (string.IsNullOrWhiteSpace(dto.RejectionReason))
            {
                throw new InvalidOperationException(
                    "Rejection reason is required when marking an interview as Rejected."
                );
            }

            applicant.RejectionReason = dto.RejectionReason;
        }

        if (dto.ApplicationStatus == ApplicationStatus.Failed)
        {
            if (string.IsNullOrWhiteSpace(dto.RejectionReason))
            {
                throw new InvalidOperationException(
                    "Failure reason is required when marking an interview as Failed."
                );
            }

            applicant.RejectionReason = dto.RejectionReason;
        }

        if ((applicant.ApplicationStatus == ApplicationStatus.Rejected ||
             applicant.ApplicationStatus == ApplicationStatus.Failed) &&
            dto.ApplicationStatus != ApplicationStatus.Rejected &&
            dto.ApplicationStatus != ApplicationStatus.Failed)
        {
            applicant.RejectionReason = null;
        }

        if (dto.Score.HasValue)
            interview.Score = dto.Score.Value;

        applicant.ApplicationStatus = dto.ApplicationStatus;

        _context.Interviews.Update(interview);
        _context.Applicants.Update(applicant);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetAllInterviewsAsync(int? schoolId = null)
    {
        return await BuildInterviewQuery(schoolId)
            .OrderByDescending(i => i.InterviewDateTime)
            .Select(i => MapToDTO(i))
            .ToListAsync();
    }

    public async Task<InterviewGetDTO?> GetInterviewByIdAsync(int interviewId)
    {
        var interview = await _context.Interviews
            .Include(i => i.Applicant)
                .ThenInclude(a => a.Class)
            .Include(i => i.Applicant)
                .ThenInclude(a => a.School)
            .Include(i => i.Applicant)
                .ThenInclude(a => a.AcademicYear)
            .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

        return interview == null ? null : MapToDTO(interview);
    }

    public async Task<bool> UpdateApplicationStatusAfterPaymentAsync(int interviewId)
    {
        var interview = await _context.Interviews
            .Include(i => i.Applicant)
            .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

        if (interview == null) return false;

        if (interview.Applicant.ApplicationStatus != ApplicationStatus.Pass)
        {
            throw new InvalidOperationException(
                "Cannot process payment. Applicant has not passed the interview."
            );
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Student?> ConvertApplicantToStudentAsync(int interviewId)
    {
        var interview = await _context.Interviews
            .Include(i => i.Applicant)
                .ThenInclude(a => a.Class)
            .Include(i => i.Applicant)
                .ThenInclude(a => a.AcademicYear)
            .Include(i => i.Applicant)
                .ThenInclude(a => a.School)
            .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

        if (interview == null || interview.Applicant == null)
            return null;

        var applicant = interview.Applicant;

        var existingStudent = await _context.Students
            .FirstOrDefaultAsync(s =>
                s.FirstName == applicant.FirstName &&
                s.LastName == applicant.LastName &&
                s.dob == DateOnly.FromDateTime(applicant.DOB.ToDateTime(TimeOnly.MinValue)) &&
                s.SchoolId == applicant.SchoolId);

        if (existingStudent != null)
            return existingStudent;

        var student = new Student
        {
            FirstName = applicant.FirstName,
            MiddelName = applicant.MiddelName,
            LastName = applicant.LastName,
            dob = DateOnly.FromDateTime(applicant.DOB.ToDateTime(TimeOnly.MinValue)),
            Gender = applicant.Gender,
            AdmissionDate = applicant.AdmissionDate,
            AadhaarCardNumber = applicant.AadhaarCardNumber,
            Address = applicant.Address,
            PinCode = applicant.PinCode,
            Mobile = applicant.Mobile,
            AlternateMobile = applicant.AlternateMobile,
            Email = applicant.Email,
            BloodType = applicant.BloodType,
            ProfileImageName = applicant.PassportSizePhotoName,
            BirthCertificate = applicant.BirthCertificate,
            TransferCerificate = applicant.TransferCerificate,
            Marklist = applicant.Marklist,
            ClassId = applicant.ClassId,
            AcademicYearId = applicant.AcademicYearId,
            SchoolId = applicant.SchoolId,
            nationalityId = applicant.NationalityId,
            ReligionId = applicant.ReligionId,
            casteId = applicant.CasteId,
            mothertongueId = applicant.MotherTongueId,
            category = applicant.Category,
            PreviousSchoolName = applicant.PreviousSchoolName,
            BoardPreviousSchool = applicant.BoardPreviousSchool,
            PreviousSchoolAddress = applicant.PreviousSchoolAddress,
            lastclassattende = applicant.LastClassAttended,
            reasonforleaving = applicant.ReasonForLeaving,
            IsBusFacilityEnabled = applicant.IsBusFacilityEnabled,
            RequestedPickupPoint = applicant.RequestedPickupPoint,
            City = applicant.City,
            transfercertificateno = applicant.TransferCertificateNumber,
            IsDeleted = false
        };

        var createdStudent = await _studentInterface.CreateStudentsAsync(student);

        if (createdStudent != null)
        {
            try
            {
                string parentEmail = !string.IsNullOrWhiteSpace(applicant.FatherEmailAddress) && applicant.FatherEmailAddress != "N/A"
                    ? applicant.FatherEmailAddress
                    : !string.IsNullOrWhiteSpace(applicant.MotherEmailAddress) && applicant.MotherEmailAddress != "N/A"
                        ? applicant.MotherEmailAddress
                        : null;

                string parentName = !string.IsNullOrWhiteSpace(applicant.FatherName) && applicant.FatherName != "N/A"
                    ? applicant.FatherName
                    : !string.IsNullOrWhiteSpace(applicant.MotherName) && applicant.MotherName != "N/A"
                        ? applicant.MotherName
                        : null;

                string parentMobile = !string.IsNullOrWhiteSpace(applicant.FatherMobileNumber) && applicant.FatherMobileNumber != "N/A"
                    ? applicant.FatherMobileNumber
                    : !string.IsNullOrWhiteSpace(applicant.MotherMobileNumber) && applicant.MotherMobileNumber != "N/A"
                        ? applicant.MotherMobileNumber
                        : null;

                if (!string.IsNullOrWhiteSpace(parentEmail) && !string.IsNullOrWhiteSpace(parentName))
                {
                    var existingParent = await _userManager.FindByEmailAsync(parentEmail);

                    if (existingParent == null)
                    {
                        var password = PasswordGenerator.GeneratePassword();

                        var parent = new Parent
                        {
                            Email = parentEmail,
                            UserName = parentEmail,
                            FirstName = parentName.Split(' ').FirstOrDefault() ?? parentName,
                            LastName = parentName.Split(' ').Skip(1).FirstOrDefault() ?? "",
                            PhoneNumber = parentMobile,
                            EmailConfirmed = true,
                            isParentLoginRequired = true
                        };

                        var result = await _userManager.CreateAsync(parent, password);

                        if (result.Succeeded)
                        {
                            await _userManager.AddToRoleAsync(parent, "Parent");

                            var parentStudent = new ParentStudent
                            {
                                ParentId = parent.Id,
                                StudentId = createdStudent.StudentId
                            };
                            _context.ParentStudents.Add(parentStudent);

                            var loginSetting = new StudentParentLoginSetting
                            {
                                StudentId = createdStudent.StudentId,
                                SendLoginCredentials = true,
                                NotifyBy = NotificationOption.Email,
                                CreatedAt = DateTime.Now
                            };
                            _context.StudentParentLoginSettings.Add(loginSetting);

                            await _context.SaveChangesAsync();

                            if (applicant.School != null)
                            {
                                var emailResult = await SendStudentLoginCredentialsAsync(
                                    createdStudent,
                                    applicant.School,
                                    parentEmail,
                                    password
                                );

                                var emailLog = new EmailServiceLog
                                {
                                    FromEmail = applicant.School.Email ?? "noreply@edship.in",
                                    Role = "Parent",
                                    ToEmail = parentEmail,
                                    Description = emailResult.message,
                                    IsFail = !emailResult.success,
                                    IsSent = emailResult.success,
                                    SendAt = DateTime.Now
                                };
                                _context.EmailServiceLogs.Add(emailLog);
                                await _context.SaveChangesAsync();
                            }
                        }
                    }
                    else
                    {
                        var existingRelation = await _context.ParentStudents
                            .FirstOrDefaultAsync(ps => ps.ParentId == existingParent.Id && ps.StudentId == createdStudent.StudentId);

                        if (existingRelation == null)
                        {
                            var parentStudent = new ParentStudent
                            {
                                ParentId = existingParent.Id,
                                StudentId = createdStudent.StudentId
                            };
                            _context.ParentStudents.Add(parentStudent);

                            var loginSetting = new StudentParentLoginSetting
                            {
                                StudentId = createdStudent.StudentId,
                                SendLoginCredentials = true,
                                NotifyBy = NotificationOption.Email,
                                CreatedAt = DateTime.Now
                            };
                            _context.StudentParentLoginSettings.Add(loginSetting);

                            await _context.SaveChangesAsync();

                            if (applicant.School != null)
                            {
                                var emailContent = new EmailRequest
                                {
                                    FromEmail = applicant.School.Email ?? "noreply@edship.in",
                                    FromName = applicant.School.SchoolName,
                                    Subject = $"New Student Added - {applicant.School.SchoolName}",
                                    Body = $@"
                                    <p>Dear Parent,</p>
                                    <p>A new student <strong>{createdStudent.FirstName} {createdStudent.LastName}</strong> has been added to your account.</p>
                                    <p>You can now access their information using your existing login credentials.</p>
                                    <p>Student Details:</p>
                                    <ul>
                                        <li>Name: {createdStudent.FirstName} {createdStudent.LastName}</li>
                                        <li>Admission Number: {createdStudent.AdmissionPrefix}{createdStudent.AdmissionNumber}</li>
                                        <li>Class: {createdStudent.Class?.Name ?? "N/A"}</li>
                                    </ul>
                                    <p>Best regards,<br>{applicant.School.SchoolName}</p>
                                    ",
                                    IsHtml = true,
                                    ToEmail = parentEmail
                                };

                                await _emailService.SendEmailAsync(emailContent);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var errorLog = new EmailServiceLog
                {
                    FromEmail = "System",
                    Role = "Parent",
                    ToEmail = applicant.FatherEmailAddress ?? applicant.MotherEmailAddress ?? "Unknown",
                    Description = $"Failed to create parent account or send credentials: {ex.Message}",
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(errorLog);
                await _context.SaveChangesAsync();
            }
        }

        return createdStudent;
    }

    public async Task<(bool success, string message)> SendStudentLoginCredentialsAsync(
        Student student,
        School school,
        string parentEmail,
        string password)
    {
        try
        {
            if (string.IsNullOrEmpty(school.Email))
                return (false, "School email not found.");

            if (string.IsNullOrEmpty(school.SchoolName))
                return (false, "School name not found.");

            if (string.IsNullOrEmpty(parentEmail))
                return (false, "Parent email not found.");

            var schoolCode = _configuration["Schoolcode:code"] ?? "SCH001";

            var emailContent = new EmailRequest
            {
                FromEmail = school.Email,
                FromName = school.SchoolName,
                Subject = $"Welcome to {school.SchoolName} - Login Details",
                Body = $"""
                    <p>Dear Parent,</p>
                    <p>Welcome to {school.SchoolName}.</p>
                    <p>Your child <strong>{student.FirstName} {student.LastName}</strong> has been successfully admitted.</p>
                    <p><strong>Login Details:</strong></p>
                    <p>School Code: {schoolCode}<br>Username: {parentEmail}<br>Password: {password}</p>
                    <p>Please keep this information secure and change your password after first login.</p>
                    <p>Best regards,<br>{school.SchoolName}</p>
                """,
                IsHtml = true,
                ToEmail = parentEmail
            };

            await _emailService.SendEmailAsync(emailContent);
            return (true, "Login credentials email sent successfully.");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetInterviewsByStatusAsync(ApplicationStatus status, int? schoolId = null)
    {
        return await BuildInterviewQuery(schoolId)
            .Where(i => i.Applicant.ApplicationStatus == status)
            .OrderByDescending(i => i.InterviewDateTime)
            .Select(i => MapToDTO(i))
            .ToListAsync();
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetScheduledInterviewsAsync(int? schoolId = null)
    {
        return await GetInterviewsByStatusAsync(ApplicationStatus.Scheduled, schoolId);
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetPassedInterviewsAsync(int? schoolId = null)
    {
        return await GetInterviewsByStatusAsync(ApplicationStatus.Pass, schoolId);
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetRejectedInterviewsAsync(int? schoolId = null)
    {
        return await GetInterviewsByStatusAsync(ApplicationStatus.Rejected, schoolId);
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetFailedInterviewsAsync(int? schoolId = null)
    {
        return await GetInterviewsByStatusAsync(ApplicationStatus.Failed, schoolId);
    }

    public async Task<Interview?> RescheduleInterviewAsync(int interviewId, DateTime newDateTime, string? newPanel = null)
    {
        var interview = await _context.Interviews
            .Include(i => i.Applicant)
            .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

        if (interview == null)
            return null;

        var applicant = interview.Applicant;

        if (applicant.ApplicationStatus != ApplicationStatus.Scheduled)
        {
            throw new InvalidOperationException(
                $"Cannot reschedule interview. Current status is '{applicant.ApplicationStatus}'. " +
                "Only interviews in 'Scheduled' status can be rescheduled."
            );
        }

        if (interview.InterviewDateTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                $"Cannot reschedule interview. The interview was scheduled for {interview.InterviewDateTime:dd-MM-yyyy HH:mm}, which has already passed. " +
                "Rescheduling is only allowed before the scheduled date."
            );
        }

        if (newDateTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                "New interview date and time must be in the future."
            );
        }

        interview.InterviewDateTime = newDateTime;

        if (!string.IsNullOrWhiteSpace(newPanel))
            interview.Panel = newPanel;

        _context.Interviews.Update(interview);
        await _context.SaveChangesAsync();

        return interview;
    }

    public async Task<bool> MarkInterviewAttendanceAsync(int interviewId, bool isPresent)
    {
        var interview = await _context.Interviews
            .Include(i => i.Applicant)
            .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

        if (interview == null)
            return false;

        if (interview.Applicant.ApplicationStatus != ApplicationStatus.Scheduled)
        {
            throw new InvalidOperationException(
                $"Cannot mark attendance. Interview status is '{interview.Applicant.ApplicationStatus}'. " +
                "Attendance can only be marked for 'Scheduled' interviews."
            );
        }

        if (interview.InterviewDateTime.Date > DateTime.Now.Date)
        {
            throw new InvalidOperationException(
                $"Cannot mark attendance before interview date ({interview.InterviewDateTime:dd-MM-yyyy})."
            );
        }

        interview.IsPresent = isPresent;
        _context.Interviews.Update(interview);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> BulkMarkAttendanceAsync(List<MarkInterviewAttendanceDTO> attendances)
    {
        if (attendances == null || !attendances.Any())
            return false;

        var interviewIds = attendances.Select(a => a.InterviewId).ToList();

        var interviews = await _context.Interviews
            .Include(i => i.Applicant)
            .Where(i => interviewIds.Contains(i.InterviewId))
            .ToListAsync();

        foreach (var attendance in attendances)
        {
            var interview = interviews.FirstOrDefault(i => i.InterviewId == attendance.InterviewId);
            if (interview == null)
                continue;

            if (interview.Applicant.ApplicationStatus != ApplicationStatus.Scheduled)
                continue;

            if (interview.InterviewDateTime > DateTime.Now)
                continue;

            interview.IsPresent = attendance.IsPresent;
        }

        _context.Interviews.UpdateRange(interviews);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetPresentInterviewsAsync(int? schoolId = null)
    {
        return await BuildInterviewQuery(schoolId)
            .Where(i => i.IsPresent == true && i.Applicant.ApplicationStatus == ApplicationStatus.Scheduled)
            .OrderByDescending(i => i.InterviewDateTime)
            .Select(i => MapToDTO(i))
            .ToListAsync();
    }

    public async Task<IEnumerable<InterviewGetDTO>> GetAbsentInterviewsAsync(int? schoolId = null)
    {
        return await BuildInterviewQuery(schoolId)
            .Where(i => i.IsPresent == false && i.Applicant.ApplicationStatus == ApplicationStatus.Scheduled)
            .OrderByDescending(i => i.InterviewDateTime)
            .Select(i => MapToDTO(i))
            .ToListAsync();
    }

    private static InterviewGetDTO MapToDTO(Interview i)
    {
        return new InterviewGetDTO
        {
            InterviewId = i.InterviewId,
            ApplicantId = i.ApplicantId,
            InterviewDateTime = i.InterviewDateTime,
            Panel = i.Panel,
            Score = i.Score,
            IsPresent = i.IsPresent,
            ApplicationStatus = i.Applicant.ApplicationStatus,
            ApplicationStatusName = i.Applicant.ApplicationStatus.ToString(),
            Applicant = i.Applicant == null ? null : new ApplicantDetailsDTO
            {
                ApplicantId = i.Applicant.ApplicantId,
                FirstName = i.Applicant.FirstName,
                MiddleName = i.Applicant.MiddelName,
                LastName = i.Applicant.LastName,
                FullName = $"{i.Applicant.FirstName} {i.Applicant.MiddelName} {i.Applicant.LastName}".Trim(),
                Email = i.Applicant.Email,
                Mobile = i.Applicant.Mobile,
                DOB = i.Applicant.DOB,
                Gender = i.Applicant.Gender.ToString(),
                ClassName = i.Applicant.Class?.Name,
                SchoolName = i.Applicant.School?.SchoolName,
                AcademicYear = i.Applicant.AcademicYear != null
                    ? $"{i.Applicant.AcademicYear.StartDate:dd-MM-yyyy} - {i.Applicant.AcademicYear.EndDate:dd-MM-yyyy}"
                    : null,
                ApplicationStatus = i.Applicant.ApplicationStatus.ToString(),
                ApplicationFeePaymentStatus = i.Applicant.ApplicationFeePaymentStatus,
                AdmissionFeePaymentStatus = i.Applicant.AdmissionFeePaymentStatus,
                RejectionReason = i.Applicant.RejectionReason
            }
        };
    }

    public async Task<(bool success, string message)> SendAdmissionPaymentLinkAsync(
     Applicants applicant,
     School school,
     int interviewId,
     string paymentPageUrl)
    {
        try
        {
            if (string.IsNullOrEmpty(school.Email))
                return (false, "School email not found.");

            if (string.IsNullOrEmpty(school.SchoolName))
                return (false, "School name not found.");

            var admissionFee = _configuration.GetValue<decimal>("AppSettings:AdmissionFeeAmount", 50000);
            var paymentLink = $"{paymentPageUrl}?applicantId={applicant.ApplicantId}&interviewId={interviewId}";

            return await SendToMultipleAsync(
                school,
                applicant,
                to => new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = $"Admission Fee Payment - {school.SchoolName}",
                    Body = $@"
                <p>Dear Parent,</p>

                <p>Greetings from <strong>{school.SchoolName}</strong>!</p>

                <p>We are delighted to inform you that your child’s admission process is almost complete.</p>

                <p>To officially add your child to the school register, please complete the fee payment using the link below:</p>

                <p style='text-align: center; margin: 30px;'>
                    <a href='{paymentLink}'
                       style='background: #28a745; color: white; padding: 15px 30px;
                              text-decoration: none; border-radius: 5px; font-weight: bold;'>
                        CLICK HERE TO PAY ADMISSION FEE
                    </a>
                </p>

                <p>Once the payment is successfully completed:</p>
                <ul>
                    <li>Your child will be officially enrolled in our school register.</li>
                    <li>Login credentials and access details to the school portal will be shared with you immediately.</li>
                </ul>

                <p><strong>Applicant ID:</strong> {applicant.ApplicantId}</p>
                <p><strong>Admission Fee:</strong> ?{admissionFee:N0}</p>

                <p>If you have any questions or need assistance, feel free to contact us at 
                   <strong>{school.MobileNumber ?? "N/A"}</strong>. We’re happy to help!</p>

                <p>Thank you for choosing <strong>{school.SchoolName}</strong>.</p>

                <p>We look forward to welcoming your child to our school community.</p>

                <p>Warm regards,<br>
                <strong>{school.SchoolName} / Admission Team</strong></p>

                <p style='margin-top:16px;font-size:12px;color:#6c757d;'>
                    Powered By Edship Techologies Private Limited
                </p>
            ",
                    IsHtml = true,
                    ToEmail = to
                });
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool success, string message)> SendInterviewScheduledEmailAsync(
        Applicants applicant,
        School school,
        Interview interview)
    {
        try
        {
            if (string.IsNullOrEmpty(school.Email))
                return (false, "School email not found.");

            if (string.IsNullOrEmpty(school.SchoolName))
                return (false, "School name not found.");

            return await SendToMultipleAsync(
                school,
                applicant,
                to => new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = $"Interview Scheduled - {school.SchoolName}",
                    Body = $@"
                <p>Dear {applicant.FirstName} {applicant.LastName},</p>
                <p>Your interview has been scheduled at <strong>{school.SchoolName}</strong>.</p>
                <p><strong>Date & Time:</strong> {interview.InterviewDateTime:dddd, MMMM dd, yyyy} at {interview.InterviewDateTime:hh:mm tt}</p>
                <p><strong>Interview Panel:</strong> {interview.Panel ?? "Will be notified"}</p>
                <p><strong>Applicant ID:</strong> {applicant.ApplicantId}</p>
                <p><strong>Class Applied:</strong> {applicant.Class?.Name ?? "N/A"}</p>
                <p><strong>Important Instructions:</strong></p>
                <ul>
                    <li>Please arrive 15 minutes before the scheduled time</li>
                    <li>Bring a valid ID proof</li>
                    <li>Carry all required documents</li>
                </ul>
                <p>For any queries, contact: {school.MobileNumber ?? "N/A"}</p>
                <p>Best wishes for your interview!</p>
                <p>Regards,<br><strong>{school.SchoolName}</strong></p>
            ",
                    IsHtml = true,
                    ToEmail = to
                });
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool success, string message)> SendInterviewRescheduledEmailAsync(
        Applicants applicant,
        School school,
        Interview interview,
        DateTime oldDateTime)
    {
        try
        {
            if (string.IsNullOrEmpty(school.Email))
                return (false, "School email not found.");

            if (string.IsNullOrEmpty(school.SchoolName))
                return (false, "School name not found.");

            return await SendToMultipleAsync(
                school,
                applicant,
                to => new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = $"Interview Rescheduled - {school.SchoolName}",
                    Body = $@"
                <p>Dear {applicant.FirstName} {applicant.LastName},</p>
                <p>Your interview at <strong>{school.SchoolName}</strong> has been rescheduled.</p>
                <p><strong>Previous Schedule:</strong></p>
                <p style='text-decoration: line-through;'>Date & Time: {oldDateTime:dddd, MMMM dd, yyyy} at {oldDateTime:hh:mm tt}</p>
                <p><strong>New Schedule:</strong></p>
                <p><strong>Date & Time:</strong> {interview.InterviewDateTime:dddd, MMMM dd, yyyy} at {interview.InterviewDateTime:hh:mm tt}</p>
                <p><strong>Interview Panel:</strong> {interview.Panel ?? "Will be notified"}</p>
                <p><strong>Applicant ID:</strong> {applicant.ApplicantId}</p>
                <p><strong>Important Instructions:</strong></p>
                <ul>
                    <li>Please arrive 15 minutes before the new scheduled time</li>
                    <li>Bring a valid ID proof</li>
                    <li>Carry all required documents</li>
                </ul>
                <p>We apologize for any inconvenience caused.</p>
                <p>For any queries, contact: {school.MobileNumber ?? "N/A"}</p>
                <p>Best wishes for your interview!</p>
                <p>Regards,<br><strong>{school.SchoolName}</strong></p>
            ",
                    IsHtml = true,
                    ToEmail = to
                });
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<ConvertApplicantToStudentResponseDTO> ConvertApplicantToStudentAsync(ConvertApplicantToStudentDTO dto)
    {
        try
        {
            var applicant = await _context.Applicants
                .Include(a => a.Class)
                .Include(a => a.AcademicYear)
                .Include(a => a.School)
                .FirstOrDefaultAsync(a => a.ApplicantId == dto.ApplicantId && !a.IsDeleted);

            if (applicant == null)
            {
                return new ConvertApplicantToStudentResponseDTO
                {
                    Success = false,
                    Message = "Applicant not found."
                };
            }

            if (string.IsNullOrWhiteSpace(applicant.AdmissionFeePaymentId) ||
                !string.Equals(applicant.AdmissionFeePaymentStatus, "Captured", StringComparison.OrdinalIgnoreCase))
            {
                return new ConvertApplicantToStudentResponseDTO
                {
                    Success = false,
                    Message = "Applicant has not paid the admission fee yet."
                };
            }

            var existingStudent = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(s =>
                    s.FirstName == applicant.FirstName &&
                    s.LastName == applicant.LastName &&
                    s.dob == DateOnly.FromDateTime(applicant.DOB.ToDateTime(TimeOnly.MinValue)) &&
                    s.SchoolId == applicant.SchoolId &&
                    s.AadhaarCardNumber == applicant.AadhaarCardNumber);

            if (existingStudent != null)
            {
                return new ConvertApplicantToStudentResponseDTO
                {
                    Success = false,
                    Message = "Applicant has already been converted to student.",
                    Student = new StudentDetailsDTO
                    {
                        StudentId = existingStudent.StudentId,
                        StudentName = $"{existingStudent.FirstName} {existingStudent.LastName}",
                        AdmissionNumber = $"{existingStudent.AdmissionPrefix}{existingStudent.AdmissionNumber}",
                        StudentCode = $"{existingStudent.StudentCodePrefix}{existingStudent.StudentCodeNumber}",
                        ClassName = existingStudent.Class?.Name,
                        AcademicYear = existingStudent.AcademicYear != null
                            ? $"{existingStudent.AcademicYear.StartDate:dd-MM-yyyy} - {existingStudent.AcademicYear.EndDate:dd-MM-yyyy}"
                            : null
                    }
                };
            }

            var student = new Student
            {
                FirstName = applicant.FirstName,
                MiddelName = applicant.MiddelName,
                LastName = applicant.LastName,
                dob = DateOnly.FromDateTime(applicant.DOB.ToDateTime(TimeOnly.MinValue)),
                Gender = applicant.Gender,
                AdmissionDate = applicant.AdmissionDate,
                AadhaarCardNumber = applicant.AadhaarCardNumber,
                Address = applicant.Address,
                PinCode = applicant.PinCode,
                Mobile = applicant.Mobile,
                AlternateMobile = applicant.AlternateMobile,
                Email = applicant.Email,
                BloodType = applicant.BloodType,
                ProfileImageName = applicant.PassportSizePhotoName,
                BirthCertificate = applicant.BirthCertificate,
                TransferCerificate = applicant.TransferCerificate,
                Marklist = applicant.Marklist,
                ClassId = applicant.ClassId,
                AcademicYearId = applicant.AcademicYearId,
                SchoolId = applicant.SchoolId,
                nationalityId = applicant.NationalityId,
                ReligionId = applicant.ReligionId,
                casteId = applicant.CasteId,
                mothertongueId = applicant.MotherTongueId,
                category = applicant.Category,
                PreviousSchoolName = applicant.PreviousSchoolName,
                BoardPreviousSchool = applicant.BoardPreviousSchool,
                PreviousSchoolAddress = applicant.PreviousSchoolAddress,
                lastclassattende = applicant.LastClassAttended,
                reasonforleaving = applicant.ReasonForLeaving,
                IsBusFacilityEnabled = applicant.IsBusFacilityEnabled,
                RequestedPickupPoint = applicant.RequestedPickupPoint,
                City = applicant.City,
                transfercertificateno = applicant.TransferCertificateNumber,
                IsDeleted = false
            };

            var createdStudent = await _studentInterface.CreateStudentsAsync(student);

            if (createdStudent == null)
            {
                return new ConvertApplicantToStudentResponseDTO
                {
                    Success = false,
                    Message = "Failed to create student record."
                };
            }

            bool parentAccountCreated = false;
            string? parentEmail = null;
            ParentAccountDetailsDTO? parentAccountDetails = null;

            try
            {
                parentEmail = !string.IsNullOrWhiteSpace(applicant.FatherEmailAddress) && applicant.FatherEmailAddress != "N/A"
                    ? applicant.FatherEmailAddress
                    : !string.IsNullOrWhiteSpace(applicant.MotherEmailAddress) && applicant.MotherEmailAddress != "N/A"
                        ? applicant.MotherEmailAddress
                        : null;

                string parentName = !string.IsNullOrWhiteSpace(applicant.FatherName) && applicant.FatherName != "N/A"
                    ? applicant.FatherName
                    : !string.IsNullOrWhiteSpace(applicant.MotherName) && applicant.MotherName != "N/A"
                        ? applicant.MotherName
                        : null;

                string parentMobile = !string.IsNullOrWhiteSpace(applicant.FatherMobileNumber) && applicant.FatherMobileNumber != "N/A"
                    ? applicant.FatherMobileNumber
                    : !string.IsNullOrWhiteSpace(applicant.MotherMobileNumber) && applicant.MotherMobileNumber != "N/A"
                        ? applicant.MotherMobileNumber
                        : null;

                if (!string.IsNullOrWhiteSpace(parentEmail) && !string.IsNullOrWhiteSpace(parentName))
                {
                    var existingParent = await _userManager.FindByEmailAsync(parentEmail);

                    if (existingParent == null)
                    {
                        var password = PasswordGenerator.GeneratePassword();

                        var parent = new Parent
                        {
                            Email = parentEmail,
                            UserName = parentEmail,
                            FirstName = parentName.Split(' ').FirstOrDefault() ?? parentName,
                            LastName = parentName.Split(' ').Skip(1).FirstOrDefault() ?? "",
                            PhoneNumber = parentMobile,
                            EmailConfirmed = true,
                            isParentLoginRequired = true
                        };

                        var result = await _userManager.CreateAsync(parent, password);

                        if (result.Succeeded)
                        {
                            await _userManager.AddToRoleAsync(parent, "Parent");

                            var parentStudent = new ParentStudent
                            {
                                ParentId = parent.Id,
                                StudentId = createdStudent.StudentId
                            };
                            _context.ParentStudents.Add(parentStudent);

                            var loginSetting = new StudentParentLoginSetting
                            {
                                StudentId = createdStudent.StudentId,
                                SendLoginCredentials = true,
                                NotifyBy = NotificationOption.Email,
                                CreatedAt = DateTime.Now
                            };
                            _context.StudentParentLoginSettings.Add(loginSetting);

                            await _context.SaveChangesAsync();
                            parentAccountCreated = true;

                            string credentialsStatus = "No welcome email sent";
                            if (applicant.School != null)
                            {
                                var emailResult = await SendStudentLoginCredentialsAsync(
                                    createdStudent,
                                    applicant.School,
                                    parentEmail,
                                    password
                                );

                                credentialsStatus = emailResult.success
                                    ? "Welcome email with credentials sent successfully"
                                    : $"Failed to send welcome email: {emailResult.message}";

                                var emailLog = new EmailServiceLog
                                {
                                    FromEmail = applicant.School.Email ?? "noreply@edship.in",
                                    Role = "Parent",
                                    ToEmail = parentEmail,
                                    Description = credentialsStatus,
                                    IsFail = !emailResult.success,
                                    IsSent = emailResult.success,
                                    SendAt = DateTime.Now
                                };
                                _context.EmailServiceLogs.Add(emailLog);
                                await _context.SaveChangesAsync();
                            }
                            else
                            {
                                credentialsStatus = "No school information available for sending welcome email";
                            }

                            parentAccountDetails = new ParentAccountDetailsDTO
                            {
                                ParentId = parent.Id,
                                ParentName = $"{parent.FirstName} {parent.LastName}",
                                ParentEmail = parent.Email,
                                ParentMobile = parent.PhoneNumber,
                                IsNewAccount = true,
                                RelationshipCreated = true,
                                AccountStatus = $"Created and linked to student successfully. {credentialsStatus}"
                            };
                        }
                        else
                        {
                            parentAccountDetails = new ParentAccountDetailsDTO
                            {
                                ParentId = "",
                                ParentName = parentName,
                                ParentEmail = parentEmail,
                                ParentMobile = parentMobile,
                                IsNewAccount = false,
                                RelationshipCreated = false,
                                AccountStatus = $"Failed to create account: {string.Join(", ", result.Errors.Select(e => e.Description))}"
                            };
                        }
                    }
                    else
                    {
                        var existingRelation = await _context.ParentStudents
                            .FirstOrDefaultAsync(ps => ps.ParentId == existingParent.Id && ps.StudentId == createdStudent.StudentId);

                        if (existingRelation == null)
                        {
                            var parentStudent = new ParentStudent
                            {
                                ParentId = existingParent.Id,
                                StudentId = createdStudent.StudentId
                            };
                            _context.ParentStudents.Add(parentStudent);

                            var loginSetting = new StudentParentLoginSetting
                            {
                                StudentId = createdStudent.StudentId,
                                SendLoginCredentials = true,
                                NotifyBy = NotificationOption.Email,
                                CreatedAt = DateTime.Now
                            };
                            _context.StudentParentLoginSettings.Add(loginSetting);

                            await _context.SaveChangesAsync();
                            parentAccountCreated = true;

                            string notificationStatus = "No notification sent";
                            if (applicant.School != null)
                            {
                                try
                                {
                                    var emailContent = new EmailRequest
                                    {
                                        FromEmail = applicant.School.Email ?? "noreply@edship.in",
                                        FromName = applicant.School.SchoolName,
                                        Subject = $"New Student Added to Your Account - {applicant.School.SchoolName}",
                                        Body = $@"
                                        <!DOCTYPE html>
                                        <html>
                                        <head>
                                            <meta charset=""UTF-8"">
                                            <style>
                                                body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                                                .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                                                .header {{ background: #007bff; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
                                                .content {{ background: #f9f9f9; padding: 20px; border-radius: 0 0 8px 8px; }}
                                                .student-info {{ background: white; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #007bff; }}
                                                .footer {{ text-align: center; margin-top: 20px; color: #666; }}
                                            </style>
                                        </head>
                                        <body>
                                            <div class=""container"">
                                                <div class=""header"">
                                                    <h1>?? New Student Added!</h1>
                                                </div>
                                                
                                                <div class=""content"">
                                                    <p>Dear Parent,</p>
                                                    
                                                    <p>Great news! A new student has been successfully added to your existing account at <strong>{applicant.School.SchoolName}</strong>.</p>
                                                    
                                                    <div class=""student-info"">
                                                        <h3>New Student Details:</h3>
                                                        <p><strong>Name:</strong> {createdStudent.FirstName} {createdStudent.LastName}</p>
                                                        <p><strong>Admission Number:</strong> {createdStudent.AdmissionPrefix}{createdStudent.AdmissionNumber}</p>
                                                        <p><strong>Student Code:</strong> {createdStudent.StudentCodePrefix}{createdStudent.StudentCodeNumber}</p>
                                                        <p><strong>Class:</strong> {createdStudent.Class?.Name ?? "N/A"}</p>
                                                        <p><strong>Academic Year:</strong> {(createdStudent.AcademicYear != null ? $"{createdStudent.AcademicYear.StartDate:dd-MM-yyyy} - {createdStudent.AcademicYear.EndDate:dd-MM-yyyy}" : "N/A")}</p>
                                                    </div>
                                                    
                                                    <h3>?? Access Information:</h3>
                                                    <p>You can now access this student's information using your existing login credentials on:</p>
                                                    <ul>
                                                        <li>?? <strong>NORA Connect Mobile App</strong></li>
                                                        <li>?? <strong>School Web Portal</strong></li>
                                                    </ul>
                                                    
                                                    <p>If you have any questions or need assistance, please contact us at:</p>
                                                    <p>?? <strong>{applicant.School.MobileNumber ?? "Contact School"}</strong><br>
                                                       ?? <strong>{applicant.School.Email}</strong></p>
                                                </div>
                                                
                                                <div class=""footer"">
                                                    <p>Welcome to the {applicant.School.SchoolName} family!</p>
                                                    <p>Best regards,<br><strong>{applicant.School.SchoolName} Team</strong></p>
                                                </div>
                                            </div>
                                        </body>
                                        </html>
                                    ",
                                        IsHtml = true,
                                        ToEmail = parentEmail
                                    };

                                    await _emailService.SendEmailAsync(emailContent);
                                    notificationStatus = "New student notification sent successfully";

                                    var notificationLog = new EmailServiceLog
                                    {
                                        FromEmail = applicant.School.Email ?? "noreply@edship.in",
                                        Role = "Parent",
                                        ToEmail = parentEmail,
                                        Description = notificationStatus,
                                        IsFail = false,
                                        IsSent = true,
                                        SendAt = DateTime.Now
                                    };
                                    _context.EmailServiceLogs.Add(notificationLog);
                                    await _context.SaveChangesAsync();
                                }
                                catch (Exception emailEx)
                                {
                                    notificationStatus = $"Failed to send notification: {emailEx.Message}";
                                }
                            }
                            else
                            {
                                notificationStatus = "No school information available for sending notification";
                            }

                            parentAccountDetails = new ParentAccountDetailsDTO
                            {
                                ParentId = existingParent.Id,
                                ParentName = $"{existingParent.FirstName} {existingParent.LastName}",
                                ParentEmail = existingParent.Email,
                                ParentMobile = existingParent.PhoneNumber,
                                IsNewAccount = false,
                                RelationshipCreated = true,
                                AccountStatus = $"Existing parent account linked to new student successfully. {notificationStatus}"
                            };
                        }
                        else
                        {
                            parentAccountDetails = new ParentAccountDetailsDTO
                            {
                                ParentId = existingParent.Id,
                                ParentName = $"{existingParent.FirstName} {existingParent.LastName}",
                                ParentEmail = existingParent.Email,
                                ParentMobile = existingParent.PhoneNumber,
                                IsNewAccount = false,
                                RelationshipCreated = false,
                                AccountStatus = "Parent-student relationship already exists"
                            };
                        }
                    }
                }
                else
                {
                    parentAccountDetails = new ParentAccountDetailsDTO
                    {
                        ParentId = "",
                        ParentName = parentName ?? "N/A",
                        ParentEmail = parentEmail ?? "N/A",
                        ParentMobile = parentMobile ?? "N/A",
                        IsNewAccount = false,
                        RelationshipCreated = false,
                        AccountStatus = "Cannot create parent account: Missing parent email or name information"
                    };
                }
            }
            catch (Exception ex)
            {
                var errorLog = new EmailServiceLog
                {
                    FromEmail = "System",
                    Role = "Parent",
                    ToEmail = parentEmail ?? "Unknown",
                    Description = $"Failed to create parent account or send welcome email for student {createdStudent.FirstName} {createdStudent.LastName}: {ex.Message}",
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(errorLog);
                await _context.SaveChangesAsync();

                parentAccountDetails = new ParentAccountDetailsDTO
                {
                    ParentId = "",
                    ParentName = "Error",
                    ParentEmail = parentEmail ?? "N/A",
                    ParentMobile = "N/A",
                    IsNewAccount = false,
                    RelationshipCreated = false,
                    AccountStatus = $"Error occurred: {ex.Message}"
                };
            }

            return new ConvertApplicantToStudentResponseDTO
            {
                Success = true,
                Message = "Applicant successfully converted to student with parent account and welcome email processed.",
                Student = new StudentDetailsDTO
                {
                    StudentId = createdStudent.StudentId,
                    StudentName = $"{createdStudent.FirstName} {createdStudent.LastName}",
                    AdmissionNumber = $"{createdStudent.AdmissionPrefix}{createdStudent.AdmissionNumber}",
                    StudentCode = $"{createdStudent.StudentCodePrefix}{createdStudent.StudentCodeNumber}",
                    ClassName = createdStudent.Class?.Name,
                    AcademicYear = createdStudent.AcademicYear != null
                        ? $"{createdStudent.AcademicYear.StartDate:dd-MM-yyyy} - {createdStudent.AcademicYear.EndDate:dd-MM-yyyy}"
                        : null
                },
                ParentAccountCreated = parentAccountCreated,
                ParentEmail = parentEmail,
                ParentAccountDetails = parentAccountDetails
            };
        }
        catch (Exception ex)
        {
            return new ConvertApplicantToStudentResponseDTO
            {
                Success = false,
                Message = $"Error converting applicant to student: {ex.Message}"
            };
        }
    }

    public async Task<SendCredentialsResponseDTO> SendStudentCredentialsAsync(SendCredentialsDTO dto)
    {
        try
        {
            var student = await _context.Students
                .Include(s => s.School)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .FirstOrDefaultAsync(s => s.StudentId == dto.StudentId && !s.IsDeleted);

            if (student == null)
            {
                return new SendCredentialsResponseDTO
                {
                    Success = false,
                    Message = "Student not found."
                };
            }

            var parentStudent = await _context.ParentStudents
                .Include(ps => ps.Parent)
                .FirstOrDefaultAsync(ps => ps.StudentId == dto.StudentId);

            if (parentStudent?.Parent == null)
            {
                return new SendCredentialsResponseDTO
                {
                    Success = false,
                    Message = "Parent account not found for this student."
                };
            }

            var parent = parentStudent.Parent;
            var parentEmail = dto.ParentEmail ?? parent.Email;

            if (string.IsNullOrWhiteSpace(parentEmail))
            {
                return new SendCredentialsResponseDTO
                {
                    Success = false,
                    Message = "Parent email not available."
                };
            }

            if (student.School == null)
            {
                return new SendCredentialsResponseDTO
                {
                    Success = false,
                    Message = "School information not found."
                };
            }

            var password = PasswordGenerator.GeneratePassword();

            var token = await _userManager.GeneratePasswordResetTokenAsync(parent);
            var result = await _userManager.ResetPasswordAsync(parent, token, password);

            if (!result.Succeeded)
            {
                return new SendCredentialsResponseDTO
                {
                    Success = false,
                    Message = $"Failed to update parent password: {string.Join(", ", result.Errors.Select(e => e.Description))}"
                };
            }

            var emailResult = await _studentHelper.SendWelcomeEmailAsync(
                student,
                student.School,
                parent,
                password);

            if (!emailResult.success)
            {
                return new SendCredentialsResponseDTO
                {
                    Success = false,
                    Message = $"Password updated but failed to send welcome email: {emailResult.message}"
                };
            }

            var emailLog = new EmailServiceLog
            {
                FromEmail = student.School.Email ?? "noreply@edship.in",
                Role = "Parent",
                ToEmail = parentEmail,
                Description = "Welcome email with login credentials sent successfully using StudentHelper service",
                IsFail = false,
                IsSent = true,
                SendAt = DateTime.Now
            };
            _context.EmailServiceLogs.Add(emailLog);
            await _context.SaveChangesAsync();

            return new SendCredentialsResponseDTO
            {
                Success = true,
                Message = "Professional welcome email with login credentials sent successfully.",
                EmailSentTo = parentEmail,
                IsNewPassword = true
            };
        }
        catch (Exception ex)
        {
            try
            {
                var errorLog = new EmailServiceLog
                {
                    FromEmail = "System",
                    Role = "Parent",
                    ToEmail = dto.ParentEmail ?? "Unknown",
                    Description = $"Failed to send welcome email with credentials using StudentHelper: {ex.Message}",
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(errorLog);
                await _context.SaveChangesAsync();
            }
            catch
            {
            }

            return new SendCredentialsResponseDTO
            {
                Success = false,
                Message = $"Error sending credentials: {ex.Message}"
            };
        }
    }

    public async Task<(bool success, string message)> SendPaymentConfirmationEmailAsync(
        Applicants applicant,
        School school,
        decimal amount,
        string paymentId,
        string orderId)
    {
        try
        {
            if (string.IsNullOrEmpty(school.Email))
                return (false, "School email not found.");

            if (string.IsNullOrEmpty(school.SchoolName))
                return (false, "School name not found.");

            if (string.IsNullOrEmpty(applicant.Email))
                return (false, "Applicant email not found.");

            var emailContent = new EmailRequest
            {
                FromEmail = school.Email,
                FromName = school.SchoolName,
                Subject = $"Payment Confirmation - {school.SchoolName}",
                Body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset=""UTF-8"">
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: #28a745; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
                        .content {{ background: #f9f9f9; padding: 20px; border-radius: 0 0 8px 8px; }}
                        .success-icon {{ font-size: 48px; color: #28a745; text-align: center; margin-bottom: 20px; }}
                        .payment-details {{ background: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
                        .footer {{ text-align: center; margin-top: 20px; color: #666; }}
                    </style>
                </head>
                <body>
                    <div class=""container"">
                        <div class=""header"">
                            <h1>?? Payment Successful!</h1>
                        </div>
                        
                        <div class=""content"">
                            <div class=""success-icon"">?</div>
                            
                            <p>Dear <strong>{applicant.FirstName} {applicant.LastName}</strong>,</p>
                            
                            <p>Congratulations! Your admission fee payment has been successfully processed for <strong>{school.SchoolName}</strong>.</p>
                            
                            <div class=""payment-details"">
                                <h3>Payment Details:</h3>
                                <p><strong>Amount Paid:</strong> ?{amount:N2}</p>
                                <p><strong>Payment ID:</strong> {paymentId}</p>
                                <p><strong>Order ID:</strong> {orderId}</p>
                                <p><strong>Payment Date:</strong> {DateTime.Now:dd MMMM yyyy, hh:mm tt}</p>
                                <p><strong>Status:</strong> <span style=""color: #28a745; font-weight: bold;"">PAID</span></p>
                            </div>
                            
                            <h3>What's Next?</h3>
                            <ul>
                                <li>Your admission process is now complete</li>
                                <li>You will receive login credentials for the school portal within 24 hours</li>
                                <li>The admission team will contact you for further orientation details</li>
                                <li>Keep this email as proof of payment</li>
                            </ul>
                            
                            <p>If you have any questions or need assistance, please contact us at:</p>
                            <p>?? <strong>{school.MobileNumber ?? "Contact School"}</strong><br>
                               ?? <strong>{school.Email}</strong></p>
                            
                            <p>Welcome to the <strong>{school.SchoolName}</strong> family!</p>
                        </div>
                        
                        <div class=""footer"">
                            <p>Warm regards,<br>
                            <strong>{school.SchoolName} Admission Team</strong></p>
                            <p style=""font-size: 12px;"">This is an automated email. Please do not reply.</p>
                        </div>
                    </div>
                </body>
                </html>
            ",
                IsHtml = true,
                ToEmail = applicant.Email
            };

            await _emailService.SendEmailAsync(emailContent);
            return (true, "Payment confirmation email sent successfully.");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}