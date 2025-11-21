using iTextSharp.text.log;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NuGet.Protocol.Core.Types;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeAssignmentDTO;
using SMSystem.Entity.ModelDTO.FeePaymentDTO;
using SMSystem.Entity.ModelDTO.OrderDetailsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class FeePaymentRepository : IFeePaymentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly RazorpaySettings _razorpaySettings;
        private readonly ILogger<FeePaymentRepository> _logger;


        public FeePaymentRepository(ApplicationDbContext context,
            IOptions<RazorpaySettings> razorpaySettings,
            ILogger<FeePaymentRepository> logger)
        {
            _context = context;
            _razorpaySettings = razorpaySettings.Value;
            _logger = logger;
        }



        /*private async Task<decimal> CalculateAmountPaidAsync(int studentId, int? classId)
        {
            // Load student with assignments
            var student = await _context.Students
                .Include(s => s.AssignmentStudents)
                    .ThenInclude(a => a.FeeAssignment)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            // Load class with fee structures
            var classEntity = await _context.Classes
                .Include(c => c.FeeStructures)
                .FirstOrDefaultAsync(c => c.ClassId == classId);

            if (student == null || classEntity == null)
                throw new Exception("Invalid StudentId or ClassId.");

            // Calculate student fee amount
            var studentAmount = student.AssignmentStudents
             .Where(a => !a.IsDeleted)
             .Sum(a => a.CategoryFeeAssignments
                 .Where(cfa => !cfa.IsDeleted)
                 .Sum(cfa => cfa.FeeCategory.Amount));


            // Calculate class fee amount
            var classAmount = classEntity.FeeStructures
                .Where(f => !f.IsDeleted)
                .Sum(f => f.AnnualFee);

            return studentAmount + classAmount;
        }*/





        /* public async Task<bool> DeleteAsync(int id)
         {
             var payment = await _context.FeePaymentSet
                 .Include(fp => fp.PaymentFeeCategories)
                 .FirstOrDefaultAsync(fp => fp.Id == id && !fp.IsDeleted);

             if (payment == null)
                 return false;

             // Mark main payment as deleted
             payment.IsDeleted = true;

             // Mark related fee categories as deleted
             foreach (var category in payment.PaymentFeeCategories)
             {
                 category.IsDeleted = true;
             }

             await _context.SaveChangesAsync();
             return true;
         }*/




        /* public async Task<IEnumerable<OtherFeePayment>> GetAllAsync(FeePaymentFilterDto filter)
         {
             var query = _context.OtherFeePaymentSet
                 //.Include(p => p.OrderDetails)
                 .Include(p => p.Student)
                 .ThenInclude(s => s.Class)
                 //.Include(p => p.StudentTermTutionFee)
                // .Include(p => p.CategoryFeeAssignment)
                    // .ThenInclude(pc => pc.FeeCategory)
                 .AsQueryable();

             if (filter != null)
             {
                *//* if (filter.FeeCategoryId.HasValue)
                     query = query.Where(p => p.CategoryFeeAssignment.FeeCategoryId == filter.FeeCategoryId.Value);

                 if (filter.ClassId.HasValue)
                     query = query.Where(p => p.Student.ClassId == filter.ClassId.Value);

                 if (filter.DivisionId.HasValue)
                     query = query.Where(p => p.Student.DivisionId == filter.DivisionId.Value);

                 if (filter.Frequency.HasValue)
                     query = query.Where(p => p.CategoryFeeAssignment.FeeCategory.Frequency == filter.Frequency.Value);

                 if (filter.Status.HasValue)
                     query = query.Where(p => p.PaymentStatus == filter.Status.Value);

                 if (filter.FromDate.HasValue)
                     query = query.Where(p => p.PaymentDate >= filter.FromDate.Value);

                 if (filter.ToDate.HasValue)
                     query = query.Where(p => p.PaymentDate <= filter.ToDate.Value);*//*
             }

             return *//*await*//* query*//*.OrderByDescending*//*(p => p.PaymentDate)*//*.ToListAsync();
         }*/
        /*if (feeType == FeeTypeEnum.OtherFee)
            {
                otherFee = await _context.CategoryFeeAssignmentSet
                    .Where(cfa => !cfa.IsDeleted
                                  && cfa.StudentFeeAssignment.FeeAssignment.SchoolId == schoolId
                                  && cfa.StudentFeeAssignment.FeeAssignment.AcademicYearId == academicYearId)
                    .SumAsync(cfa => (decimal?)cfa.FeeCategory.Amount ?? 0m);

                totalReceived += await _context.OtherFeeCategoryPaymentSet
                    .Where(p => p.OtherFeePayment.SchoolId == schoolId
                                && p.OtherFeePayment.AcademicYearId == academicYearId
                                && (p.PaymentStatus == FeePaymentStatus.Paid || p.PaymentStatus == FeePaymentStatus.Partial))
                    .SumAsync(p => (decimal?)p.TotalPaidAmount ?? 0m);

                // Unique Other Fee students
                totalStudents = await _context.OtherFeeCategoryPaymentSet
                    .Where(p => p.OtherFeePayment.SchoolId == schoolId
                                && p.OtherFeePayment.AcademicYearId == academicYearId)
                    .Select(p => p.OtherFeePayment.StudentId)
                    .Distinct()
                    .CountAsync();
            }

            var totalFee = termFee + otherFee;
            var pending = totalFee - totalReceived;
            if (pending < 0) pending = 0; // safeguard
*/



        public async Task<FeeStatsResponse> GetFeeStatsAsync(int schoolId, int academicYearId)
        {
            _logger.LogInformation(
                "Fetching overall fee stats for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                schoolId, academicYearId);

            // Get all active student fee transactions
            var transactions = await _context.StudentFeeTransactionHeaderSet
                .Where(t => t.SchoolId == schoolId
                            && t.AcademicYearId == academicYearId
                            && !t.IsDeleted)
                .ToListAsync();

            var students = await _context.Students.Where(s => s.SchoolId == schoolId && s.AcademicYearId == academicYearId && !s.IsDeleted).ToListAsync();

            if (!transactions.Any())
            {
                _logger.LogWarning("No fee transactions found for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}", schoolId, academicYearId);
                return new FeeStatsResponse
                {
                    TotalFee = 0,
                    TotalReceived = 0,
                    Pending = 0,
                    TotalStudents = 0
                };
            }

            // Calculate totals
            var totalFee = transactions.Sum(x => x.BaseAmount + (x.AdjustmentAmount ?? 0) + (x.FineAmount ?? 0));
            var totalReceived = transactions.Sum(x => x.PaidAmount ?? 0);
            var studentIds = students.Select(s => s.StudentId).ToHashSet();
            var totalStudents = transactions.Where(t => studentIds.Contains(t.StudentId)).Select(t => t.StudentId).Distinct().Count();


            // Pending = TotalFee - Received
            var pending = totalFee - totalReceived;
            if (pending < 0) pending = 0; // safeguard

            var result = new FeeStatsResponse
            {
                TotalFee = totalFee,
                TotalReceived = totalReceived,
                Pending = pending,
                TotalStudents = totalStudents
            };

            _logger.LogInformation(
                "Fee stats generated for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId} — TotalFee: {TotalFee}, Received: {TotalReceived}, Pending: {Pending}, Students: {Students}",
                schoolId, academicYearId, result.TotalFee, result.TotalReceived, result.Pending, result.TotalStudents);

            return result;
        }



        public async Task<string> CreateFeeOrderAsync(CreateFeePaymentDto paymentDto)
        {
            if (paymentDto == null)
                throw new ArgumentNullException(nameof(paymentDto));

            if (paymentDto.Assignments == null || !paymentDto.Assignments.Any())
                throw new ArgumentException("No fee assignments provided.");

            // 1. Validate outer total amount
            decimal totalAssignmentAmount = paymentDto.Assignments.Sum(a => a.Amount);
            if (paymentDto.Amount != totalAssignmentAmount)
                throw new InvalidOperationException(
                    $"Total amount ({paymentDto.Amount}) does not match sum of assignments ({totalAssignmentAmount}).");

            // 2. Validate each assignment's amount with transaction
            foreach (var assign in paymentDto.Assignments)
            {
                var transaction = await _context.StudentFeeTransactionHeaderSet
                    .FirstOrDefaultAsync(t => t.Id == assign.TransactionId);

                if (transaction == null)
                    throw new KeyNotFoundException($"Transaction {assign.TransactionId} not found.");

                decimal netAmount = transaction.NetAmount ?? 0m;
                decimal paidAmount = transaction.PaidAmount ?? 0m;
                decimal pendingAmount = netAmount - paidAmount;

                if (assign.Amount != pendingAmount)
                    throw new InvalidOperationException(
                        $"Assignment amount ({assign.Amount}) does not match pending amount ({pendingAmount}) for transaction {assign.TransactionId}.");
            }

            using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                string orderId;
                FeePayment feePayment;

                if (paymentDto.PaymentMethod == PaymentMethod.Cash ||
                    paymentDto.PaymentMethod == PaymentMethod.Card ||
                    paymentDto.PaymentMethod == PaymentMethod.BankTransfer ||
                    paymentDto.PaymentMethod == PaymentMethod.UPI)
                {
                    // Offline payment - generate local order ID
                    orderId = Guid.NewGuid().ToString();

                    feePayment = new FeePayment
                    {
                        PaymentId = orderId,
                        Amount = totalAssignmentAmount,
                        Currency = paymentDto.Currency,
                        PaymentMethod = paymentDto.PaymentMethod,
                        PaymentMethodDetails = paymentDto.PaymentMethodDetails,
                        PaymentStatus = FeePaymentStatus.Paid,
                        PaymentCaptureId = $"{paymentDto.PaymentMethod}-{orderId}",
                        PaymentDate = paymentDto.PaymentDate,
                        CreatedDate = DateTime.UtcNow
                    };

                    _context.FeePaymentSet.Add(feePayment);
                    await _context.SaveChangesAsync();

                    foreach (var assign in paymentDto.Assignments)
                    {
                        var transaction = await _context.StudentFeeTransactionHeaderSet
                            .FirstAsync(t => t.Id == assign.TransactionId);

                        // Update transaction
                        transaction.PaidAmount = (transaction.PaidAmount ?? 0m) + assign.Amount;
                        transaction.NetBalanceAmount = (transaction.NetAmount ?? 0m) - (transaction.PaidAmount ?? 0m);
                        transaction.PaymentStatus = transaction.NetBalanceAmount <= 0
                            ? FeePaymentStatus.Paid
                            : FeePaymentStatus.Partial;

                        transaction.PaymentId = feePayment.Id;
                    }

                    await _context.SaveChangesAsync();
                }
                else
                {// Online Payment (Razorpay)
                    var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);

                    var options = new Dictionary<string, object>
            {
                { "amount", totalAssignmentAmount * 100 }, // Razorpay in paise
                { "currency", paymentDto.Currency },
                { "payment_capture", 1 }
            };

                    var razorpayOrder = client.Order.Create(options);
                    orderId = razorpayOrder["id"].ToString();

                    foreach (var assign in paymentDto.Assignments)
                    {
                        // Create a separate payment for each assignment
                        var razorPayFeePayment = new FeePayment
                        {
                            PaymentId = orderId,  // Razorpay Order ID (same for all)
                            Amount = assign.Amount,
                            Currency = paymentDto.Currency,
                            PaymentMethod = paymentDto.PaymentMethod,
                            PaymentMethodDetails = paymentDto.PaymentMethodDetails,
                            PaymentStatus = FeePaymentStatus.Pending,
                            CreatedDate = DateTime.UtcNow
                        };

                        _context.FeePaymentSet.Add(razorPayFeePayment);
                        await _context.SaveChangesAsync();

                        // Link payment to the specific transaction
                        var transaction = await _context.StudentFeeTransactionHeaderSet
                            .FirstOrDefaultAsync(x => x.Id == assign.TransactionId);

                        if (transaction == null)
                            throw new Exception($"Transaction not found for TransactionId {assign.TransactionId}");

                        transaction.PaymentId = razorPayFeePayment.Id;
                    }

                    await _context.SaveChangesAsync();
                }

                await dbTransaction.CommitAsync();
                return orderId;
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> VerifyFeePaymentAsync(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                throw new ArgumentNullException(nameof(orderId));

            var feePayment = await _context.FeePaymentSet
                .Include(fp => fp.StudentFeeTransactionHeader)
                .FirstOrDefaultAsync(f => f.PaymentId == orderId);

            if (feePayment == null)
                return false;

            if (feePayment.PaymentStatus == FeePaymentStatus.Paid)
                return true;

            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);
            var razorpayOrder = client.Order.Fetch(orderId);

            if (razorpayOrder == null)
                return false;

            var payments = razorpayOrder.Payments();
            if (payments.Count == 0)
                return false;

            var payment = payments[0];
            if (payment["status"].ToString() != "captured")
                return false;

            // ✅ Update FeePayment
            feePayment.PaymentStatus = FeePaymentStatus.Paid;
            feePayment.PaymentCaptureId = payment["id"].ToString();
            feePayment.PaymentMethod = Enum.Parse<PaymentMethod>(payment["method"].ToString(), true);

            // ✅ Update linked transactions
            foreach (var trans in feePayment.StudentFeeTransactionHeader)
            {
                trans.PaidAmount += feePayment.Amount;
                trans.NetBalanceAmount = trans.NetAmount - trans.PaidAmount;
                trans.PaymentStatus = trans.NetBalanceAmount <= 0 ? FeePaymentStatus.Paid : FeePaymentStatus.Partial;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<FeePayment>> GetPaymentDetailsAsync(string orderId)
        {
            return await _context.FeePaymentSet
                .Where(fp => fp.PaymentId == orderId)
                .Include(fp => fp.StudentFeeTransactionHeader)
                .ToListAsync();
        }



        public async Task<StudentFeeTransactionHeader?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.StudentFeeTransactionHeaderSet
                .Include(x => x.AcademicYear)
                .Include(x => x.School)
                .Include(x => x.Student)
                .ThenInclude(y => y.Class)
                .Include(x => x.Student)
                .ThenInclude(y => y.Division)
                .Include(x => x.FeeCategory)
                .Include(x => x.StudentFeeAdjustmentTransactions)
                    .ThenInclude(a => a.StudentFeeAdjustmentRule)
                .Include(x => x.StudentFeeFineTransactions)
                    .ThenInclude(f => f.StudentFeeFine)
                .Include(x => x.FeePayment)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<StudentFeeTransactionHeader>> GetAllWithDetailsAsync(FeePaymentGetFilter filter)
        {
            var query = _context.StudentFeeTransactionHeaderSet
                .Include(x => x.AcademicYear)
                .Include(x => x.School)
                .Include(x => x.Student).ThenInclude(y => y.Class)
                .Include(x => x.Student).ThenInclude(y => y.Division)
                .Include(x => x.FeeCategory)
                .Include(x => x.StudentFeeAdjustmentTransactions).ThenInclude(a => a.StudentFeeAdjustmentRule)
                .Include(x => x.StudentFeeFineTransactions).ThenInclude(f => f.StudentFeeFine)
                .Include(x => x.FeePayment)
                .AsQueryable();

            if (filter != null)
            {
                // BASIC FILTERS
                if (filter.SchoolId.HasValue)
                    query = query.Where(x => x.SchoolId == filter.SchoolId.Value);

                if (filter.StudentId.HasValue)
                    query = query.Where(x => x.StudentId == filter.StudentId.Value);

                if (filter.AcademicYearId.HasValue)
                    query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);

                if (filter.ClassId.HasValue)
                    query = query.Where(x => x.Student.ClassId == filter.ClassId.Value);

                if (filter.DivisionId.HasValue)
                    query = query.Where(x => x.Student.DivisionId == filter.DivisionId.Value);

                if (filter.PaymentStatus.HasValue)
                    query = query.Where(x => x.PaymentStatus == filter.PaymentStatus.Value);

                if (filter.FeeCategoryId.HasValue)
                    query = query.Where(x => x.FeeCategoryId == filter.FeeCategoryId.Value);

                if (filter.CurrentMonth == true)
                {
                    var today = DateOnly.FromDateTime(DateTime.Now);
                    int month = today.Month;
                    int year = today.Year;

                    query = query.Where(x =>
                        x.DueDate.Month == month &&
                        x.DueDate.Year == year);
   
                }

                if (filter.MonthSelectionType.HasValue && filter.MonthCount.HasValue)
                {
                    int year = DateTime.Now.Year;
                    int count = filter.MonthCount.Value;

                    if (filter.MonthSelectionType == MonthSelectionType.First)
                    {
                        int endMonth = count;
                        query = query.Where(x =>
                            x.DueDate.Year == year &&
                            x.DueDate.Month >= 1 &&
                            x.DueDate.Month <= endMonth);
                    }
                    else if (filter.MonthSelectionType == MonthSelectionType.Last)
                    {
                        int startMonth = 12 - count + 1;
                        query = query.Where(x =>
                            x.DueDate.Year == year &&
                            x.DueDate.Month >= startMonth &&
                            x.DueDate.Month <= 12);
                    }
                   
                }

                if (filter.FromDate.HasValue)
                {
                    DateOnly start = filter.FromDate.Value;
                    DateOnly end;

                    if (filter.ToDate.HasValue)
                    {
                        end = filter.ToDate.Value;
                    }
                    else
                    {
                        end = _context.AcademicYear
                             .Where(a => a.AcademicYearId == filter.AcademicYearId)
                             .Select(a => a.EndDate)  // DateOnly
                             .FirstOrDefault();

                        if (end == default)
                            end = new DateOnly(start.Year, 12, 31);
                    }

                    query = query.Where(x =>
                        x.DueDate >= start &&
                        x.DueDate <= end);

                }
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<UpdateStatusResult> UpdateIsActiveStatusAsync(List<int> ids, bool isActive)
        {
            var records = await _context.StudentFeeTransactionHeaderSet
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            if (!records.Any())
            {
                return new UpdateStatusResult
                {
                    Success = false,
                    Message = "No matching records found."
                };
            }

            var updatedIds = new List<int>();
            var blockedIds = new List<int>();

            foreach (var item in records)
            {
                // Block deactivating paid transactions
                if (!isActive && item.PaymentStatus == FeePaymentStatus.Paid)
                {
                    blockedIds.Add(item.Id);
                    continue;
                }

                item.IsActive = isActive;
                item.ModifiedDate = DateTime.UtcNow;
                updatedIds.Add(item.Id);
            }

            await _context.SaveChangesAsync();

            return new UpdateStatusResult
            {
                Success = true,
                UpdatedIds = updatedIds,
                BlockedIds = blockedIds,
                Message = blockedIds.Any()
                    ? "Some paid transactions were skipped."
                    : "All transactions updated successfully."
            };
        }



        public async Task SoftDeleteAdjustmentTransactionsAsync(DateTime now, CancellationToken cancellationToken)
        {
            var adjustmentTransactions = await _context.StudentFeeAdjustmentTransactionSet
                .Where(x => !x.IsDeleted && x.ApplicationFrom != null && x.ApplicationTo != null)
                .ToListAsync(cancellationToken);

            var today = now.Date;

            foreach (var tx in adjustmentTransactions)
            {
                var from = tx.ApplicationFrom!.Value.Date;
                var to = tx.ApplicationTo!.Value.Date;

                tx.IsActive = today >= from && today <= to;

                if (to < today && tx.AdjustmentStatus == AdjustmentStatus.Pending)
                {
                    tx.IsDeleted = true;
                    tx.DeletedDate = now;
                    tx.IsActive = false;

                    var relatedHeaders = await _context.StudentFeeTransactionHeaderSet
                        .Where(h => h.Id == tx.FeeTransactionHeaderId)
                        .ToListAsync(cancellationToken);

                    foreach (var header in relatedHeaders)
                    {
                        header.AdjustmentAmount = 0m; 
                    }
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }


        public async Task SoftDeleteFineTransactionsAsync(DateTime now, CancellationToken cancellationToken)
        {
            var fineTransactions = await _context.StudentFeeFineTransactionSet
                .Where(x => !x.IsDeleted && x.ApplicationFrom != null && x.ApplicationTo != null)
                .ToListAsync(cancellationToken);

            var today = now.Date;

            foreach (var tx in fineTransactions)
            {
                var from = tx.ApplicationFrom!.Value.Date;
                var to = tx.ApplicationTo!.Value.Date;

                tx.IsActive = today >= from && today <= to;

                if (to < today && tx.FineStatus == FineStatus.Pending)
                {
                    tx.IsDeleted = true;
                    tx.DeletedDate = now;
                    tx.IsActive = false;

                    var relatedHeaders = await _context.StudentFeeTransactionHeaderSet
                        .Where(h => h.Id == tx.FeeTransactionHeaderId)
                        .ToListAsync(cancellationToken);

                    foreach (var header in relatedHeaders)
                    {
                        header.FineAmount = 0m; 
                    }
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }


    }
}
