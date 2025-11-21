using SMSystem.Entity.ModelDTO.FeeAdjustTypeDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class FeeAdjustmentTypeMapper
    {
        public static FeeAdjustTypeDto ToDto(StudentFeeAdjustmentType entity) =>
            new FeeAdjustTypeDto
            {
                Id = entity.Id,
                FeeAdjustmentType = entity.FeeAdjustType,
                FeeAdjustment = entity.FeeAdjustType.ToString(),
                FeeAdjustmentNature = entity.FeeAdjustmentNature,
                Description = entity.Description,
                IsActive = entity.IsActive
            };

        public static StudentFeeAdjustmentType ToEntity(CreateFeeAdjustTypeDto dto) =>
            new StudentFeeAdjustmentType
            {
                FeeAdjustType = dto.FeeAdjustment,
                FeeAdjustmentNature = dto.FeeAdjustmentNature,
                Description = dto.Description,
                IsActive = dto.IsActive
            };
    }
}
