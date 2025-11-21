using SMSystem.Entity.ModelDTO.FeeAssignmentDTO;
using SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IStudentFeeAssignmentRuleRepository
    {
        Task<StudentFeeAssignmentRule> AddAsync(StudentFeeAssignmentRule entity);
        Task<IEnumerable<StudentFeeAssignmentRule>> GetAllAsync(GetFeeAssignmentRuleFilter ruleFilter);
        Task<StudentFeeAssignmentRule?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<bool> PublishAsync(int id);
        Task<StudentFeeAssignmentRule?> UpdateAsync(StudentFeeAssignmentRuleUpdateDto dto);
        Task AssignStudentsToRulesAsync(AssignStudentsToRuleRequestDto request);
        Task UpdateAssignStudentsToRulesAsync(UpdateAssignStudentsToRuleRequestDto request);
        Task<List<StudentFeeAssignmentRule>> GetByAcademicYearAndIdsAsync(int academicYearId, List<int> ruleIds);
        Task AddRangeAsync(IEnumerable<StudentFeeAssignmentRule> entities);
        Task<bool> ExistsAsync(int feeCategoryId, int termId, int? excludeId = null);

    }
}
