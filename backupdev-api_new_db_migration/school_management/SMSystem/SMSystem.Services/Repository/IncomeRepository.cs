using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repositories
{
    public class IncomeRepository : IncomeInterface
    {
        private readonly ApplicationDbContext _context;

        public IncomeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Income>> GetAllAsync()
        {
            return await _context.Set<Income>()
                                 .Include(i => i.Class)
                                 .Include(i => i.Division)
                                 .Include(i => i.Student)
                                 .Include(i => i.AcademicYear)
                                 .Include(i => i.FeeType)
                                     //.ThenInclude(ft => ft.PaymentType)  // Include PaymentType information
                                 .ToListAsync();
        }

        // Repository method to get income by ID with PaymentType information
        public async Task<Income?> GetIncomeByIdAsync(int Id)
        {
            return await _context.Set<Income>()
                                 .Include(i => i.Class)
                                 .Include(i => i.Division)
                                 .Include(i => i.Student)
                                 .Include(i => i.AcademicYear)
                                 .Include(i => i.FeeType)
                                     //.ThenInclude(ft => ft.PaymentType)  // Include PaymentType information
                                 .FirstOrDefaultAsync(i => i.IncomeId == Id);
        }

        public async Task<Income> CreateIncomeAsync(Income income)
        {
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
            return await _context.Incomes
                .Include(i => i.Class)
                .Include(i => i.Division)
                .Include(i => i.Student)
                .Include(i => i.FeeType)
                .Include(e => e.AcademicYear)
                .FirstOrDefaultAsync(e => e.IncomeId == income.IncomeId);
        }

        public async Task<Income?> UpdateIncomeAsync(int Id, Income income)
        {
            var existingIncome = await _context.Set<Income>().FindAsync(Id);
            if (existingIncome == null)
            {
                return null;
            }

            existingIncome.FeeTypeId = income.FeeTypeId;
            existingIncome.ClassId = income.ClassId;
            existingIncome.DivisionId = income.DivisionId;
            existingIncome.StudentId = income.StudentId;
            existingIncome.AcademicYearId = income.AcademicYearId;
            existingIncome.Status = income.Status;
            existingIncome.Comment = income.Comment;
            existingIncome.Date = income.Date;

            _context.Set<Income>().Update(existingIncome);
            await _context.SaveChangesAsync();

            return existingIncome;
        }

        public async Task<Income?> DeleteIncomeAsync(int Id)
        {
            var income = await _context.Set<Income>().FindAsync(Id);
            if (income == null)
            {
                return null;
            }

            _context.Set<Income>().Remove(income);
            await _context.SaveChangesAsync();

            return income;
        }

        public async Task<Income> GetIncomeByIdAndAcademicYearAsync(int incomeId, int academicYearId)
        {
            var dbAcademicYear = await _context.Incomes
                .Include(f => f.AcademicYear)
                .FirstOrDefaultAsync(ay => ay.IncomeId == incomeId && ay.AcademicYearId == academicYearId);
            if (dbAcademicYear == null)
                throw new KeyNotFoundException("AcademicYear not found.");
            return dbAcademicYear;
        }

    }
}
