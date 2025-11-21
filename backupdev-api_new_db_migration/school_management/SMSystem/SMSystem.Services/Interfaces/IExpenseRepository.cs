using SMSystem.Entity.ModelDTO.ExpenseDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IExpenseRepository
    {
        Task<Expense> AddAsync(Expense entity);
        Task<List<Expense>> GetAllAsync(int schoolId, ExpenseFilter filter = null);
        Task<Expense?> GetByIdAsync(int id);
        Task<Expense> UpdateAsync(Expense entity, List<UpdateExpenseDetailRequest> details);
        Task<bool> DeleteAsync(int id);
    }
}
