using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.InterviewDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository.Utility;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.WelcomemailService;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class InterviewController : ControllerBase
{
    private readonly IInterviewRepository _interviewRepo;
    private readonly IEmailService _emailService;
    private readonly ApplicantInterface _applicantInterface;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;
    private readonly StudentHelper _studentHelper;
    private readonly ILogger<InterviewController> _logger;
    private readonly RazorpaySettings _razorpaySettings;

    public InterviewController(
        IInterviewRepository interviewRepo,
        IEmailService emailService,
        ApplicantInterface applicantInterface,
        IOptions<RazorpaySettings> razorpaySettings,
        IConfiguration configuration,
        ApplicationDbContext context,
        StudentHelper studentHelper,
        ILogger<InterviewController> logger)
    {
        _interviewRepo = interviewRepo;
        _emailService = emailService;
        _applicantInterface = applicantInterface;
        _configuration = configuration;
        _context = context;
        _studentHelper = studentHelper;
        _logger = logger;
        _razorpaySettings = razorpaySettings.Value;
    }

    [HttpPost("schedule")]
    public async Task<IActionResult> AddInterview([FromBody] CreateInterviewDTO dto)
    {
        try
        {
            var interview = await _interviewRepo.AddInterviewAsync(dto);
            try
            {
                var applicant = await _context.Applicants
                    .Include(a => a.School)
                    .Include(a => a.Class)
                    .FirstOrDefaultAsync(a => a.ApplicantId == interview.ApplicantId);

                if (applicant != null && applicant.School != null)
                {
                    var emailResult = await _interviewRepo.SendInterviewScheduledEmailAsync(applicant, applicant.School, interview);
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
                var emailLog = new EmailServiceLog
                {
                    FromEmail = "Unknown",
                    Role = "Applicant",
                    ToEmail = "Unknown",
                    Description = $"Failed to send interview scheduled email: {ex.Message}",
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(emailLog);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                message = "Interview scheduled successfully. Applicant status updated to 'Scheduled'.",
                interviewId = interview.InterviewId,
                applicantId = interview.ApplicantId,
                interviewDateTime = interview.InterviewDateTime,
                panel = interview.Panel
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while scheduling the interview.",
                error = ex.Message
            });
        }
    }

    [HttpPut("reschedule")]
    public async Task<IActionResult> RescheduleInterview([FromBody] RescheduleInterviewDTO dto)
    {
        try
        {
            var oldInterview = await _context.Interviews
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.InterviewId == dto.InterviewId);

            var oldDateTime = oldInterview?.InterviewDateTime ?? DateTime.MinValue;

            var rescheduledInterview = await _interviewRepo.RescheduleInterviewAsync(
                dto.InterviewId,
                dto.NewInterviewDateTime,
                dto.NewPanel
            );

            if (rescheduledInterview == null)
                return NotFound(new { message = "Interview not found." });

            try
            {
                var applicant = await _context.Applicants
                    .Include(a => a.School)
                    .Include(a => a.Class)
                    .FirstOrDefaultAsync(a => a.ApplicantId == rescheduledInterview.ApplicantId);

                if (applicant != null && applicant.School != null)
                {
                    var emailResult = await _interviewRepo.SendInterviewRescheduledEmailAsync(
                        applicant,
                        applicant.School,
                        rescheduledInterview,
                        oldDateTime
                    );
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
                var emailLog = new EmailServiceLog
                {
                    FromEmail = "Unknown",
                    Role = "Applicant",
                    ToEmail = "Unknown",
                    Description = $"Failed to send reschedule email: {ex.Message}",
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(emailLog);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                message = "Interview rescheduled successfully.",
                interviewId = rescheduledInterview.InterviewId,
                applicantId = rescheduledInterview.ApplicantId,
                oldInterviewDateTime = oldDateTime,
                newInterviewDateTime = rescheduledInterview.InterviewDateTime,
                panel = rescheduledInterview.Panel
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while rescheduling the interview.",
                error = ex.Message
            });
        }
    }

    [HttpPut("update-status")]
    public async Task<IActionResult> UpdateInterview([FromBody] UpdateInterviewDTO dto)
    {
        try
        {
            if ((dto.ApplicationStatus == ApplicationStatus.Rejected ||
                 dto.ApplicationStatus == ApplicationStatus.Failed) &&
                string.IsNullOrWhiteSpace(dto.RejectionReason))
            {
                return BadRequest(new { message = "Reason is required when marking an interview as Rejected or Failed." });
            }

            if ((dto.ApplicationStatus == ApplicationStatus.Pass ||
                 dto.ApplicationStatus == ApplicationStatus.Failed) &&
                (!dto.Score.HasValue || dto.Score.Value <= 0))
            {
                return BadRequest(new { message = "Score is required when marking an interview as Pass or Failed." });
            }

            var result = await _interviewRepo.UpdateInterviewAsync(dto);
            if (!result)
                return NotFound(new { message = "Interview not found." });

            string message = dto.ApplicationStatus switch
            {
                ApplicationStatus.Pass => "Interview marked as PASSED. Applicant can now pay admission fee.",
                ApplicationStatus.Failed => $"Interview marked as FAILED. Reason: {dto.RejectionReason}",
                ApplicationStatus.Rejected => $"Interview marked as REJECTED. Reason: {dto.RejectionReason}",
                ApplicationStatus.Scheduled => "Applicant status reset to Scheduled for reevaluation.",
                _ => "Interview status updated successfully."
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
                message = "An error occurred while updating interview status.",
                error = ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetInterviews([FromQuery] int schoolId)
    {
        var interviews = await _interviewRepo.GetAllInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetInterviewById([FromRoute] int id)
    {
        var interview = await _interviewRepo.GetInterviewByIdAsync(id);
        if (interview == null)
            return NotFound(new { message = $"Interview with ID {id} not found." });
        return Ok(interview);
    }

    [HttpGet("by-status/{status}")]
    public async Task<IActionResult> GetInterviewsByStatus([FromRoute] ApplicationStatus status, [FromQuery] int? schoolId)
    {
        var interviews = await _interviewRepo.GetInterviewsByStatusAsync(status, schoolId);
        return Ok(new
        {
            message = $"Interviews with status '{status}' retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("scheduled")]
    public async Task<IActionResult> GetScheduledInterviews([FromQuery] int? schoolId)
    {
        var interviews = await _interviewRepo.GetScheduledInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Scheduled interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("present")]
    public async Task<IActionResult> GetPresentInterviews([FromQuery] int schoolId)
    {
        var interviews = await _interviewRepo.GetPresentInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Present interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("absent")]
    public async Task<IActionResult> GetAbsentInterviews([FromQuery] int schoolId)
    {
        var interviews = await _interviewRepo.GetAbsentInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Absent interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("passed")]
    public async Task<IActionResult> GetPassedInterviews([FromQuery] int schoolId)
    {
        var interviews = await _interviewRepo.GetPassedInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Passed interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("failed")]
    public async Task<IActionResult> GetFailedInterviews([FromQuery] int schoolId)
    {
        var interviews = await _interviewRepo.GetFailedInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Failed interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpGet("rejected")]
    public async Task<IActionResult> GetRejectedInterviews([FromQuery] int schoolId)
    {
        var interviews = await _interviewRepo.GetRejectedInterviewsAsync(schoolId);
        return Ok(new
        {
            message = "Rejected interviews retrieved successfully",
            count = interviews.Count(),
            data = interviews
        });
    }

    [HttpPut("mark-attendance")]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceRequestDTO request)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _interviewRepo.MarkInterviewAttendanceAsync(request.InterviewId, request.IsPresent);

            if (!result)
                return NotFound(new { message = "Interview not found." });

            return Ok(new
            {
                message = $"Attendance marked successfully. Status: {(request.IsPresent ? "Present" : "Absent")}",
                interviewId = request.InterviewId,
                isPresent = request.IsPresent
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while marking attendance.",
                error = ex.Message
            });
        }
    }

    [HttpPut("bulk-mark-attendance")]
    public async Task<IActionResult> BulkMarkAttendance([FromBody] BulkMarkAttendanceDTO dto)
    {
        try
        {
            var result = await _interviewRepo.BulkMarkAttendanceAsync(dto.Attendances);

            if (!result)
                return BadRequest(new { message = "Failed to mark attendance." });

            return Ok(new
            {
                message = "Bulk attendance marked successfully.",
                count = dto.Attendances.Count
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while marking bulk attendance.",
                error = ex.Message
            });
        }
    }

    [HttpPost("send-admission-payment-link/{interviewId}")]
    public async Task<IActionResult> SendAdmissionPaymentLink([FromRoute] int interviewId)
    {
        try
        {
            var interview = await _context.Interviews
                .Include(i => i.Applicant)
                    .ThenInclude(a => a.School)
                .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

            if (interview == null)
                return NotFound(new { message = "Interview not found." });

            var applicant = interview.Applicant;
            var school = applicant.School;
            if (applicant.ApplicationStatus != ApplicationStatus.Pass)
                return BadRequest(new { message = "Only passed applicants can receive payment links." });

            if (string.IsNullOrWhiteSpace(applicant.Email))
                return BadRequest(new { message = "Applicant email not found." });

            if (!string.IsNullOrWhiteSpace(applicant.AdmissionFeePaymentId))
                return BadRequest(new { message = "Applicant has already paid." });

            if (school == null)
                return BadRequest(new { message = "School details not found." });

            var paymentPageUrl = _configuration["AppSettings:AdmissionPaymentPageUrl"]
                ?? "https://marthomapublicschool.edu.in/marthoma/admission-procedure.php";

            var (success, message) = await _interviewRepo.SendAdmissionPaymentLinkAsync(
                applicant,
                school,
                interviewId,
                paymentPageUrl
            );
            if (!success)
            {
                var emailLog = new EmailServiceLog
                {
                    FromEmail = school.Email ?? "noreply@edship.in",
                    Role = "Applicant",
                    ToEmail = applicant.FatherEmailAddress,
                    Description = message,
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(emailLog);
                await _context.SaveChangesAsync();

                return StatusCode(500, new { message });
            }

            var successLog = new EmailServiceLog
            {
                FromEmail = school.Email ?? "noreply@edship.in",
                Role = "Applicant",
                ToEmail = applicant.FatherEmailAddress,
                Description = message,
                IsFail = false,
                IsSent = true,
                SendAt = DateTime.Now
            };
            _context.EmailServiceLogs.Add(successLog);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Admission fee payment link sent successfully.",
                email = applicant.Email
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost("create-admission-fee-order")]
    public async Task<IActionResult> CreateOrder([FromBody] int applicantId)
    {
        var applicants = await _applicantInterface.GetAllApplicantsAsync();
        var applicant = applicants.FirstOrDefault(a => a.ApplicantId == applicantId);

        if (applicant == null)
            return NotFound(new { message = "Applicant not found." });

        if (applicant.ApplicationStatus != ApplicationStatus.Pass)
        {
            return BadRequest(new
            {
                message = $"Cannot create admission fee order. Applicant status is '{applicant.ApplicationStatus}'. Only passed applicants can pay admission fee."
            });
        }

        decimal amountInRupees = _configuration.GetValue<decimal>("AppSettings:AdmissionFeeAmount", 50000);
        int amountInPaise = (int)(amountInRupees * 100);

        var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);

        var orderOptions = new Dictionary<string, object>
        {
            { "amount", amountInPaise },
            { "currency", "INR" },
            { "receipt", $"admission_fee_{applicant.ApplicantId}_{DateTime.Now:yyyyMMddHHmmss}" },
            { "payment_capture", 1 },
            { "notes", new Dictionary<string, string>
                {
                    { "applicant_email", applicant.Email ?? string.Empty },
                    { "applicant_name", $"{applicant.FirstName} {applicant.LastName}" },
                    { "applicant_id", applicant.ApplicantId.ToString() },
                    { "fee_type", "ADMISSION_FEE" }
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
            message = "Admission fee order created successfully.",
            orderId = order["id"].ToString(),
            amount = amountInRupees,
            currency = order["currency"].ToString(),
            applicantId = applicant.ApplicantId,
            feeType = "ADMISSION_FEE"
        });
    }

    [HttpPost("verify-admission-fee-payment")]
    public async Task<IActionResult> VerifyPayment([FromBody] VerifyInterviewPaymentDTO dto)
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

        var interview = await _interviewRepo.GetInterviewByIdAsync(dto.InterviewId);
        if (interview == null)
        {
            return NotFound(new { message = "Interview not found." });
        }

        var paymentSaved = await _applicantInterface.UpdateAdmissionFeePaymentAsync(
            interview.ApplicantId,
            dto.PaymentId,
            dto.OrderId,
            amountInRupees,
            paymentStatus,
            paymentMethod
        );

        if (!paymentSaved)
        {
            return StatusCode(500, new { message = "Failed to save admission fee payment details." });
        }

        var updated = await _interviewRepo.UpdateApplicationStatusAfterPaymentAsync(dto.InterviewId);
        if (!updated)
        {
            return NotFound(new { message = "Interview not found or could not be updated." });
        }

        try
        {
            var applicant = await _context.Applicants
                .Include(a => a.School)
                .FirstOrDefaultAsync(a => a.ApplicantId == interview.ApplicantId);

            if (applicant != null && applicant.School != null)
            {
                var emailResult = await _interviewRepo.SendPaymentConfirmationEmailAsync(
                    applicant,
                    applicant.School,
                    amountInRupees,
                    dto.PaymentId,
                    dto.OrderId
                );

                var emailLog = new EmailServiceLog
                {
                    FromEmail = applicant.School.Email ?? "noreply@edship.in",
                    Role = "Applicant",
                    ToEmail = applicant.Email,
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
            var emailLog = new EmailServiceLog
            {
                FromEmail = "Unknown",
                Role = "Applicant",
                ToEmail = "Unknown",
                Description = $"Failed to send payment confirmation email: {ex.Message}",
                IsFail = true,
                IsSent = false,
                SendAt = DateTime.Now
            };
            _context.EmailServiceLogs.Add(emailLog);
            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            message = "Admission fee payment verified successfully! Confirmation email sent.",
            orderId = dto.OrderId,
            paymentId = dto.PaymentId,
            amount = amountInRupees,
            status = paymentStatus,
            method = paymentMethod,
            capturedAt = payment["created_at"],
            interviewId = dto.InterviewId,
            feeType = "ADMISSION_FEE",
            note = "Payment verified and confirmation email sent. Use the convert-to-student API to create student account."
        });
    }

    [HttpPost("convert-to-student")]
    public async Task<IActionResult> ConvertApplicantToStudent([FromBody] ConvertApplicantToStudentDTO dto)
    {
        try
        {
            var result = await _interviewRepo.ConvertApplicantToStudentAsync(dto);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new
            {
                success = result.Success,
                message = result.Message,
                student = result.Student,
                parentAccountCreated = result.ParentAccountCreated,
                parentEmail = result.ParentEmail,
                parentAccountDetails = result.ParentAccountDetails,
                note = result.ParentAccountCreated
                    ? "Student created and parent account processed successfully! Use the send-credentials API to send login details to parent."
                    : "Student created successfully but parent account creation had issues. Check parentAccountDetails for more information."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while converting applicant to student.",
                error = ex.Message
            });
        }
    }

    [HttpPost("send-credentials")]
    public async Task<IActionResult> SendStudentCredentials([FromBody] SendCredentialsDTO dto)
    {
        try
        {
            var result = await _interviewRepo.SendStudentCredentialsAsync(dto);

            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new
            {
                success = result.Success,
                message = result.Message,
                emailSentTo = result.EmailSentTo,
                isNewPassword = result.IsNewPassword
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while sending credentials.",
                error = ex.Message
            });
        }
    }

    private static string ComputeHmacSha256(string text, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }


    // ===================== NEW: Send Razorpay Payment Link (no frontend page) =====================
    [HttpPost("send-razor-payment-link/{interviewId:int}")]
    public async Task<IActionResult> SendRazorPaymentLink(int interviewId)
    {
        try
        {
            var interview = await _context.Interviews
                .Include(i => i.Applicant)
                    .ThenInclude(a => a.School)
                .FirstOrDefaultAsync(i => i.InterviewId == interviewId);

            if (interview == null)
                return NotFound(new { message = "Interview not found." });

            var applicant = interview.Applicant;
            var school = applicant?.School;

            if (applicant == null || school == null)
                return BadRequest(new { message = "Applicant or School not found." });

            if (applicant.ApplicationStatus != ApplicationStatus.Pass)
                return BadRequest(new { message = "Only passed applicants can receive payment link." });

            if (!string.IsNullOrWhiteSpace(applicant.AdmissionFeePaymentId))
                return BadRequest(new { message = "Admission fee already paid." });

            // Admission fee configured
            var amount = _configuration.GetValue<decimal>("AppSettings:AdmissionFeeAmount", 50000m);
            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);

            // Choose one primary email for Razorpay payment link's customer section (optional)
            var primaryEmail = GetDistinctContactEmails(applicant).FirstOrDefault()
                               ?? (string.IsNullOrWhiteSpace(applicant.Email) || applicant.Email == "N/A"
                                   ? null
                                   : applicant.Email);

            var paymentLinkOptions = new Dictionary<string, object>
            {
                ["amount"] = (int)(amount * 100m),
                ["currency"] = "INR",
                ["description"] = "Admission Fee",
                ["reference_id"] = $"ADM-{applicant.ApplicantId}-{DateTime.Now:yyyyMMddHHmmss}",
                ["notes"] = new Dictionary<string, string>
                {
                    ["applicantId"] = applicant.ApplicantId.ToString(),
                    ["interviewId"] = interviewId.ToString(),
                    ["feeType"] = "ADMISSION_FEE"
                },
                // We send our own email, so disable Razorpay notifications (optional)
                ["notify"] = new Dictionary<string, object>
                {
                    ["sms"] = false,
                    ["email"] = false
                }
            };

            if (!string.IsNullOrWhiteSpace(primaryEmail))
            {
                paymentLinkOptions["customer"] = new Dictionary<string, object>
                {
                    ["email"] = primaryEmail
                };
            }

            PaymentLink paymentLink;
            try
            {
                paymentLink = client.PaymentLink.Create(paymentLinkOptions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create payment link.", error = ex.Message });
            }

            var paymentLinkId = paymentLink["id"].ToString();
            var paymentShortUrl = paymentLink["short_url"].ToString();

            // Persist pending state on Applicant (store payment link id in AdmissionFeeOrderId)
            applicant.AdmissionFeeOrderId = paymentLinkId;
            applicant.AdmissionFeeAmount = amount;
            applicant.AdmissionFeePaymentStatus = "Pending";
            applicant.AdmissionFeePaymentDate = DateTime.Now;
            _context.Applicants.Update(applicant);
            await _context.SaveChangesAsync();

            // Send email to all distinct father/mother/guardian emails
            var recipients = GetDistinctContactEmails(applicant);
            if (!recipients.Any())
                return BadRequest(new { message = "No valid parent/guardian email addresses." });

            var failures = new List<string>();
            foreach (var to in recipients)
            {
                try
                {
                    var email = new EmailRequest
                    {
                        FromEmail = school.Email ?? "noreply@school.local",
                        FromName = school.SchoolName,
                        ToEmail = to,
                        Subject = $"Admission Fee Payment Link - {school.SchoolName}",
                        IsHtml = true,
                        Body = $@"
                        <p>Dear Parent/Guardian,</p>
                        <p>Please complete the admission fee payment for <strong>{applicant.FirstName} {applicant.LastName}</strong> (Applicant ID: {applicant.ApplicantId}).</p>
                        <p><strong>Amount:</strong> ₹{amount:N0}</p>
                        <p style='text-align:center;margin:28px;'>
                            <a href='{paymentShortUrl}'
                               style='background:#28a745;color:#fff;padding:14px 26px;text-decoration:none;
                                      border-radius:5px;font-weight:bold;'>
                                PAY ADMISSION FEE
                            </a>
                        </p>
                        <p>This secure Razorpay link will allow you to complete the payment directly.</p>
                        <p>Contact: {school.MobileNumber ?? "N/A"}</p>
                        <p>Regards,<br><strong>{school.SchoolName} Admission Team</strong></p>
                        <p style='font-size:12px;color:#6c757d;margin-top:16px;'>Powered by Edship Technologies Pvt Ltd</p>"
                    };
                    await _emailService.SendEmailAsync(email);
                }
                catch (Exception ex)
                {
                    failures.Add($"{to}: {ex.Message}");
                }
            }

            if (failures.Any())
                return Ok(new
                {
                    message = "Payment link created. Some emails failed.",
                    paymentLinkId,
                    paymentShortUrl,
                    emailFailures = failures
                });

            return Ok(new
            {
                message = "Payment link created and sent successfully.",
                paymentLinkId,
                paymentShortUrl
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // Set this URL in Razorpay Dashboard Webhook settings:
    [HttpPost("payment-link-webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> PaymentLinkWebhook()
    {
        _logger.LogInformation("Webhook API Called");

        try
        {
            // Read raw body
            Request.EnableBuffering();
            using var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);

            var payload = await reader.ReadToEndAsync();
            Request.Body.Position = 0;

            _logger.LogInformation("Received payload: {Payload}", payload);

            // Read signature
            var signature = Request.Headers["X-Razorpay-Signature"].ToString();
            _logger.LogInformation("Received Signature: {Signature}", signature);

            if (string.IsNullOrEmpty(payload))
            {
                _logger.LogWarning("Empty payload received.");
                return BadRequest(new { message = "Empty payload." });
            }

            // Verify signature
            if (!VerifyWebhookSignature(payload, signature))
            {
                _logger.LogWarning("Invalid Webhook Signature");
                return Unauthorized(new { message = "Invalid webhook signature." });
            }

            _logger.LogInformation("Signature verified successfully.");

            var json = JsonSerializer.Deserialize<RazorpayWebhookEvent>(
                payload,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (json == null)
            {
                _logger.LogWarning("Payload could not be deserialized.");
                return BadRequest(new { message = "Invalid JSON." });
            }

            var eventType = json?.EventType ?? string.Empty;
            if (string.IsNullOrEmpty(eventType))
            {
                _logger.LogWarning("Event type missing in webhook.");
                return BadRequest(new { message = "Invalid event type." });
            }

            _logger.LogInformation("Webhook event type: {EventType}", eventType);

            if (eventType.ToLowerInvariant() == "payment.captured")
            {
                _logger.LogInformation("Processing payment.captured event");

                var paymentEntity = json?.payload?.payment?.entity;
                if (paymentEntity == null)
                {
                    _logger.LogWarning("payment.entity is null in payload");
                    return Ok();
                }

                string paymentId = paymentEntity.id;
                string method = paymentEntity.method;
                string status = paymentEntity.status;
                string orderId = paymentEntity.order_id;

                string? applicantIdFromNotes = string.Empty;

                paymentEntity.notes?.TryGetValue("applicantId", out applicantIdFromNotes);

                _logger.LogInformation(
                    "PaymentId: {PaymentId}, OrderId: {OrderId}, Status: {Status}, ApplicantId: {ApplicantId}",
                    paymentId, orderId, status, applicantIdFromNotes
                );

                // Update applicant in DB
                if (!string.IsNullOrEmpty(applicantIdFromNotes) && status == "captured")
                {
                    var applicant = await _context.Applicants
                        .FirstOrDefaultAsync(a => a.ApplicantId == Convert.ToInt32(applicantIdFromNotes));

                    if (applicant == null)
                    {
                        _logger.LogWarning("No applicant found for webhook. LinkId = {LinkId}", orderId);
                    }
                    else
                    {
                        _logger.LogInformation("Applicant found for event: {ApplicantId}", applicant.ApplicantId);

                        applicant.AdmissionFeePaymentId = paymentId;
                        applicant.AdmissionFeePaymentStatus = "Captured";
                        applicant.AdmissionFeePaymentMethod = method;
                        applicant.AdmissionFeePaymentDate = DateTime.Now;

                        _context.Applicants.Update(applicant);
                        await _context.SaveChangesAsync();

                        _logger.LogInformation("Applicant marked as captured in DB");
                    }
                }
            }

            _logger.LogInformation("Webhook processed successfully.");
            return Ok(new { message = "Webhook processed." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in Razorpay webhook");
            return StatusCode(500, new { message = "Webhook error", error = ex.Message });
        }
    }


    // ===================== Helpers =====================
    private static IEnumerable<string> GetDistinctContactEmails(Applicants a)
    {
        return new[]
        {
            a.FatherEmailAddress,
            a.MotherEmailAddress,
            a.GuardianEmailAddress
        }
        .Where(e => !string.IsNullOrWhiteSpace(e) && !e.Equals("N/A", StringComparison.OrdinalIgnoreCase))
        .Select(e => e.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
    }

    private bool VerifyWebhookSignature(string payload, string headerSignature)
    {
        var secret = _razorpaySettings.WebhookSecret;
        if (string.IsNullOrWhiteSpace(secret) || string.IsNullOrWhiteSpace(headerSignature))
            return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var expected = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        return expected == headerSignature.ToLowerInvariant();
    }

    [HttpPost("convert-to-student-and-send-credentials")]
    public async Task<IActionResult> ConvertToStudentAndSendCredentials([FromBody] ConvertApplicantToStudentDTO dto)
    {
        var errors = new List<string>();
        var warnings = new List<string>();

        try
        {
            // 1) Load applicant and ensure payment captured
            var applicant = await _context.Applicants
                .Include(a => a.School)
                .FirstOrDefaultAsync(a => a.ApplicantId == dto.ApplicantId && !a.IsDeleted);

            if (applicant == null)
                return NotFound(new { message = "Applicant not found." });

            var paid = string.Equals(applicant.AdmissionFeePaymentStatus, "captured", StringComparison.OrdinalIgnoreCase);
            if (!paid)
                return BadRequest(new { message = "Admission fee not captured yet. Conversion not allowed." });

            // 2) Check if student already exists
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s =>
                    s.FirstName == applicant.FirstName &&
                    s.LastName == applicant.LastName &&
                    s.dob == DateOnly.FromDateTime(applicant.DOB.ToDateTime(TimeOnly.MinValue)) &&
                    s.SchoolId == applicant.SchoolId);

            Student? student = existingStudent;
            bool studentAlreadyExisted = existingStudent != null;
            ConvertApplicantToStudentResponseDTO? convertResponse = null;

            if (!studentAlreadyExisted)
            {
                // Try to convert applicant to student using repository
                try
                {
                    convertResponse = await _interviewRepo.ConvertApplicantToStudentAsync(dto);

                    if (!convertResponse.Success && convertResponse.Student == null)
                    {
                        errors.Add($"Failed to create student: {convertResponse.Message}");
                        return BadRequest(new
                        {
                            message = "Failed to create student record",
                            errors,
                            details = convertResponse.Message
                        });
                    }

                    // repo returned a DTO (StudentDetailsDTO). Load the actual Student entity from DB.
                    if (convertResponse.Student != null)
                    {
                        student = await _context.Students
                            .FirstOrDefaultAsync(s => s.StudentId == convertResponse.Student.StudentId);
                    }
                }
                catch (Exception convEx)
                {
                    errors.Add($"Student conversion error: {convEx.Message}");
                    return StatusCode(500, new
                    {
                        message = "Failed to convert applicant to student",
                        errors,
                        exception = convEx.Message
                    });
                }
            }
            else
            {
                warnings.Add("Student already exists, will ensure parent account exists...");
            }

            // 3) Ensure we have a valid student
            if (student == null)
            {
                errors.Add("Student object is null after conversion/lookup");
                return StatusCode(500, new
                {
                    message = "Student record not accessible",
                    errors
                });
            }

            // 4) Get parent emails and determine primary email
            var parentEmails = GetDistinctContactEmails(applicant);
            var primaryEmail = parentEmails.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(primaryEmail))
            {
                errors.Add("No valid parent email address found");
                return Ok(new
                {
                    message = "Student created but no parent email available",
                    studentId = student.StudentId,
                    studentCreated = true,
                    parentCreated = false,
                    credentialsSent = false,
                    errors,
                    warnings
                });
            }

            // 5) Check if parent exists and create if needed
            Parent? parent = null;
            var userManager = HttpContext.RequestServices.GetRequiredService<UserManager<Applicationuser>>();
            bool parentNewlyCreated = false;
            string parentPassword = $"Parent@{DateTime.Now.Year}";

            try
            {
                // Check if parent already exists
                parent = await _context.Users
                    .OfType<Parent>()
                    .FirstOrDefaultAsync(p => p.Email == primaryEmail || p.UserName == primaryEmail);

                if (parent == null)
                {
                    warnings.Add("Parent account not found, creating new parent account...");

                    // Determine parent relation
                    string relation = "Guardian";
                    string firstName = "Parent";
                    string phoneNumber = applicant.Mobile;

                    if (!string.IsNullOrEmpty(applicant.FatherName))
                    {
                        relation = "Father";
                        firstName = applicant.FatherName;
                        phoneNumber = applicant.FatherMobileNumber ?? applicant.Mobile;
                    }
                    else if (!string.IsNullOrEmpty(applicant.MotherName))
                    {
                        relation = "Mother";
                        firstName = applicant.MotherName;
                        phoneNumber = applicant.MotherMobileNumber ?? applicant.Mobile;
                    }
                    else if (!string.IsNullOrEmpty(applicant.GuardianFirstName))
                    {
                        relation = "Guardian";
                        firstName = applicant.GuardianFirstName;
                        phoneNumber = applicant.GuardianMobileNumber ?? applicant.Mobile;
                    }

                    parent = new Parent
                    {
                        UserName = primaryEmail,
                        Email = primaryEmail,
                        EmailConfirmed = true,
                        FirstName = firstName,
                        LastName = applicant.LastName,
                        PhoneNumber = phoneNumber,
                        relation = relation,
                        SchoolId = student.SchoolId??0,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false
                        // Note: Parent (Applicationuser) does not have IsActive / CreatedOn properties in current model.
                    };

                    var createResult = await userManager.CreateAsync(parent, parentPassword);

                    if (!createResult.Succeeded)
                    {
                        errors.Add($"Failed to create parent account: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                        parent = null;
                    }
                    else
                    {
                        await userManager.AddToRoleAsync(parent, "Parent");
                        parentNewlyCreated = true;
                        warnings.Add($"Parent account created successfully with email: {primaryEmail}");
                    }
                }
                else
                {
                    warnings.Add($"Parent account already exists with email: {parent.Email}");

                    // Reset password for existing parent
                    var token = await userManager.GeneratePasswordResetTokenAsync(parent);
                    var resetResult = await userManager.ResetPasswordAsync(parent, token, parentPassword);

                    if (!resetResult.Succeeded)
                    {
                        errors.Add($"Failed to reset parent password: {string.Join(", ", resetResult.Errors.Select(e => e.Description))}");
                    }
                }
            }
            catch (Exception parentEx)
            {
                errors.Add($"Parent creation/lookup error: {parentEx.Message}");
            }

            // 6) Create parent-student relationship if parent exists
            bool relationshipCreated = false;
            if (parent != null)
            {
                try
                {
                    // Check and create ParentStudent relationship
                    var existingRelation = await _context.ParentStudents
                        .FirstOrDefaultAsync(ps => ps.ParentId == parent.Id && ps.StudentId == student.StudentId);

                    if (existingRelation == null)
                    {
                        var parentStudent = new ParentStudent
                        {
                            ParentId = parent.Id,
                            StudentId = student.StudentId
                            // ParentStudent class doesn't have CreatedOn in current model
                        };
                        _context.ParentStudents.Add(parentStudent);
                        relationshipCreated = true;
                        warnings.Add("Parent-student relationship created");
                    }
                    else
                    {
                        warnings.Add("Parent-student relationship already exists");
                    }

                    // Check and create StudentParentLoginSetting
                    var existingLoginSetting = await _context.StudentParentLoginSettings
                        .FirstOrDefaultAsync(spl => spl.StudentId == student.StudentId);

                    if (existingLoginSetting == null)
                    {
                        var loginSetting = new StudentParentLoginSetting
                        {
                            StudentId = student.StudentId,
                            SendLoginCredentials = true,
                            NotifyBy = NotificationOption.Email,
                            CreatedAt = DateTime.Now
                            // Model does not include ParentId or IsActive — parent linkage is via ParentStudent table
                        };
                        _context.StudentParentLoginSettings.Add(loginSetting);
                        warnings.Add("Student parent login setting created");
                    }
                    else
                    {
                        // ensure the setting enables sending credentials
                        existingLoginSetting.SendLoginCredentials = true;
                        existingLoginSetting.UpdatedAt = DateTime.Now;
                        _context.StudentParentLoginSettings.Update(existingLoginSetting);
                        warnings.Add("Student parent login setting updated");
                    }

                    await _context.SaveChangesAsync();
                }
                catch (Exception relEx)
                {
                    errors.Add($"Failed to create/update parent-student relationship: {relEx.Message}");
                }
            }

            // 7) Send credentials
            SendCredentialsResponseDTO? credsResult = null;
            if (parent != null)
            {
                try
                {
                    // Send credentials using repository method
                    credsResult = await _interviewRepo.SendStudentCredentialsAsync(new SendCredentialsDTO
                    {
                        StudentId = student.StudentId,
                        ParentEmail = parent.Email
                    });

                    if (!credsResult.Success)
                    {
                        // If repository method fails, try sending directly
                        warnings.Add("Primary credential sending failed, attempting direct email...");

                        var school = applicant.School;
                        if (school != null)
                        {
                            var emailRequest = new EmailRequest
                            {
                                FromEmail = school.Email ?? "noreply@edship.in",
                                FromName = school.SchoolName,
                                ToEmail = parent.Email,
                                Subject = $"Parent Login Credentials - {school.SchoolName}",
                                IsHtml = true,
                                Body = $@"
                        <p>Dear {parent.FirstName} {parent.LastName},</p>
                        <p>Your parent account has been created for accessing your child's information at {school.SchoolName}.</p>
                        <p><strong>Student Name:</strong> {student.FirstName} {student.LastName}<br>
                        <strong>Student Code:</strong> {student.StudentCodePrefix}{student.StudentCodeNumber}</p>
                        <p><strong>Parent Login Details:</strong><br>
                        <strong>Username:</strong> {parent.Email}<br>
                        <strong>Password:</strong> {parentPassword}</p>
                        <p>Please change your password after first login.</p>
                        <p>Regards,<br>{school.SchoolName}</p>"
                            };

                            await _emailService.SendEmailAsync(emailRequest);

                            credsResult = new SendCredentialsResponseDTO
                            {
                                Success = true,
                                Message = "Credentials sent via direct email",
                                EmailSentTo = parent.Email,
                                IsNewPassword = true
                            };
                        }
                    }
                }
                catch (Exception credEx)
                {
                    errors.Add($"Credential sending error: {credEx.Message}");
                    credsResult = new SendCredentialsResponseDTO
                    {
                        Success = false,
                        Message = credEx.Message,
                        EmailSentTo = parent?.Email
                    };
                }
            }
            else
            {
                errors.Add("Cannot send credentials - parent account not available");
            }

            // 8) Log email attempt
            try
            {
                if (applicant.School != null && credsResult != null)
                {
                    var emailLog = new EmailServiceLog
                    {
                        FromEmail = applicant.School.Email ?? "noreply@edship.in",
                        Role = "Parent",
                        ToEmail = credsResult.EmailSentTo ?? primaryEmail ?? "Unknown",
                        Description = credsResult.Message ?? "Credential sending attempted",
                        IsFail = !credsResult.Success,
                        IsSent = credsResult.Success,
                        SendAt = DateTime.Now
                    };
                    _context.EmailServiceLogs.Add(emailLog);
                    await _context.SaveChangesAsync();
                }
            }
            catch
            {
                // Swallow logging errors
            }

            // 9) Return comprehensive response
            bool overallSuccess = student != null && parent != null && (credsResult?.Success ?? false);

            return Ok(new
            {
                success = overallSuccess,
                message = overallSuccess
                    ? "Student and parent account processed successfully with credentials sent"
                    : errors.Any()
                        ? "Process completed with errors - check details"
                        : "Process completed with warnings - check details",
                studentDetails = new
                {
                    studentId = student?.StudentId,
                    studentCode = student != null ? $"{student.StudentCodePrefix}{student.StudentCodeNumber}" : null,
                    studentName = student != null ? $"{student.FirstName} {student.LastName}" : null,
                    studentCreated = student != null,
                    alreadyExisted = studentAlreadyExisted
                },
                parentDetails = new
                {
                    parentId = parent?.Id,
                    parentEmail = parent?.Email,
                    parentName = parent != null ? $"{parent.FirstName} {parent.LastName}" : null,
                    parentCreated = parent != null,
                    newlyCreated = parentNewlyCreated,
                    relation = parent?.relation,
                    relationshipCreated = relationshipCreated
                },
                credentialsDetails = new
                {
                    sent = credsResult?.Success ?? false,
                    emailSentTo = credsResult?.EmailSentTo,
                    message = credsResult?.Message,
                    temporaryPassword = parentNewlyCreated ? "Parent@[CurrentYear]" : "Password reset to: Parent@[CurrentYear]"
                },
                errors = errors.Any() ? errors : null,
                warnings = warnings.Any() ? warnings : null,
                repositoryResponse = convertResponse != null ? new
                {
                    convertResponse.Success,
                    convertResponse.Message,
                    convertResponse.ParentAccountCreated,
                    convertResponse.ParentAccountDetails
                } : null
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Unexpected error during conversion and credential dispatch",
                error = ex.Message,
                stackTrace = ex.StackTrace,
                errors
            });
        }
    }

}
