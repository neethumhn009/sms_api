using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface leavecategoryInterface
    {
        Task<List<LeaveCategory>> GetAllAsync();
        Task<LeaveCategory?> GetleavecategoryByIdAsync(int id);

        Task<LeaveCategory> CreateleavecategoryAsync(LeaveCategory _leavecategory);

        Task<LeaveCategory?> UpdateleavecategoryAsync(int id, LeaveCategory _leavecategory);

        Task<LeaveCategory?> DeleteleavecategoryAsync(int id);
    }
}
