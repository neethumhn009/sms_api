using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMSystem.Services.Repositories
{
    public class ExpensesRepository : ExpensesInterface
    {
        private readonly ApplicationDbContext _context;

        public ExpensesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Expenses>> GetAllAsync(int schoolId)
        {
            return await _context.Set<Expenses>()
                                 .Where(pt => pt.SchoolId == schoolId)
                                 .Include(pt => pt.AcademicYear)
                                 .ToListAsync();
        }

        public async Task<Expenses?> GetExpensesByIdAsync(int id)
        {
            return await _context.Set<Expenses>().FindAsync(id);
        }

        public async Task<Expenses> CreateExpensesAsync(Expenses expenses)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == expenses.SchoolId);
            if (school is null) throw new Exception("School details not found");

            // Trim Supplier Name before checking for duplicates
            expenses.SupplierName = expenses.SupplierName?.Trim();

            // Corrected Duplicate Check
            var existingExpense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.SupplierName.ToLower() == expenses.SupplierName.ToLower()
                                          && e.SchoolId == expenses.SchoolId);
            if (existingExpense is not null)
                throw new Exception("Expense already exists.");

            // Add new Expense
            await _context.Expenses.AddAsync(expenses);
            await _context.SaveChangesAsync();

            return await _context.Expenses
                .Include(e => e.AcademicYear!)
                .Include(e => e.School!)
                .FirstOrDefaultAsync(e => e.ExpensesId == expenses.ExpensesId);
        }


        public async Task<Expenses?> UpdateExpensesAsync(int id, Expenses expenses)
        {
            var existingExpenses = await _context.Set<Expenses>().FindAsync(id);
            if (existingExpenses == null)
            {
                return null;
            }

            existingExpenses.SupplierName = expenses.SupplierName;
            existingExpenses.Amount = expenses.Amount;
            existingExpenses.Status = expenses.Status;
            existingExpenses.Date = expenses.Date;
            existingExpenses.Description = expenses.Description;

            await _context.SaveChangesAsync();

            return existingExpenses;
        }

        public async Task<Expenses?> DeleteExpensesAsync(int id)
        {
            var expenses = await _context.Set<Expenses>().FindAsync(id);
            if (expenses == null)
            {
                return null;
            }

            _context.Set<Expenses>().Remove(expenses);
            await _context.SaveChangesAsync();

            return expenses;
        }
        public async Task<Expenses> GetExpensesByIdAndAcademicYearAsync(int expensesId, int academicYearId)
        {
            var dbAcademicYear = await _context.Expenses
                .Include(f => f.AcademicYear)
                .FirstOrDefaultAsync(ay => ay.ExpensesId == expensesId && ay.AcademicYearId == academicYearId);
            if (dbAcademicYear == null)
                throw new KeyNotFoundException("AcademicYear not found.");
            return dbAcademicYear;
        }
    }
}
