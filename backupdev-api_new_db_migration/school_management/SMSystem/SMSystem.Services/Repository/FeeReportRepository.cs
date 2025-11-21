using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeReportDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class FeeReportRepository : IFeeReportRepository
    {
        private readonly ApplicationDbContext _context;

        public FeeReportRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ReportTileDto> GetSummaryAsync(int academicYearId, int schoolId)
        {
            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(ay => ay.AcademicYearId == academicYearId);

            if (academicYear == null)
                throw new InvalidOperationException($"Academic year {academicYearId} not found.");

            // Current period earnings/expenses/balance
            var earningsCurrent = await GetTotalEarningsAsync(academicYearId, schoolId);
            var expensesCurrent = await GetTotalExpensesAsync(academicYearId, schoolId);
            var balanceCurrent = await GetCurrentBalanceAsync(academicYearId, schoolId);

            // Optional: previous academic year
            var prevAcademicYear = await _context.AcademicYear
                .Where(ay => ay.EndDate < academicYear.StartDate && ay.SchoolId == schoolId)
                .OrderByDescending(ay => ay.EndDate)
                .FirstOrDefaultAsync();

            decimal earningsPrev = 0, expensesPrev = 0, balancePrev = 0;
            if (prevAcademicYear != null)
            {
                earningsPrev = await GetTotalEarningsAsync(prevAcademicYear.AcademicYearId, schoolId);
                expensesPrev = await GetTotalExpensesAsync(prevAcademicYear.AcademicYearId, schoolId);
                balancePrev = await GetCurrentBalanceAsync(prevAcademicYear.AcademicYearId, schoolId);
            }

            var netProfitCurrent = earningsCurrent - expensesCurrent;
            var netProfitPrev = earningsPrev - expensesPrev;

            return new ReportTileDto
            {
                TotalEarnings = new MetricDto
                {
                    Amount = earningsCurrent,
                    PercentageChange = CalculatePercentageChange(earningsCurrent, earningsPrev)
                },
                TotalExpenses = new MetricDto
                {
                    Amount = expensesCurrent,
                    PercentageChange = CalculatePercentageChange(expensesCurrent, expensesPrev)
                },
                NetProfit = new MetricDto
                {
                    Amount = netProfitCurrent,
                    PercentageChange = CalculatePercentageChange(netProfitCurrent, netProfitPrev)
                },
                CurrentBalance = new MetricDto
                {
                    Amount = balanceCurrent,
                    PercentageChange = CalculatePercentageChange(balanceCurrent, balancePrev)
                }
            };
        }

        private async Task<decimal> GetTotalEarningsAsync(int academicYearId, int schoolId)
        {
            var totalEarnings = await _context.StudentFeeTransactionHeaderSet
                .Where(p => p.AcademicYearId == academicYearId
                            && p.SchoolId == schoolId
                            && p.PaymentStatus != FeePaymentStatus.Pending
                            && !p.IsDeleted)
                .SumAsync(p => (decimal?)(p.PaidAmount ?? 0)) ?? 0m;

            return totalEarnings;
        }


        private async Task<decimal> GetTotalExpensesAsync(int academicYearId, int schoolId)
        {
            return await _context.ExpenseDetailSet
                .Where(d => d.Expense.AcademicYearId == academicYearId
                            && d.Expense.SchoolId == schoolId
                            && !d.Expense.IsDeleted)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;
        }


        private async Task<decimal> GetCurrentBalanceAsync(int academicYearId, int schoolId)
        {
            var earnings = await GetTotalEarningsAsync(academicYearId, schoolId);
            var expenses = await GetTotalExpensesAsync(academicYearId, schoolId);

            return earnings - expenses;
        }

        private static decimal CalculatePercentageChange(decimal current, decimal previous)
        {
            if (previous == 0) return current == 0 ? 0 : 100;
            return Math.Round(((current - previous) / previous) * 100, 2);
        }


        public async Task<EarningsReportDto> GetEarningsReportAsync(int academicYearId, int schoolId)
        {
            // 1️⃣ Validate academic year
            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(ay => ay.AcademicYearId == academicYearId);

            if (academicYear == null)
                throw new InvalidOperationException($"Academic year {academicYearId} not found.");

            // 2️⃣ Load all student fee transactions (Paid/Partially Paid)
            var feeTransactions = await _context.StudentFeeTransactionHeaderSet
                .Include(t => t.Student)
                    .ThenInclude(s => s.Class)
                .Include(t => t.FeeCategory)
                .Where(t => t.AcademicYearId == academicYearId
                            && t.SchoolId == schoolId
                            && t.PaymentStatus != FeePaymentStatus.Pending
                            && !t.IsDeleted)
                .ToListAsync();

            // 3️⃣ Normalize data into a working list
            var payments = feeTransactions.Select(t => new
            {
                ClassName = t.Student?.Class?.Name ?? "Unassigned",
                CategoryName = t.FeeCategory?.CategoryName ?? "Uncategorized",
                TotalPaidAmount = t.PaidAmount ?? 0m
            }).ToList();

            // 4️⃣ Get all classes in this school
            var allClasses = await _context.Classes
                .Where(c => c.SchoolId == schoolId)
                .ToListAsync();

            // 5️⃣ Class-wise collection (include 0 earnings for classes with no payments)
            var classWise = allClasses
                .Select(c => new ClassWiseCollectionDto
                {
                    ClassName = c.Name,
                    Earnings = payments
                        .Where(p => p.ClassName == c.Name)
                        .Sum(p => p.TotalPaidAmount)
                })
                .OrderBy(c => c.ClassName)
                .ToList();

            // 6️⃣ Total earnings
            var totalEarnings = payments.Sum(p => p.TotalPaidAmount);

            // 7️⃣ Earnings breakdown by Fee Category
            var breakdown = payments
                .GroupBy(p => p.CategoryName)
                .Select(g => new EarningsBreakdownDto
                {
                    FeeCategoryName = g.Key,
                    Amount = g.Sum(p => p.TotalPaidAmount),
                    Percentage = totalEarnings == 0 ? 0 :
                                 Math.Round((g.Sum(p => p.TotalPaidAmount) / totalEarnings) * 100, 2)
                })
                .OrderByDescending(b => b.Amount)
                .ToList();

            // 8️⃣ Return formatted report
            return new EarningsReportDto
            {
                ClassWiseCollection = classWise,
                EarningsBreakdown = breakdown
            };
        }


        public async Task<ExpenseReportDto> GetExpenseReportAsync(int schoolId, int academicYearId)
        {
            var expenses = await _context.ExpenseSet
                .Include(e => e.ExpenseDetails)
                    .ThenInclude(d => d.ExpenseCategory)
                .Where(e => e.SchoolId == schoolId && e.AcademicYearId == academicYearId && !e.IsDeleted)
                .ToListAsync();

            // Flatten details
            var details = expenses.SelectMany(e => e.ExpenseDetails).ToList();

            // Budget vs Actual
            var expenseAmount = details
                .GroupBy(d => d.ExpenseCategory.CategoryName)
                .Select(g => new ExpenseDto
                {
                    CategoryName = g.Key,
                    Amount = g.Sum(x => x.Amount)
                })
                .ToList();

            // Category Breakdown
            var total = details.Sum(d => d.Amount);
            var breakdown = details
                .GroupBy(d => d.ExpenseCategory.CategoryName)
                .Select(g => new CategoryBreakdownDto
                {
                    CategoryName = g.Key,
                    Amount = g.Sum(x => x.Amount),
                    Percentage = total > 0 ? (g.Sum(x => x.Amount) / total) * 100 : 0
                })
                .ToList();

            return new ExpenseReportDto
            {
                Expenses = expenseAmount,
                CategoryBreakdown = breakdown
            };
        }


    }

}

