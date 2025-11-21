using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeDashboardDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class FeeDashboardRepository : IFeeDashboardRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FeeDashboardRepository> _logger;

        public FeeDashboardRepository(ApplicationDbContext context,
            ILogger<FeeDashboardRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<FeeCollectionSummary>> GetFeeCollectionSummaryAsync(int schoolId, int academicYearId)
        {
            _logger.LogInformation(
                "Fetching fee collection summary for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                schoolId, academicYearId);

            // Fetch all non-deleted fee transaction headers for this school & year
            var transactions = await _context.StudentFeeTransactionHeaderSet
                .Include(t => t.FeeCategory)
                .Include(t => t.FeePayment)
                .Where(t => t.SchoolId == schoolId
                            && t.AcademicYearId == academicYearId
                            && !t.IsDeleted)
                .ToListAsync();

            // Group by Fee Category
            var summary = transactions
                .GroupBy(t => t.FeeCategory?.CategoryName ?? "Uncategorized")
                .Select(g => new FeeCollectionSummary
                {
                    FeeCategory = g.Key,
                    TotalFee = g.Sum(x => x.BaseAmount + (x.AdjustmentAmount ?? 0) + (x.FineAmount ?? 0)),
                    Received = g.Sum(x => x.PaidAmount ?? 0),
                    NumberOfStudents = g.Select(x => x.StudentId).Distinct().Count()
                })
                .ToList();

            // Calculate pending and collection %
            foreach (var item in summary)
            {
                item.Pending = item.TotalFee - item.Received;
                item.CollectionProgressPercent = item.TotalFee > 0
                    ? Math.Round((item.Received / item.TotalFee) * 100, 2)
                    : 0;
            }

            _logger.LogInformation(
                "Generated {Count} fee collection summary records for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                summary.Count, schoolId, academicYearId);

            return summary;
        }




        public async Task<IEnumerable<RecentPaymentDto>> GetRecentPaymentsAsync(int schoolId, int academicYearId)
        {
            _logger.LogInformation(
                "Fetching recent payments for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                schoolId, academicYearId);

            // Fetch only completed/non-pending fee payments
            var recentPayments = await _context.FeePaymentSet
                .Include(fp => fp.StudentFeeTransactionHeader)
                    .ThenInclude(th => th.Student)
                .Include(fp => fp.StudentFeeTransactionHeader)
                    .ThenInclude(th => th.FeeCategory)
                .Where(fp => fp.StudentFeeTransactionHeader.Any(th =>
                            th.SchoolId == schoolId &&
                            th.AcademicYearId == academicYearId) &&
                            fp.PaymentStatus != FeePaymentStatus.Pending)
                .SelectMany(fp => fp.StudentFeeTransactionHeader.Select(th => new RecentPaymentDto
                {
                    StudentId = th.Student.StudentId,
                    StudentName = th.Student.FirstName + " " +
                                  (th.Student.MiddelName ?? "") + " " +
                                  th.Student.LastName,
                    Category = th.FeeCategory != null ? th.FeeCategory.CategoryName : "General Fee",
                    Amount = th.PaidAmount ?? 0,
                    PaymentDate = th.TransactionDate ?? DateTime.MinValue
                }))
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            _logger.LogInformation(
                "Fetched {Count} recent payment records for SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                recentPayments.Count, schoolId, academicYearId);

            return recentPayments;
        }
        public async Task<IEnumerable<FeeCollectionProgressDto>> GetCollectionProgressAsync(GetFeeCollectionProgressRequest request)
        {
            var query = _context.StudentFeeTransactionHeaderSet
                .Include(x => x.Student).ThenInclude(s => s.Class)
                .Include(x => x.FeeCategory)
                .Where(x => x.SchoolId == request.SchoolId &&
                            x.AcademicYearId == request.AcademicYearId &&
                            x.IsActive);

            // Apply fee type filter (Monthly / Annually / etc.)
            if (request.FeeType.HasValue)
            {
                query = query.Where(x => x.FeeCategory.CategoryType == request.FeeType.Value);
            }

            // ---------- CLASSWISE ----------
            if (request.ViewType == FeeCollectionViewType.ClassWise)
            {
                if (request.CategoryId.HasValue)
                    query = query.Where(x => x.FeeCategoryId == request.CategoryId.Value);

                var result = await query
                    .GroupBy(x => new { x.Student.Class.Name })
                    .Select(g => new FeeCollectionProgressDto
                    {
                        Label = g.Key.Name,
                        TotalFee = g.Sum(t => t.NetAmount ?? 0),
                        Received = g.Sum(t => t.PaidAmount ?? 0)
                    })
                    .OrderBy(x => x.Label)
                    .ToListAsync();

                return result;
            }

            // ---------- CATEGORYWISE ----------
            else if (request.ViewType == FeeCollectionViewType.CategoryWise)
            {
                if (request.ClassId.HasValue)
                    query = query.Where(x => x.Student.ClassId == request.ClassId.Value);

                var result = await query
                    .GroupBy(x => new { x.FeeCategory.CategoryName })
                    .Select(g => new FeeCollectionProgressDto
                    {
                        Label = g.Key.CategoryName,
                        TotalFee = g.Sum(t => t.NetAmount ?? 0),
                        Received = g.Sum(t => t.PaidAmount ?? 0)
                    })
                    .OrderBy(x => x.Label)
                    .ToListAsync();

                return result;
            }
            else if (request.ViewType == FeeCollectionViewType.FrequencyWise)
            {
                query = query.Where(x => x.FeeCategory != null);

                var rawData = await query
                    .GroupBy(x => x.FeeCategory.CategoryType)
                    .Select(g => new
                    {
                        CategoryType = (FeeCategoryType?)g.Key,
                        TotalFee = g.Sum(t => t.NetAmount ?? 0),
                        Received = g.Sum(t => t.PaidAmount ?? 0)
                    })
                    .ToListAsync();

                // All enum values (Monthly, Annually, TermWise, etc.)
                var allFrequencies = Enum.GetValues(typeof(FeeCategoryType))
                                         .Cast<FeeCategoryType>()
                                         .ToList();

                // Merge with full frequency list
                var result = allFrequencies
                    .Select(freq =>
                    {
                        var found = rawData.FirstOrDefault(x => x.CategoryType == freq);

                        return new FeeCollectionProgressDto
                        {
                            Label = freq.ToString(),
                            TotalFee = found?.TotalFee ?? 0,
                            Received = found?.Received ?? 0
                        };
                    })
                    .OrderBy(x => x.Label)
                    .ToList();

                return result;
            }

            return new List<FeeCollectionProgressDto>();
        }
    }
}

