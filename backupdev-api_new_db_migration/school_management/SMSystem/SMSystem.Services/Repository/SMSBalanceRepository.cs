using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SMSBalanceDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class SMSBalanceRepository : ISMSBalanceRepository
    {
        private readonly ApplicationDbContext _context;

        public SMSBalanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SMSBalance?> GetBalanceBySchoolIdAsync(int schoolId)
        {
            return await _context.SMSBalances
                .Include(s => s.School)
                .FirstOrDefaultAsync(s => s.SchoolId == schoolId);
        }

        public async Task<int> GetAvailableBalanceAsync(int schoolId)
        {
            var balance = await GetBalanceBySchoolIdAsync(schoolId);
            return balance?.AvailableBalance ?? 0;
        }

        public async Task<SMSDebitResponseDTO> DebitSMSAsync(DebitSMSDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Get or create SMS balance for the school
                var balance = await GetBalanceBySchoolIdAsync(dto.SchoolId);
                
                if (balance == null)
                {
                    return new SMSDebitResponseDTO
                    {
                        Success = false,
                        Message = "SMS balance not found for this school. Please recharge first.",
                        QuantityDebited = 0,
                        RemainingBalance = 0,
                        DebitedAt = DateTime.UtcNow
                    };
                }

                // Check if sufficient balance
                if (balance.AvailableBalance < dto.Quantity)
                {
                    return new SMSDebitResponseDTO
                    {
                        Success = false,
                        Message = $"Insufficient SMS balance. Available: {balance.AvailableBalance}, Required: {dto.Quantity}",
                        QuantityDebited = 0,
                        RemainingBalance = balance.AvailableBalance,
                        DebitedAt = DateTime.UtcNow
                    };
                }

                // Debit the SMS
                balance.TotalUsed += dto.Quantity;
                balance.AvailableBalance -= dto.Quantity;
                balance.LastUsedDate = DateTime.UtcNow;
                balance.LastModifiedDate = DateTime.UtcNow;

                _context.SMSBalances.Update(balance);

                // Create usage log
                var usageLog = new SMSUsageLog
                {
                    SchoolId = dto.SchoolId,
                    SMSBalanceId = balance.Id,
                    QuantityUsed = dto.Quantity,
                    Purpose = dto.Purpose,
                    RecipientType = dto.RecipientType,
                    RecipientId = dto.RecipientId,
                    MessageContent = dto.MessageContent,
                    IsSuccess = true,
                    CreatedDate = DateTime.UtcNow
                };

                await _context.SMSUsageLogs.AddAsync(usageLog);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new SMSDebitResponseDTO
                {
                    Success = true,
                    Message = $"Successfully debited {dto.Quantity} SMS.",
                    QuantityDebited = dto.Quantity,
                    RemainingBalance = balance.AvailableBalance,
                    UsageLogId = usageLog.Id,
                    DebitedAt = usageLog.CreatedDate
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                // Log failed attempt
                try
                {
                    var failedLog = new SMSUsageLog
                    {
                        SchoolId = dto.SchoolId,
                        QuantityUsed = dto.Quantity,
                        Purpose = dto.Purpose,
                        RecipientType = dto.RecipientType,
                        RecipientId = dto.RecipientId,
                        MessageContent = dto.MessageContent,
                        IsSuccess = false,
                        ErrorMessage = ex.Message,
                        CreatedDate = DateTime.UtcNow
                    };
                    await _context.SMSUsageLogs.AddAsync(failedLog);
                    await _context.SaveChangesAsync();
                }
                catch { }

                return new SMSDebitResponseDTO
                {
                    Success = false,
                    Message = $"Error debiting SMS: {ex.Message}",
                    QuantityDebited = 0,
                    RemainingBalance = 0,
                    DebitedAt = DateTime.UtcNow
                };
            }
        }

        public async Task<bool> RechargeSMSAsync(int schoolId, int quantity)
        {
            var balance = await GetBalanceBySchoolIdAsync(schoolId);

            if (balance == null)
            {
                // Create new balance record
                balance = new SMSBalance
                {
                    SchoolId = schoolId,
                    TotalRecharged = quantity,
                    TotalUsed = 0,
                    AvailableBalance = quantity,
                    LastRechargeDate = DateTime.UtcNow,
                    CreatedDate = DateTime.UtcNow
                };
                await _context.SMSBalances.AddAsync(balance);
            }
            else
            {
                // Update existing balance
                balance.TotalRecharged += quantity;
                balance.AvailableBalance += quantity;
                balance.LastRechargeDate = DateTime.UtcNow;
                balance.LastModifiedDate = DateTime.UtcNow;
                _context.SMSBalances.Update(balance);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SMSUsageLog>> GetUsageHistoryAsync(int schoolId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.SMSUsageLogs
                .Include(s => s.School)
                .Where(s => s.SchoolId == schoolId);

            if (fromDate.HasValue)
                query = query.Where(s => s.CreatedDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(s => s.CreatedDate <= toDate.Value);

            return await query
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();
        }
    }
}