using SMSystem.Entity.ModelDTO.FeeAdjustTypeDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentFeeAdjustmentType = SMSystem.Entity.Models.FeeManagementModels.StudentFeeAdjustmentType;

namespace SMSystem.Services.Interfaces
{
    public interface IFeeAdjustmentTypeRepository
    {
        Task<IEnumerable<StudentFeeAdjustmentType>> GetAllAsync(FeeAdjustmentTypeFilterDto filter);
        Task<StudentFeeAdjustmentType> AddAsync(StudentFeeAdjustmentType entity);
        Task<bool> DeleteAsync(int id);
    }
}
