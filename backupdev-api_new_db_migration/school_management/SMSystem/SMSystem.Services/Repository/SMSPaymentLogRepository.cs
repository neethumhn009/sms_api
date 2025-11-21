using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SMSPaymentLogDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.EmailService;

namespace SMSystem.Services.Repository
{
    public class SMSPaymentLogRepository : ISMSPaymentLogRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ISMSBalanceRepository _smsBalanceRepository;


        public SMSPaymentLogRepository(ApplicationDbContext context, IEmailService emailService ,ISMSBalanceRepository smsBalanceRepository)

        {
            _context = context;
            _emailService = emailService;
            _smsBalanceRepository = smsBalanceRepository;

        }

        public async Task<SMSPaymentLog> CreateAsync(SMSPaymentLog entity)
        {
            entity.CreatedDate = DateTime.UtcNow;
            await _context.SMSPaymentLog.AddAsync(entity);
            await _context.SaveChangesAsync();
            
            // Load navigation properties
            await _context.Entry(entity)
                .Reference(s => s.School)
                .LoadAsync();
            await _context.Entry(entity)
                .Reference(s => s.AcademicYear)
                .LoadAsync();

            // Auto-recharge SMS balance
            await _smsBalanceRepository.RechargeSMSAsync(entity.SchoolId.Value, entity.SMSQuantity);

            // Send email notification to school
            if (entity.School != null && !string.IsNullOrEmpty(entity.School.Email))
            {
                await SendPaymentConfirmationEmailAsync(entity);
            }

            return entity;
        }

