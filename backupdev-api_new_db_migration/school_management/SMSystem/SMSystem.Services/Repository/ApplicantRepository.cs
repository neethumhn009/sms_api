using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ApplicantDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Services.Repository
{
    public class ApplicantRepository : ApplicantInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string NotAvailableValue = "N/A";

        public ApplicantRepository(
            ApplicationDbContext context,
            IFileService fileService,
            EmailService emailService,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _fileService = fileService;
            _emailService = emailService;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Applicants> CreateApplicantAsync(Applicants applicant, IEnumerable<int> siblingStudentIds)
        {
            if (applicant == null) throw new ArgumentNullException(nameof(applicant));

            _context.Applicants.Add(applicant);
            await _context.SaveChangesAsync(); // so applicant.ApplicantId is populated

            // Add siblings records if provided
            if (siblingStudentIds != null)
            {
                foreach (var sid in siblingStudentIds)
                {
                    var sib = new ApplicantSiblings
                    {
                        ApplicantId = applicant.ApplicantId,
                        StudentId = sid
                    };
                    _context.ApplicantSiblings.Add(sib);
                }
                await _context.SaveChangesAsync();
            }

            return applicant;
        }

        public async Task<bool> UpdateApplicantStatusAsync(int applicantId, ApplicationStatus status, string? rejectionReason = null)
        {
            var applicant = await _context.Applicants.FindAsync(applicantId);
            if (applicant == null)
                return false;

            // Prevent moving from Pending directly to Shortlisted
            if (applicant.ApplicationStatus == ApplicationStatus.Pending && status == ApplicationStatus.Shortlisted)
            {
                throw new InvalidOperationException(
                    "Cannot change status from 'Pending' directly to 'Shortlisted'. " +
                    "Application must be in 'Applied' status first (payment completed)."
                );
            }

            //  Store previous status before rejecting (for potential reverting)
            if (status == ApplicationStatus.Rejected && applicant.ApplicationStatus != ApplicationStatus.Rejected)
            {
                applicant.PreviousStatusBeforeRejection = applicant.ApplicationStatus;
            }

            // Prevent moving from Shortlisted back to Applied or Pending (but allow revert process)
            if (applicant.ApplicationStatus == ApplicationStatus.Shortlisted)
            {
                if (status == ApplicationStatus.Applied || status == ApplicationStatus.Pending)
                {
                    throw new InvalidOperationException(
                        "Cannot change status from 'Shortlisted' back to 'Applied' or 'Pending'. " +
                        "Use the revert functionality if this was a rejected application."
                    );
                }
            }

            //  Prevent direct status change from Rejected (must use revert process)
            if (applicant.ApplicationStatus == ApplicationStatus.Rejected && !applicant.IsReverted)
            {
                if (status != ApplicationStatus.Rejected)
                {
                    throw new InvalidOperationException(
                        "Cannot directly change status from 'Rejected'. Use the revert rejection API to properly revert with reason."
                    );
                }
            }

            // Validate rejection reason is provided when rejecting
            if (status == ApplicationStatus.Rejected)
            {
                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    throw new InvalidOperationException(
                        "Rejection reason is required when rejecting an applicant."
                    );
                }
                applicant.RejectionReason = rejectionReason;
            }

            applicant.ApplicationStatus = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RevertRejectionResponseDTO> RevertRejectedApplicantAsync(RevertRejectionDTO dto)
        {
            try
            {
                var applicant = await _context.Applicants
                    .Include(a => a.School)
                    .FirstOrDefaultAsync(a => a.ApplicantId == dto.ApplicantId && !a.IsDeleted);

                if (applicant == null)
                {
                    return new RevertRejectionResponseDTO
                    {
                        Success = false,
                        Message = "Applicant not found."
                    };
                }

                if (applicant.ApplicationStatus != ApplicationStatus.Rejected)
                {
                    return new RevertRejectionResponseDTO
                    {
                        Success = false,
                        Message = "Only rejected applicants can be reverted."
                    };
                }

                if (applicant.IsReverted)
                {
                    return new RevertRejectionResponseDTO
                    {
                        Success = false,
                        Message = "This applicant has already been reverted."
                    };
                }

                // Validate revert to status
                if (dto.RevertToStatus == ApplicationStatus.Rejected ||
                    dto.RevertToStatus == ApplicationStatus.Pass ||
                    dto.RevertToStatus == ApplicationStatus.Failed)
                {
                    return new RevertRejectionResponseDTO
                    {
                        Success = false,
                        Message = "Cannot revert to Rejected, Pass, or Failed status."
                    };
                }

                var previousStatus = applicant.ApplicationStatus;

                // ✅ Update applicant with reverting information
                applicant.ApplicationStatus = dto.RevertToStatus;
                applicant.RevertingReason = dto.RevertingReason;
                applicant.RevertedDate = DateTime.Now;
                applicant.IsReverted = true;

                _context.Applicants.Update(applicant);
                await _context.SaveChangesAsync();

                return new RevertRejectionResponseDTO
                {
                    Success = true,
                    Message = "Rejection successfully reverted.",
                    ApplicantId = applicant.ApplicantId,
                    ApplicantName = $"{applicant.FirstName} {applicant.LastName}",
                    PreviousStatus = previousStatus,
                    NewStatus = applicant.ApplicationStatus,
                    RevertingReason = dto.RevertingReason,
                    RevertedDate = applicant.RevertedDate.Value
                };
            }
            catch (Exception ex)
            {
                return new RevertRejectionResponseDTO
                {
                    Success = false,
                    Message = $"Error reverting rejection: {ex.Message}"
                };
            }
        }

        public async Task<IEnumerable<ApplicantGetDTO>> GetRevertedApplicantsAsync(int? schoolId = null)
        {
            var baseUrl = GetRequestBaseUrl();

            var query = _context.Applicants
                .Include(a => a.Class)
                .Include(a => a.School)
                .Include(a => a.AcademicYear)
                .Include(a => a.Stream)
                .Include(a => a.Nationality)
                .Include(a => a.Religion)
                .Include(a => a.Caste)
                .Include(a => a.MotherTongue)
                .Where(a => a.IsReverted && !a.IsDeleted);

            if (schoolId.HasValue)
            {
                query = query.Where(a => a.SchoolId == schoolId.Value);
            }

            var list = await query
                .OrderByDescending(a => a.RevertedDate)
                .ToListAsync();

            return list.Select(a => MapToDTO(a, baseUrl)).ToList();
        }

        public async Task<IEnumerable<ApplicantGetDTO>> GetAllApplicantsAsync(int? schoolId = null)
        {
            var baseUrl = GetRequestBaseUrl();

            var query = _context.Applicants
                .Include(a => a.Class)
                .Include(a => a.School)
                .Include(a => a.AcademicYear)
                .Include(a => a.Stream)
                .Include(a => a.Nationality)
                .Include(a => a.Religion)
                .Include(a => a.Caste)
                .Include(a => a.MotherTongue)
                .Include(a => a.ApplicantSiblings)
                .Where(a => !a.IsDeleted);

            if (schoolId.HasValue)
            {
                query = query.Where(a => a.SchoolId == schoolId.Value);
            }

            var list = await query
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            return list.Select(a => MapToDTO(a, baseUrl)).ToList();
        }

        public async Task<IEnumerable<ApplicantGetDTO>> GetShortlistedApplicantsAsync(int? schoolId = null)
        {
            var baseUrl = GetRequestBaseUrl();

            var query = _context.Applicants
                .Include(a => a.Class)
                .Include(a => a.School)
                .Include(a => a.AcademicYear)
                .Include(a => a.Stream)
                .Include(a => a.Nationality)
                .Include(a => a.Religion)
                .Include(a => a.Caste)
                .Include(a => a.MotherTongue)
                .Where(a => a.ApplicationStatus == ApplicationStatus.Shortlisted && !a.IsDeleted);

            if (schoolId.HasValue)
            {
                query = query.Where(a => a.SchoolId == schoolId.Value);
            }

            var list = await query
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            return list.Select(a => MapToDTO(a, baseUrl)).ToList();
        }

        public async Task<IEnumerable<ApplicantGetDTO>> GetRejectedApplicantsAsync(int? schoolId = null)
        {
            var baseUrl = GetRequestBaseUrl();

            var query = _context.Applicants
                .Include(a => a.Class)
                .Include(a => a.School)
                .Include(a => a.AcademicYear)
                .Include(a => a.Stream)
                .Include(a => a.Nationality)
                .Include(a => a.Religion)
                .Include(a => a.Caste)
                .Include(a => a.MotherTongue)
                .Where(a => a.ApplicationStatus == ApplicationStatus.Rejected && !a.IsDeleted);

            if (schoolId.HasValue)
            {
                query = query.Where(a => a.SchoolId == schoolId.Value);
            }

            var list = await query
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            return list.Select(a => MapToDTO(a, baseUrl)).ToList();
        }

        public async Task<ApplicantGetDTO?> GetApplicantByIdAsync(int applicantId)
        {
            var baseUrl = GetRequestBaseUrl();

            var applicant = await _context.Applicants
                .Include(a => a.Class)
                .Include(a => a.School)
                .Include(a => a.AcademicYear)
                .Include(a => a.Stream)
                .Include(a => a.Nationality)
                .Include(a => a.Religion)
                .Include(a => a.Caste)
                .Include(a => a.MotherTongue)
                .Include(a => a.ApplicantSiblings)
                .FirstOrDefaultAsync(a => a.ApplicantId == applicantId && !a.IsDeleted);

            return applicant == null ? null : MapToDTO(applicant, baseUrl);
        }

        public async Task<bool> UpdateApplicationFeePaymentAsync(
            int applicantId,
            string paymentId,
            string orderId,
            decimal amount,
            string paymentStatus,
            string? paymentMethod = null)
        {
            var applicant = await _context.Applicants.FindAsync(applicantId);
            if (applicant == null)
                return false;

            applicant.ApplicationFeePaymentId = paymentId;
            applicant.ApplicationFeeOrderId = orderId;
            applicant.ApplicationFeeAmount = amount;
            applicant.ApplicationFeePaymentDate = DateTime.Now;
            applicant.ApplicationFeePaymentStatus = paymentStatus;
            applicant.ApplicationFeePaymentMethod = paymentMethod;

            _context.Applicants.Update(applicant);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAdmissionFeePaymentAsync(
            int applicantId,
            string paymentId,
            string orderId,
            decimal amount,
            string paymentStatus,
            string? paymentMethod = null)
        {
            var applicant = await _context.Applicants.FindAsync(applicantId);
            if (applicant == null)
                return false;

            applicant.AdmissionFeePaymentId = paymentId;
            applicant.AdmissionFeeOrderId = orderId;
            applicant.AdmissionFeeAmount = amount;
            applicant.AdmissionFeePaymentDate = DateTime.Now;
            applicant.AdmissionFeePaymentStatus = paymentStatus;
            applicant.AdmissionFeePaymentMethod = paymentMethod;

            _context.Applicants.Update(applicant);
            await _context.SaveChangesAsync();
            return true;
        }

        // Static projection to avoid capturing the repository instance in EF client projection
        private static ApplicantGetDTO MapToDTO(Applicants a, string? baseUrl)
        {
            return new ApplicantGetDTO
            {
                ApplicantId = a.ApplicantId,
                FirstName = a.FirstName,
                MiddleName = a.MiddelName,
                LastName = a.LastName,
                DOB = a.DOB,
                Gender = a.Gender,
                Email = a.Email,
                Mobile = a.Mobile,
                AlternateMobile = a.AlternateMobile,
                AadhaarCardNumber = a.AadhaarCardNumber,
                BloodType = a.BloodType,

                ClassId = a.ClassId,
                ClassName = a.Class?.Name,
                AcademicYearId = a.AcademicYearId,
                AcademicYearName = a.AcademicYear != null
                    ? $"{a.AcademicYear.StartDate:dd-MM-yyyy} - {a.AcademicYear.EndDate:dd-MM-yyyy}"
                    : null,
                SchoolId = a.SchoolId,
                SchoolName = a.School?.SchoolName,
                AdmissionDate = a.AdmissionDate,

                StreamId = a.StreamId,
                StreamName = a.Stream?.streamName,
                TenthBoardName = a.TenthBoardName,
                TenthPercentage = a.TenthPercentage,
                TenthMarksheetPath = a.TenthMarksheetPath,
                PreferredSubjects = a.PreferredSubjects,

                PreviousSchoolName = a.PreviousSchoolName,
                PreviousSchoolAddress = a.PreviousSchoolAddress,
                BoardPreviousSchool = a.BoardPreviousSchool,
                LastClassAttended = a.LastClassAttended,
                ReasonForLeaving = a.ReasonForLeaving,
                TransferCertificateNumber = a.TransferCertificateNumber,
                TransferCertificateDate = a.TransferCertificateDate,

                Address = a.Address,
                City = a.City,
                PinCode = a.PinCode,
                PermanentAddressLine = a.PermanentAddressLine,
                PermanentCity = a.PermanentCity,
                PermanentDistrict = a.PermanentDistrict,
                Permanentstate = a.Permanentstate,
                PermanentPincode = a.PermanentPincode,
                IsSameAsPermanent = a.IsSameAsPermanent,
                PresentAddressLine = a.PresentAddressLine,
                PresentCity = a.PresentCity,
                PresentDistrict = a.PresentDistrict,
                Presentstate = a.Presentstate,
                PresentPincode = a.PresentPincode,

                FatherName = a.FatherName,
                FatherMobileNumber = a.FatherMobileNumber,
                FatherEmailAddress = a.FatherEmailAddress,
                FatherQualification = a.FatherQualification,
                FatherOccupation = a.FatherOccupation,
                FatherDesignation = a.FatherDesignation,
                FatherOrganization = a.FatherOrganization,
                FatherAnnualIncome = a.FatherAnnualIncome,
                FatherAadhaar = a.FatherAadhaar,

                MotherName = a.MotherName,
                MotherMobileNumber = a.MotherMobileNumber,
                MotherEmailAddress = a.MotherEmailAddress,
                MotherQualification = a.MotherQualification,
                MotherOccupation = a.MotherOccupation,
                MotherDesignation = a.MotherDesignation,
                MotherOrganization = a.MotherOrganization,
                MotherAnnualIncome = a.MotherAnnualIncome,
                MotherAadhaar = a.MotherAadhaar,

                // Guardian / Local Guardian
                LocalGuardian = a.LocalGuardian,
                GuardianFirstName = a.GuardianFirstName,
                GuardianLastName = a.GuardianLastName,
                GuardianQualification = a.GuardianQualification,
                GuardianOccupation = a.GuardianOccupation,
                GuardianMobileNumber = a.GuardianMobileNumber,
                GuardianEmailAddress = a.GuardianEmailAddress,
                GuardianAadhaarNumber = a.GuardianAadhaarNumber,

                NationalityId = a.NationalityId,
                NationalityName = a.Nationality?.Name,
                ReligionId = a.ReligionId,
                ReligionName = a.Religion?.Name,
                CasteId = a.CasteId,
                CasteName = a.Caste?.Name,
                MotherTongueId = a.MotherTongueId,
                MotherTongueName = a.MotherTongue?.Name,

                IsSpeciallyAbled = a.IsSpeciallyAbled,
                IsEWS = a.IsEWS,
                IsEWSfileName = a.IsEWSfileName,
                IsSingleGirl = a.IsSingleGirl,

                IsBusFacilityEnabled = a.IsBusFacilityEnabled,
                RequestedPickupPoint = a.RequestedPickupPoint,

                IsMember = a.IsMember,
                MemberId = a.MemberId,
                TransactionDate = a.TransactionDate,
                TransactionNumber = a.TransactionNumber,

                // File URLs made absolute, preserving "N/A"
                PassportSizePhotoName = GetAbsoluteFileUrl(a.PassportSizePhotoName, baseUrl),
                ImmunizationCard = GetAbsoluteFileUrl(a.ImmunizationCard, baseUrl),
                TransferCerificate = GetAbsoluteFileUrl(a.TransferCerificate, baseUrl),
                BirthCertificate = GetAbsoluteFileUrl(a.BirthCertificate, baseUrl),
                Marklist = GetAbsoluteFileUrl(a.Marklist, baseUrl),

                ApplicationStatus = a.ApplicationStatus,
                ApplicationFeePaymentId = a.ApplicationFeePaymentId,
                ApplicationFeeOrderId = a.ApplicationFeeOrderId,
                ApplicationFeeAmount = a.ApplicationFeeAmount,
                ApplicationFeePaymentDate = a.ApplicationFeePaymentDate,
                ApplicationFeePaymentStatus = a.ApplicationFeePaymentStatus,
                ApplicationFeePaymentMethod = a.ApplicationFeePaymentMethod,

                AdmissionFeePaymentId = a.AdmissionFeePaymentId,
                AdmissionFeeOrderId = a.AdmissionFeeOrderId,
                AdmissionFeeAmount = a.AdmissionFeeAmount,
                AdmissionFeePaymentDate = a.AdmissionFeePaymentDate,
                AdmissionFeePaymentStatus = a.AdmissionFeePaymentStatus,
                AdmissionFeePaymentMethod = a.AdmissionFeePaymentMethod,

                CreatedDate = a.CreatedDate ?? default(DateTime),
                IsDeleted = a.IsDeleted,
                RejectionReason = a.RejectionReason,
                RevertingReason = a.RevertingReason,
                RevertedDate = a.RevertedDate,
                IsReverted = a.IsReverted,
                PreviousStatusBeforeRejection = a.PreviousStatusBeforeRejection,
                SiblingStudentIds = a.ApplicantSiblings?
                    .Where(s => s.StudentId.HasValue)
                    .Select(s => s.StudentId.Value)
                    .ToList()
            };
        }

        // Preserves "N/A"; builds absolute URL using provided baseUrl; falls back to original path if baseUrl is unavailable.
        private static string GetAbsoluteFileUrl(string? path, string? baseUrl)
        {
            if (string.IsNullOrWhiteSpace(path))
                return NotAvailableValue;

            if (string.Equals(path, NotAvailableValue, StringComparison.OrdinalIgnoreCase))
                return NotAvailableValue;

            if (Uri.TryCreate(path, UriKind.Absolute, out _))
                return path;

            if (string.IsNullOrEmpty(baseUrl))
                return path;

            if (path.StartsWith("/"))
                return baseUrl + path;

            return $"{baseUrl}/{path}";
        }

        private string? GetRequestBaseUrl()
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null) return null;
            return $"{request.Scheme}://{request.Host}";
        }

        public async Task<string?> SaveAndReturnPathAsync(IFormFile? file, string[] allowedExtensions, string folder)
        {
            if (file == null) return null;

            if (file.Length > 2 * 1024 * 1024)
                throw new InvalidOperationException("File size should not exceed 2 MB");

            var createdName = await _fileService.SaveFileAsync(file, allowedExtensions, folder);
            if (string.IsNullOrEmpty(createdName))
                return null;

            return $"/Uploads/{folder}/{createdName}";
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
            .Where(e => !string.IsNullOrWhiteSpace(e) && !e.Equals(NotAvailableValue, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        }
        // Helper: send same email body to multiple recipients (keeps original template/body)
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
                var sent = recipients.Except(failures.Select(f => f.Split(':')[0])).ToList();
                return (false, $"Partial success. Sent to: {string.Join(", ", sent)}. Failures: {string.Join("; ", failures)}");
            }

            return (true, $"Email sent to: {string.Join(", ", recipients)}");
        }
        public async Task<(bool success, string message)> SendShortlistEmailAsync(
            Applicants applicant,
            School school)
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
                       ToEmail = to,
                       Subject = $"Application Shortlisted - {school.SchoolName}",
                       Body = $@"
                    <p>Dear {applicant.FirstName} {applicant.LastName},</p>
                    <p>Congratulations! Your application to <strong>{school.SchoolName}</strong> has been <strong>shortlisted</strong>.</p>
                    <p><strong>Applicant ID:</strong> {applicant.ApplicantId}</p>
                    <p><strong>Class Applied:</strong> {applicant.Class?.Name ?? "N/A"}</p>
                    <p>You will receive an interview schedule notification soon. Please keep checking your email regularly.</p>
                    <p>For any queries, contact: {school.MobileNumber ?? "N/A"}</p>
                    <p>Best regards,<br><strong>{school.SchoolName}</strong></p>
                ",
                       IsHtml = true
                   });
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}

