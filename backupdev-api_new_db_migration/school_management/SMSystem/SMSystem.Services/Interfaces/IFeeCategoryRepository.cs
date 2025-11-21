using SMSystem.Entity.ModelDTO.FeeCategoryDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IFeeCategoryRepository
    {
        Task<FeeCategory> AddAsync(FeeCategory entity);
        Task<List<FeeCategory>> GetAllAsync(int schoolId, FeeCategoryFilter filter = null);
        Task<FeeCategory> GetByIdAsync(int id);
        Task<FeeCategory> UpdateAsync(FeeCategory entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameWithYearAsync(string categoryName, int schoolId);
        Task<bool> ExistsByNameAsync(string categoryName, int schoolId, int excludeId);
    }
}
