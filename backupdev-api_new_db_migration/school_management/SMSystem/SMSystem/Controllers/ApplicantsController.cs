using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ApplicantDTO;
using SMSystem.Entity.ModelDTO.InterviewDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.FileServices;
using System.Security.Cryptography;
using System.Text;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantsController : ControllerBase
    {
        private readonly ApplicantInterface _applicantRepo;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly IConfiguration _configuration;
        private readonly EmailService _emailService;
        private readonly RazorpaySettings _razorpaySettings;

        public ApplicantsController(
            ApplicantInterface applicantRepo,
            ApplicationDbContext context,
            IFileService fileService,
            IOptions<RazorpaySettings> razorpaySettings,
            IConfiguration configuration,
            EmailService emailService)
        {
            _applicantRepo = applicantRepo;
            _context = context;
            _fileService = fileService;
            _configuration = configuration;
            _emailService = emailService;
            _razorpaySettings = razorpaySettings.Value;
        }

        [HttpPost("create-applicant")]
        public async Task<IActionResult> CreateApplicant([FromForm] CreateApplicantDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value!.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray();

                return BadRequest(new { message = errors });
            }

            try
            {
                // Age validation relative to Class (if provided)
                if (dto.ClassId.HasValue)
                {
                    var cls = await _context.Classes.FindAsync(dto.ClassId.Value);
                    if (cls == null)
                        return BadRequest(new { message = "Invalid class id." });

                    int classNumber = ParseClassNameToNumber(cls.Name);

                    // ✅ SKIP AGE VALIDATION FOR PRE-PRIMARY CLASSES (classNumber <= 0)
                    if (classNumber > 0)
                    {
                        int requiredAge = classNumber + 5;
                        var referenceYear = dto.AdmissionDate?.Year ?? DateTime.Now.Year;
                        var referenceDate = new DateOnly(referenceYear, 6, 1);

                        int actualAge = CalculateAgeAt(dto.DOB, referenceDate);
                        if (actualAge < requiredAge)
                        {
                            return BadRequest(new { message = $"Applicant must be at least {requiredAge} years old for class {cls.Name} as of {referenceDate:yyyy-MM-dd}. Current age as of that date: {actualAge}" });
                        }
                    }
                    else if (classNumber == 0) // ✅ UKG - Minimum age 4
                    {
                        var referenceYear = dto.AdmissionDate?.Year ?? DateTime.Now.Year;
                        var referenceDate = new DateOnly(referenceYear, 6, 1);
                        int actualAge = CalculateAgeAt(dto.DOB, referenceDate);

                        if (actualAge < 4)
                        {
                            return BadRequest(new { message = $"Applicant must be at least 4 years old for UKG as of {referenceDate:yyyy-MM-dd}. Current age: {actualAge}" });
                        }
                    }
                    else if (classNumber == -1) // ✅ LKG - Minimum age 3
                    {
                        var referenceYear = dto.AdmissionDate?.Year ?? DateTime.Now.Year;
                        var referenceDate = new DateOnly(referenceYear, 6, 1);
                        int actualAge = CalculateAgeAt(dto.DOB, referenceDate);

                        if (actualAge < 3)
                        {
                            return BadRequest(new { message = $"Applicant must be at least 3 years old for LKG as of {referenceDate:yyyy-MM-dd}. Current age: {actualAge}" });
                        }
                    }
                    else if (classNumber == -2) // ✅ Pre-KG/Nursery - Minimum age 2
                    {
                        var referenceYear = dto.AdmissionDate?.Year ?? DateTime.Now.Year;
                        var referenceDate = new DateOnly(referenceYear, 6, 1);
                        int actualAge = CalculateAgeAt(dto.DOB, referenceDate);

                        if (actualAge < 2)
                        {
                            return BadRequest(new { message = $"Applicant must be at least 2 years old for Pre-KG/Nursery as of {referenceDate:yyyy-MM-dd}. Current age: {actualAge}" });
                        }
                    }

                    // Require 10th marks and stream for Class 11/12
                    if (classNumber >= 11)
                    {
                        if (!dto.TenthPercentage.HasValue || dto.TenthMarksheet == null)
                        {
                            return BadRequest(new { message = "10th grade marks and marksheet required for Plus One admission." });
                        }

                        if (!dto.StreamId.HasValue)
                        {
                            return BadRequest(new { message = "Stream selection required for Plus One." });
                        }
                    }
                }

                // Map DTO -> Applicants entity
                var applicant = new Applicants
                {
                    FirstName = dto.FirstName,
                    MiddelName = string.IsNullOrWhiteSpace(dto.MiddleName) ? "N/A" : dto.MiddleName,
                    LastName = dto.LastName,
                    DOB = dto.DOB,
                    Gender = dto.Gender,
                    AdmissionDate = dto.AdmissionDate,
                    AadhaarCardNumber = dto.AadhaarCardNumber ?? 0,
                    Address = string.IsNullOrWhiteSpace(dto.Address) ? "N/A" : dto.Address,
                    PinCode = dto.PinCode ?? 0,
                    Mobile = dto.Mobile,
                    AlternateMobile = dto.AlternateMobile ?? "N/A",
                    BloodType = dto.BloodType ?? "N/A",
                    FatherName = dto.FatherName ?? "N/A",
                    MotherName = dto.MotherName ?? "N/A",
                    MotherMobileNumber = dto.MotherAadhaarNumber ?? "N/A",
                    ClassId = dto.ClassId,
                    AcademicYearId = dto.AcademicYearId,
                    SchoolId = dto.SchoolId,
                    NationalityId = dto.NationalityId,
                    ReligionId = dto.ReligionId,
                    CasteId = dto.CasteId,
                    TransferCertificateNumber = string.IsNullOrWhiteSpace(dto.TransferCertificateNumber) ? "N/A" : dto.TransferCertificateNumber,
                    PreviousSchoolName = string.IsNullOrWhiteSpace(dto.PreviousSchoolName) ? "N/A" : dto.PreviousSchoolName,
                    PreviousSchoolAddress = string.IsNullOrWhiteSpace(dto.PreviousSchoolAddress) ? "N/A" : dto.PreviousSchoolAddress,
                    IsSpeciallyAbled = dto.IsSpeciallyAbled,
                    IsEWS = dto.IsEWS,
                    TransferCertificateDate = string.IsNullOrWhiteSpace(dto.TransferCertificateDate) ? "N/A" : dto.TransferCertificateDate,
                    PermanentAddressLine = string.IsNullOrWhiteSpace(dto.PermanentAddressLine) ? "N/A" : dto.PermanentAddressLine,
                    PermanentCity = string.IsNullOrWhiteSpace(dto.PermanentCity) ? "N/A" : dto.PermanentCity,
                    PermanentDistrict = string.IsNullOrWhiteSpace(dto.PermanentDistrict) ? "N/A" : dto.PermanentDistrict,
                    Permanentstate = string.IsNullOrWhiteSpace(dto.Permanentstate) ? "N/A" : dto.Permanentstate,
                    PermanentPincode = string.IsNullOrWhiteSpace(dto.PermanentPincode) ? "N/A" : dto.PermanentPincode,
                    IsSameAsPermanent = dto.IsSameAsPermanent,
                    PresentAddressLine = string.IsNullOrWhiteSpace(dto.PresentAddressLine) ? "N/A" : dto.PresentAddressLine,
                    PresentCity = string.IsNullOrWhiteSpace(dto.PresentCity) ? "N/A" : dto.PresentCity,
                    PresentDistrict = string.IsNullOrWhiteSpace(dto.PresentDistrict) ? "N/A" : dto.PresentDistrict,
                    Presentstate = string.IsNullOrWhiteSpace(dto.PresentState) ? "N/A" : dto.PresentState,
                    PresentPincode = string.IsNullOrWhiteSpace(dto.PresentPincode) ? "N/A" : dto.PresentPincode,
                    FatherQualification = dto.FatherQualification ?? "N/A",
                    FatherOccupation = dto.FatherOccupation ?? "N/A",
                    FatherDesignation = dto.FatherDesignation ?? "N/A",
                    FatherOrganization = dto.FatherOrganization ?? "N/A",
                    FatherAnnualIncome = dto.FatherAnnualIncome,
                    FatherMobileNumber = dto.FatherMobileNumber ?? "N/A",
                    FatherEmailAddress = dto.FatherEmailAddress ?? "N/A",
                    MotherQualification = dto.MotherQualification ?? "N/A",
                    MotherOccupation = dto.MotherOccupation ?? "N/A",
                    MotherDesignation = dto.MotherDesignation ?? "N/A",
                    MotherOrganization = dto.MotherOrganization ?? "N/A",
                    MotherAnnualIncome = dto.MotherAnnualIncome,
                    MotherEmailAddress = dto.MotherEmailAddress ?? "N/A",
                    IsBusFacilityEnabled = dto.IsBusFacilityEnabled,
                    RequestedPickupPoint = string.IsNullOrWhiteSpace(dto.RequestedPickupPoint) ? "N/A" : dto.RequestedPickupPoint,
                    BoardPreviousSchool = string.IsNullOrWhiteSpace(dto.BoardPreviousSchool) ? "N/A" : dto.BoardPreviousSchool,
                    ReasonForLeaving = string.IsNullOrWhiteSpace(dto.ReasonForLeaving) ? "N/A" : dto.ReasonForLeaving,
                    LastClassAttended = string.IsNullOrWhiteSpace(dto.LastClassAttended) ? "N/A" : dto.LastClassAttended,
                    IsSingleGirl = dto.IsSingleGirl,
                    IsEWSfileName = string.IsNullOrWhiteSpace(dto.IsEWSfileName) ? "N/A" : dto.IsEWSfileName,
                    MotherTongueId = dto.MotherTongueId,
                    City = string.IsNullOrWhiteSpace(dto.City) ? "N/A" : dto.City,
                    IsMember = dto.IsMember,
                    MemberId = string.IsNullOrWhiteSpace(dto.MemberId) ? "N/A" : dto.MemberId,
                    TransactionDate = dto.TransactionDate,
                    TransactionNumber = string.IsNullOrWhiteSpace(dto.TransactionNumber) ? "N/A" : dto.TransactionNumber,
                    StreamId = dto.StreamId,
                    TenthBoardName = dto.TenthBoardName ?? "N/A",
                    TenthPercentage = dto.TenthPercentage,
                    PreferredSubjects = dto.PreferredSubjects ?? "N/A",

                    // ✅ Set status to Pending (payment not done yet)
                    ApplicationStatus = ApplicationStatus.Pending,
                    ApplicationFeePaymentStatus = "Pending"
                };

                // File saving logic (same as before)
                string[] imageExt = new[] { ".jpg", ".jpeg", ".png" };
                string[] docExt = new[] { ".pdf", ".jpg", ".jpeg", ".png" };

                // helper local function for saving file
                async Task<string?> SaveFile(IFormFile? file, string folder, string[] allowed)
                {
                    if (file == null) return null;
                    if (file.Length > 2 * 1024 * 1024)
                        return null;

                    var created = await _fileService.SaveFileAsync(file, allowed, folder);
                    if (string.IsNullOrEmpty(created)) return null;
                    return $"/Uploads/{folder}/{created}";
                }

                // Create folder names safely (use applicant name)
                var safeName = $"{dto.FirstName}_{dto.LastName}".Replace(" ", "_");

                if (dto.ImmunizationCard != null)
                {
                    var path = await SaveFile(dto.ImmunizationCard, $"ImmunizationCard/{safeName}", docExt);
                    if (path == null) return BadRequest(new { message = "Invalid ImmunizationCard file. Allowed: pdf/jpg/png and max 2MB" });
                    applicant.ImmunizationCard = path;
                }

                if (dto.PassportSizePhoto != null)
                {
                    var path = await SaveFile(dto.PassportSizePhoto, $"Passport/{safeName}", imageExt);
                    if (path == null) return BadRequest(new { message = "Invalid PassportSizePhoto file. Allowed: jpg/png and max 2MB" });
                    applicant.PassportSizePhotoName = path;
                }

                if (dto.TransferCertificate != null)
                {
                    var path = await SaveFile(dto.TransferCertificate, $"TransferCertificate/{safeName}", docExt);
                    if (path == null) return BadRequest(new { message = "Invalid TransferCertificate file. Allowed: pdf/jpg/png and max 2MB" });
                    applicant.TransferCerificate = path;
                }

                if (dto.BirthCertificate != null)
                {
                    var path = await SaveFile(dto.BirthCertificate, $"BirthCertificate/{safeName}", docExt);
                    if (path == null) return BadRequest(new { message = "Invalid BirthCertificate file. Allowed: pdf/jpg/png and max 2MB" });
                    applicant.BirthCertificate = path;
                }

                if (dto.Marklist != null)
                {
                    var path = await SaveFile(dto.Marklist, $"Marklist/{safeName}", docExt);
                    if (path == null) return BadRequest(new { message = "Invalid Marklist file. Allowed: pdf/jpg/png and max 2MB" });
                    applicant.Marklist = path;
                }

                if (dto.MotherAadhaar != null)
                {
                    var path = await SaveFile(dto.MotherAadhaar, $"MotherAadhaar/{safeName}", imageExt);
                    if (path == null) return BadRequest(new { message = "Invalid MotherAadhaar file. Allowed: jpg/png and max 2MB" });
                    applicant.MotherAadhaar = path;
                }
                else if (!string.IsNullOrWhiteSpace(dto.MotherAadhaarNumber))
                {
                    applicant.MotherAadhaar = dto.MotherAadhaarNumber;
                }

                if (dto.FatherAadhaar != null)
                {
                    var path = await SaveFile(dto.FatherAadhaar, $"FatherAadhaar/{safeName}", imageExt);
                    if (path == null) return BadRequest(new { message = "Invalid FatherAadhaar file. Allowed: jpg/png and max 2MB" });
                    applicant.FatherAadhaar = path;
                }
                else if (!string.IsNullOrWhiteSpace(dto.FatherAadhaarNumber))
                {
                    applicant.FatherAadhaar = dto.FatherAadhaarNumber;
                }
                if (dto.TenthMarksheet != null)
                {
                    var path = await SaveFile(dto.TenthMarksheet, $"TenthMarksheet/{safeName}", docExt);
                    if (path == null) return BadRequest(new { message = "Invalid TenthMarksheet file. Allowed: pdf/jpg/png and max 2MB" });
                    applicant.TenthMarksheetPath = path;
                }
                // Save applicant with PENDING status
                var createdApplicant = await _applicantRepo.CreateApplicantAsync(applicant, dto.SiblingStudentIds ?? Enumerable.Empty<int>());

                // ✅ Now create payment order immediately
                decimal applicationFeeInRupees = _configuration.GetValue<decimal>("AppSettings:ApplicationFeeAmount", 1000);

                int amountInPaise = (int)(applicationFeeInRupees * 100);

                var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);

                var orderOptions = new Dictionary<string, object>
                {
                    { "amount", amountInPaise },
                    { "currency", "INR" },
                    { "receipt", $"app_fee_{createdApplicant.ApplicantId}_{DateTime.Now:yyyyMMddHHmmss}" },
                    { "payment_capture", 1 },
                    { "notes", new Dictionary<string, string>
                        {
                            { "applicant_email", createdApplicant.Email ?? string.Empty },
                            { "applicant_name", $"{createdApplicant.FirstName} {createdApplicant.LastName}" },
                            { "applicant_id", createdApplicant.ApplicantId.ToString() },
                            { "fee_type", "APPLICATION_FEE" }
                        }
                    }
                };

                Order order;
                try
                {
                    order = client.Order.Create(orderOptions);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Failed to create payment order.", error = ex.Message });
                }

                // Return applicant details + payment order
                return Ok(new
                {
                    message = "Applicant created. Please complete payment to submit application.",
                    applicantId = createdApplicant.ApplicantId,
                    fullName = $"{createdApplicant.FirstName} {createdApplicant.MiddelName} {createdApplicant.LastName}",
                    applicationStatus = createdApplicant.ApplicationStatus.ToString(),

                    // Payment details
                    orderId = order["id"].ToString(),
                    amount = applicationFeeInRupees,
                    currency = order["currency"].ToString(),
                    feeType = "APPLICATION_FEE",

                    // Razorpay key for frontend integration
                    razorpayKey = _razorpaySettings.Key
                });
            }
            catch (Exception ex)
            {
                Exception inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    message = inner.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateApplicantStatusDTO dto)
        {
            try
            {
                //  Validate rejection reason when rejecting
                if (dto.ApplicationStatus == ApplicationStatus.Rejected &&
                    string.IsNullOrWhiteSpace(dto.RejectionReason))
                {
                    return BadRequest(new { message = "Rejection reason is required when rejecting an applicant." });
                }

                var result = await _applicantRepo.UpdateApplicantStatusAsync(
                    dto.ApplicantId,
                    dto.ApplicationStatus,
                    dto.RejectionReason);

                if (!result)
                    return NotFound(new { message = "Applicant not found." });

                // ✅ SEND EMAIL WHEN SHORTLISTED
                if (dto.ApplicationStatus == ApplicationStatus.Shortlisted)
                {
                    try
                    {
                        var applicant = await _context.Applicants
                            .Include(a => a.School)
                            .Include(a => a.Class)
                            .FirstOrDefaultAsync(a => a.ApplicantId == dto.ApplicantId);

                        if (applicant != null && applicant.School != null)
                        {
                            // ✅ CALL REPOSITORY EMAIL METHOD
                            var emailResult = await _applicantRepo.SendShortlistEmailAsync(applicant, applicant.School);

                            // ✅ LOG EMAIL STATUS (following driver pattern)
                            var emailLog = new EmailServiceLog
                            {
                                FromEmail = applicant.School.Email ?? "noreply@edship.in",
                                Role = "Applicant",
                                ToEmail = applicant.FatherEmailAddress,
                                Description = emailResult.message,
                                IsFail = !emailResult.success,
                                IsSent = emailResult.success,
                                SendAt = DateTime.Now
                            };

                            _context.EmailServiceLogs.Add(emailLog);
                            await _context.SaveChangesAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log email failure but don't fail status update
                        var emailLog = new EmailServiceLog
                        {
                            FromEmail = "Unknown",
                            Role = "Applicant",
                            ToEmail = "Unknown",
                            Description = $"Failed to send shortlist email: {ex.Message}",
                            IsFail = true,
                            IsSent = false,
                            SendAt = DateTime.Now
                        };

                        _context.EmailServiceLogs.Add(emailLog);
                        await _context.SaveChangesAsync();

                        Console.WriteLine($"Error sending shortlist email: {ex.Message}");
                    }
                }

                string message = dto.ApplicationStatus switch
                {
                    ApplicationStatus.Shortlisted => "Applicant has been shortlisted for interview. Email notification sent.",
                    ApplicationStatus.Rejected => $"Applicant has been rejected. Reason: {dto.RejectionReason}",
                    _ => $"Applicant status updated to '{dto.ApplicationStatus}'.",
                };

                return Ok(new { message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating status.",
                    error = ex.Message
                });
            }
        }
        
        /// <summary>
        /// Get All Applicants by School ID (schoolId is now mandatory)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetApplicants([FromQuery] int schoolId)
        {
            try
            {
                //  VALIDATION: Check if schoolId is valid
                if (schoolId <= 0)
                {
                    return BadRequest(new { message = "School ID is required and must be greater than 0." });
                }

                var applicants = await _applicantRepo.GetAllApplicantsAsync(schoolId);

                return Ok(new
                {
                    message = $"Applicants for school {schoolId} retrieved successfully",
                    schoolId = schoolId,
                    count = applicants.Count(),
                    data = applicants
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving applicants.",
                    error = ex.Message
                });
            }
        }

        // Helper: parse class name to number (supports digits and roman numerals)
        private int ParseClassNameToNumber(string className)
        {
            if (string.IsNullOrWhiteSpace(className)) return 0;

            // ✅ NORMALIZE the className first
            var normalizedClassName = className.Trim().ToUpper().Replace(" ", "").Replace("-", "");

            // ✅ Use normalized keys in dictionary
            var prePrimaryMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        { "PREKG", -2 },        // Covers PreKG, Pre-KG, PREKG
        { "NURSERY", -2 },      // Covers Nursery
        { "LKG", -1 },          // Covers LKG
        { "UKG", 0 }            // Covers UKG
    };

            // Check if it's a pre-primary class using normalized name
            if (prePrimaryMap.TryGetValue(normalizedClassName, out var prePrimaryValue))
                return prePrimaryValue;

            // Try parse integer directly from original className
            if (int.TryParse(className.Trim(), out var n)) return n;

            // Try parse roman numeral from normalized name
            int roman = RomanToInt(normalizedClassName);
            if (roman > 0) return roman;

            // Try textual mapping
            var textual = normalizedClassName.Replace("TH", "").Replace("ST", "").Replace("ND", "").Replace("RD", "");
            var textualMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        { "I", 1 }, { "II", 2 }, { "III", 3 }, { "IV", 4 }, { "V", 5 }, { "VI", 6 },
        { "VII", 7 }, { "VIII", 8 }, { "IX", 9 }, { "X", 10 }, { "XI", 11 }, { "XII", 12 },
        { "ONE", 1 }, { "TWO", 2 }, { "THREE", 3 }, { "FOUR", 4 }, { "FIVE", 5 }, { "SIX", 6 },
        { "SEVEN", 7 }, { "EIGHT", 8 }, { "NINE", 9 }, { "TEN", 10 }, { "ELEVEN", 11 }, { "TWELVE", 12 }
    };

            if (textualMap.TryGetValue(normalizedClassName, out var v)) return v;
            if (textualMap.TryGetValue(textual, out v)) return v;

            return 0;
        }

        [HttpGet("shortlisted")]
        public async Task<IActionResult> GetShortlistedApplicants([FromQuery]int schoolId)
        {
            var result = await _applicantRepo.GetShortlistedApplicantsAsync(schoolId);
            return Ok(result);
        }

        [HttpGet("rejected")]
        public async Task<IActionResult> GetRejectedApplicants([FromQuery] int schoolId)
        {
            var result = await _applicantRepo.GetRejectedApplicantsAsync(schoolId);
            return Ok(result);
        }

        private int RomanToInt(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            var map = new Dictionary<char, int> {
            {'I',1},{'V',5},{'X',10},{'L',50},
            {'C',100},{'D',500},{'M',1000}
        };
            int total = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (!map.ContainsKey(s[i])) return 0; // not a roman numeral
                int value = map[s[i]];
                if (i + 1 < s.Length && map.ContainsKey(s[i + 1]) && map[s[i + 1]] > value)
                {
                    total -= value;
                }
                else total += value;
            }
            return total;
        }

        private int CalculateAgeAt(DateOnly dob, DateOnly reference)
        {
            int age = reference.Year - dob.Year;
            var dobMonthDay = new DateOnly(reference.Year, dob.Month, dob.Day);
            if (dobMonthDay > reference) age--;
            return age;
        }

        // ===== APPLICATION FEE PAYMENT ENDPOINTS =====

        [HttpPost("create-application-fee-order")]
        public async Task<IActionResult> CreateApplicationFeeOrder([FromBody] int applicantId)
        {
            var applicant = await _applicantRepo.GetApplicantByIdAsync(applicantId);
            if (applicant == null)
                return NotFound(new { message = "Applicant not found." });

            // Application fee amount (customize as needed)
            decimal applicationFeeInRupees = _configuration.GetValue<decimal>("AppSettings:ApplicationFeeAmount", 1000);

            int amountInPaise = (int)(applicationFeeInRupees * 100);

            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);

            var orderOptions = new Dictionary<string, object>
            {
                { "amount", amountInPaise },
                { "currency", "INR" },
                { "receipt", $"app_fee_{applicant.ApplicantId}_{DateTime.Now:yyyyMMddHHmmss}" },
                { "payment_capture", 1 },
                { "notes", new Dictionary<string, string>
                    {
                        { "applicant_email", applicant.Email ?? string.Empty },
                        { "applicant_name", $"{applicant.FirstName} {applicant.LastName}" },
                        { "applicant_id", applicant.ApplicantId.ToString() },
                        { "fee_type", "APPLICATION_FEE" }
                    }
                }
            };

            Order order;
            try
            {
                order = client.Order.Create(orderOptions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create Razorpay order.", error = ex.Message });
            }

            return Ok(new
            {
                message = "Application fee order created successfully.",
                orderId = order["id"].ToString(),
                amount = applicationFeeInRupees,
                currency = order["currency"].ToString(),
                applicantId = applicant.ApplicantId,
                feeType = "APPLICATION_FEE"
            });
        }

        [HttpPost("verify-application-fee-payment")]
        public async Task<IActionResult> VerifyApplicationFeePayment([FromBody] VerifyApplicantPaymentDTO dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.OrderId) ||
                string.IsNullOrWhiteSpace(dto.PaymentId) || string.IsNullOrWhiteSpace(dto.Signature))
            {
                return BadRequest(new { message = "Invalid verification payload." });
            }

            var payload = $"{dto.OrderId}|{dto.PaymentId}";
            var expectedSignature = ComputeHmacSha256(payload, _razorpaySettings.Secret);

            if (!string.Equals(expectedSignature, dto.Signature, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Invalid payment signature." });
            }

            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);
            Payment payment;
            try
            {
                payment = client.Payment.Fetch(dto.PaymentId);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Payment fetch failed.", error = ex.Message });
            }

            var paymentStatus = payment["status"]?.ToString();
            var paymentMethod = payment["method"]?.ToString();
            var amountInPaise = payment["amount"];
            decimal amountInRupees = Convert.ToDecimal(amountInPaise) / 100;

            if (payment == null || paymentStatus != "captured")
            {
                return BadRequest(new { message = $"Payment not captured. Current status: {paymentStatus ?? "unknown"}" });
            }

            // Save application fee payment details
            var paymentSaved = await _applicantRepo.UpdateApplicationFeePaymentAsync(
                dto.ApplicantId,
                dto.PaymentId,
                dto.OrderId,
                amountInRupees,
                paymentStatus,
                paymentMethod
            );

            if (!paymentSaved)
            {
                return StatusCode(500, new { message = "Failed to save application fee payment details." });
            }

            // ✅ Mark application as "Applied" (payment successful)
            var statusUpdated = await _applicantRepo.UpdateApplicantStatusAsync(dto.ApplicantId, ApplicationStatus.Applied);
            if (!statusUpdated)
            {
                return StatusCode(500, new { message = "Failed to update application status." });
            }

            return Ok(new
            {
                message = "Application fee payment successful. Application submitted!",
                orderId = dto.OrderId,
                paymentId = dto.PaymentId,
                amount = amountInRupees,
                status = paymentStatus,
                method = paymentMethod,
                capturedAt = payment["created_at"],
                applicantId = dto.ApplicantId,
                applicationStatus = "Applied",
                feeType = "APPLICATION_FEE"
            });
        }

        private static string ComputeHmacSha256(string text, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
        /// <summary>
        /// Revert Rejected Applicant with Reason
        /// </summary>
        [HttpPut("revert-rejection")]
        public async Task<IActionResult> RevertRejection([FromBody] RevertRejectionDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(ms => ms.Value!.Errors.Count > 0)
                        .Select(ms => new
                        {
                            Field = ms.Key,
                            Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                        })
                        .ToArray();

                    return BadRequest(new { message = "Validation failed", errors });
                }

                var result = await _applicantRepo.RevertRejectedApplicantAsync(dto);

                if (!result.Success)
                {
                    return BadRequest(new { message = result.Message });
                }

                return Ok(new
                {
                    success = result.Success,
                    message = result.Message,
                    applicant = new
                    {
                        applicantId = result.ApplicantId,
                        applicantName = result.ApplicantName,
                        previousStatus = result.PreviousStatus.ToString(),
                        newStatus = result.NewStatus.ToString(),
                        revertingReason = result.RevertingReason,
                        revertedDate = result.RevertedDate
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while reverting rejection.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Reverted Applicants
        /// </summary>
        [HttpGet("reverted")]
        public async Task<IActionResult> GetRevertedApplicants([FromQuery]int schoolId)
        {
            try
            {
                var result = await _applicantRepo.GetRevertedApplicantsAsync(schoolId);
                return Ok(new
                {
                    message = "Reverted applicants retrieved successfully.",
                    count = result.Count(),
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving reverted applicants.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Applicant Revert History
        /// </summary>
        [HttpGet("{applicantId}/revert-history")]
        public async Task<IActionResult> GetApplicantRevertHistory([FromRoute] int applicantId)
        {
            try
            {
                var applicant = await _applicantRepo.GetApplicantByIdAsync(applicantId);
                if (applicant == null)
                    return NotFound(new { message = "Applicant not found." });

                return Ok(new
                {
                    applicantId = applicant.ApplicantId,
                    applicantName = $"{applicant.FirstName} {applicant.LastName}",
                    currentStatus = applicant.ApplicationStatus.ToString(),
                    isReverted = applicant.IsReverted,
                    rejectionReason = applicant.RejectionReason,
                    revertingReason = applicant.RevertingReason,
                    revertedDate = applicant.RevertedDate,
                    previousStatusBeforeRejection = applicant.PreviousStatusBeforeRejection?.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving revert history.",
                    error = ex.Message
                });
            }
        }
    }
}
