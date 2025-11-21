using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.Fees;

namespace SMSystem.Services.Repository.Finance
{
    public class FeeRepository : IFeeRepository
    {
        private readonly ApplicationDbContext _context;

        public FeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MonthlyFeeStatusDto>> GetMonthlyFeeStatusAsync(int schoolId, DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate) throw new ArgumentException("fromDate cannot be after toDate", nameof(fromDate));

            var start = new DateTime(fromDate.Year, fromDate.Month, 1);
            var end = new DateTime(toDate.Year, toDate.Month, 1);

            // Build months list (first day of each month)
            var months = new List<DateTime>();
            var tmp = start;
            while (tmp <= end)
            {
                months.Add(tmp);
                tmp = tmp.AddMonths(1);
            }

            // Fetch only needed projection to reduce data pulled into memory
            var txs = await _context.StudentFeeTransactionHeaderSet
                .Where(h => h.SchoolId == schoolId
                            && h.TransactionDate.HasValue
                            && h.TransactionDate.Value.Date >= start.Date
                            && h.TransactionDate.Value.Date <= toDate.Date)
                .Select(h => new
                {
                    Year = h.TransactionDate!.Value.Year,
                    Month = h.TransactionDate!.Value.Month,
                    Paid = (decimal?)(EF.Property<decimal?>(h, "PaidAmount")) ?? 0m,
                    Net = (decimal?)(EF.Property<decimal?>(h, "NetAmount")) ?? 0m
                })
                .ToListAsync();

            // Group by year+month for fast lookup
            var grouped = txs
                .GroupBy(x => (x.Year, x.Month))
                .ToDictionary(g => g.Key, g => new
                {
                    Received = g.Sum(i => i.Paid),
                    Pending = g.Sum(i => i.Net - i.Paid)
                });

            var result = months.Select(m =>
            {
                var key = (m.Year, m.Month);
                grouped.TryGetValue(key, out var sums);
                return new MonthlyFeeStatusDto
                {
                    Month = m.ToString("MMM yyyy"),
                    ReceivedAmount = sums?.Received ?? 0m,
                    PendingAmount = sums?.Pending ?? 0m
                };
            }).ToList();

            return result;
        }

        public async Task<MonthlyFeeChartDto> GetMonthlyFeeChartAsync(int schoolId, DateTime fromDate, DateTime toDate)
        {
            var rows = await GetMonthlyFeeStatusAsync(schoolId, fromDate, toDate);

            var labels = rows.Select(r => r.Month).ToArray();
            var received = rows.Select(r => r.ReceivedAmount).ToArray();
            var pending = rows.Select(r => r.PendingAmount).ToArray();

            return new MonthlyFeeChartDto
            {
                Labels = labels,
                ReceivedSeries = received,
                PendingSeries = pending,
                Rows = rows
            };
        }
    }
}
