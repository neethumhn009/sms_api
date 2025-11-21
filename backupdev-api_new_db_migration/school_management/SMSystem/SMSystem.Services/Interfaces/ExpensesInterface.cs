using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ExpensesInterface
    {
        Task<List<Expenses>> GetAllAsync(int schoolId);
        Task<Expenses?> GetExpensesByIdAsync(int id);

        Task<Expenses> CreateExpensesAsync(Expenses expenses);

        Task<Expenses?> UpdateExpensesAsync(int id, Expenses expenses);

        Task<Expenses?> DeleteExpensesAsync(int id);
        Task<Expenses> GetExpensesByIdAndAcademicYearAsync(int ExpensesId, int academicYearId);

    }
}
