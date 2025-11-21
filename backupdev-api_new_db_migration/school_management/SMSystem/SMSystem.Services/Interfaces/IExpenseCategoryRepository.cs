using SMSystem.Entity.ModelDTO.ExpenseCategoryDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IExpenseCategoryRepository
    {
        Task<ExpenseCategory> AddAsync(ExpenseCategory entity);
        Task<List<ExpenseCategory>> GetAllAsync(int schoolId, ExpenseCategoryFilter filter = null);
        Task<ExpenseCategory> GetByIdAsync(int id);
        Task<ExpenseCategory> UpdateAsync(ExpenseCategory entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameWithYearAsync(string categoryName, int academicYearId);
        Task<bool> ExistsByNameAsync(string categoryName, int academicYearId, int excludeId);

    }
}