        private async Task SendPaymentConfirmationEmailAsync(SMSPaymentLog paymentLog)
        {
            try
            {
                var school = paymentLog.School;
                var academicYear = paymentLog.AcademicYear;

                var emailContent = new EmailRequest
                {
                    FromEmail = "noreply@edship.in",
                    FromName = "SMS Payment System",
                    Subject = $"SMS Payment Confirmed - {school.SchoolName}",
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
        .payment-details {{ background: white; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #28a745; }}
        .info-box {{ background: #e7f3ff; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #007bff; }}
        .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Payment Confirmed!</h1>
        </div>
        
        <div class=""content"">
            <div class=""success-icon"">&#10004;</div>
            
            <p>Dear <strong>{school.SchoolName}</strong>,</p>
            
            <p>Your SMS payment has been successfully confirmed and processed.</p>
            
            <div class=""payment-details"">
                <h3>Payment Details:</h3>
                <p><strong>Payment ID:</strong> {paymentLog.PaymentCaptureId ?? "N/A"}</p>
                <p><strong>Amount:</strong> Rs. {paymentLog.Amount:N2}</p>
                <p><strong>SMS Quantity:</strong> {paymentLog.SMSQuantity:N0} SMS</p>
                <p><strong>Payment Method:</strong> {paymentLog.PaymentMethod ?? "N/A"}</p>
                <p><strong>Academic Year:</strong> {(academicYear != null ? $"{academicYear.StartDate:dd-MM-yyyy} - {academicYear.EndDate:dd-MM-yyyy}" : "N/A")}</p>
                <p><strong>Payment Date:</strong> {paymentLog.CreatedDate:dd MMMM yyyy, hh:mm tt}</p>
                <p><strong>Status:</strong> <span style=""color: #28a745; font-weight: bold;"">CONFIRMED</span></p>
            </div>
            
            <div class=""info-box"">
                <h3>SMS Credit Information</h3>
                <p><strong>Your SMS credits ({paymentLog.SMSQuantity:N0}) will be reflected in your account soon.</strong></p>
                <p>Typical processing time: <strong>Within 24 hours</strong></p>
                <p>You will receive a notification once the credits are added to your account.</p>
            </div>
            
            <h3>What's Next?</h3>
            <ul>
                <li>Your SMS credits will be updated automatically</li>
                <li>You can check your current balance in the school portal</li>
                <li>A confirmation notification will be sent once credits are added</li>
                <li>Keep this email as proof of payment</li>
            </ul>
            
            <p>If you have any questions or concerns regarding this payment, please contact our support team:</p>
            <p><strong>Phone:</strong> {school.MobileNumber ?? "Contact Support"}<br>
               <strong>Email:</strong> support@edship.in</p>
            
            <p>Thank you for using our SMS service!</p>
        </div>
        
        <div class=""footer"">
            <p>This is an automated notification email.</p>
            <p>&copy; {DateTime.Now.Year} SMS Payment System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>",
                    IsHtml = true,
                    ToEmail = school.Email
                };

                await _emailService.SendEmailAsync(emailContent);

                // Log the email
                var emailLog = new EmailServiceLog
                {
                    FromEmail = "noreply@edship.in",
                    Role = "School",
                    ToEmail = school.Email,
                    Description = $"SMS payment confirmation email sent for payment ID: {paymentLog.PaymentCaptureId}, Quantity: {paymentLog.SMSQuantity}",
                    IsFail = false,
                    IsSent = true,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(emailLog);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log email failure but don't fail the payment creation
                var errorLog = new EmailServiceLog
                {
                    FromEmail = "noreply@edship.in",
                    Role = "School",
                    ToEmail = paymentLog.School?.Email ?? "Unknown",
                    Description = $"Failed to send SMS payment confirmation email: {ex.Message}",
                    IsFail = true,
                    IsSent = false,
                    SendAt = DateTime.Now
                };
                _context.EmailServiceLogs.Add(errorLog);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<SMSPaymentLog?> GetByIdAsync(int id)
        {
            return await _context.SMSPaymentLog
                .Include(s => s.School)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<SMSPaymentLog>> GetAllAsync(SMSPaymentLogFilterDTO? filter = null)
        {
            var query = _context.SMSPaymentLog
                .Include(s => s.School)
                .Include(s => s.AcademicYear)
                .AsQueryable();

            if (filter != null)
            {
                if (filter.SchoolId.HasValue)
                    query = query.Where(s => s.SchoolId == filter.SchoolId.Value);

                if (filter.AcademicyearId.HasValue)
                    query = query.Where(s => s.AcademicyearId == filter.AcademicyearId.Value);

                if (!string.IsNullOrEmpty(filter.PaymentMethod))
                    query = query.Where(s => s.PaymentMethod == filter.PaymentMethod);

                if (filter.FromDate.HasValue)
                    query = query.Where(s => s.CreatedDate >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(s => s.CreatedDate <= filter.ToDate.Value);

                if (filter.MinAmount.HasValue)
                    query = query.Where(s => s.Amount >= filter.MinAmount.Value);

                if (filter.MaxAmount.HasValue)
                    query = query.Where(s => s.Amount <= filter.MaxAmount.Value);

                if (filter.MinSMSQuantity.HasValue)
                    query = query.Where(s => s.SMSQuantity >= filter.MinSMSQuantity.Value);

                if (filter.MaxSMSQuantity.HasValue)
                    query = query.Where(s => s.SMSQuantity <= filter.MaxSMSQuantity.Value);
            }

            return await query
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(int id, SMSPaymentLog entity)
        {
            var existingEntity = await _context.SMSPaymentLog.FindAsync(id);
            if (existingEntity == null)
                return false;

            existingEntity.PaymentCaptureId = entity.PaymentCaptureId;
            existingEntity.Amount = entity.Amount;
            existingEntity.PaymentMethod = entity.PaymentMethod;
            existingEntity.SMSQuantity = entity.SMSQuantity;
            existingEntity.SchoolId = entity.SchoolId;
            existingEntity.AcademicyearId = entity.AcademicyearId;
            existingEntity.LastModifiedDate = DateTime.UtcNow;

            _context.SMSPaymentLog.Update(existingEntity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.SMSPaymentLog.FindAsync(id);
            if (entity == null)
                return false;

            _context.SMSPaymentLog.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SMSPaymentLog>> GetBySchoolIdAsync(int schoolId)
        {
            return await _context.SMSPaymentLog
                .Include(s => s.School)
                .Include(s => s.AcademicYear)
                .Where(s => s.SchoolId == schoolId)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<SMSPaymentLog>> GetByAcademicYearIdAsync(int academicYearId)
        {
            return await _context.SMSPaymentLog
                .Include(s => s.School)
                .Include(s => s.AcademicYear)
                .Where(s => s.AcademicyearId == academicYearId)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalAmountBySchoolAsync(int schoolId, int? academicYearId = null)
        {
            var query = _context.SMSPaymentLog.Where(s => s.SchoolId == schoolId);

            if (academicYearId.HasValue)
                query = query.Where(s => s.AcademicyearId == academicYearId.Value);

            return await query.SumAsync(s => s.Amount);
        }

        public async Task<int> GetTotalSMSQuantityBySchoolAsync(int schoolId, int? academicYearId = null)
        {
            var query = _context.SMSPaymentLog.Where(s => s.SchoolId == schoolId);

            if (academicYearId.HasValue)
                query = query.Where(s => s.AcademicyearId == academicYearId.Value);

            return await query.SumAsync(s => s.SMSQuantity);
        }
    }
}