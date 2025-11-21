using SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IFeeAdjustmentRuleRepository
    {
        Task<StudentFeeAdjustmentRule?> GetByIdAsync(int id);
        Task<IEnumerable<StudentFeeAdjustmentRule>> GetAllAsync(FeeAdjustmentRuleFilterDto filter);
        Task<StudentFeeAdjustmentRule> AddAsync(StudentFeeAdjustmentRule entity);
        Task<StudentFeeAdjustmentRule> UpdateAsync(StudentFeeAdjustmentRule entity);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<StudentFeeAdjustmentRule>> GetByAcademicYearAndIdsAsync(int academicYearId, List<int> ruleIds);
        Task AddRangeAsync(IEnumerable<StudentFeeAdjustmentRule> entities);
    }
}
