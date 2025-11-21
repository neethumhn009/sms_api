using SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class FeeAdjustmentRuleMapper
    {
        public static FeeAdjustmentRuleDto ToDto(StudentFeeAdjustmentRule entity) =>
            new FeeAdjustmentRuleDto
            {
                Id = entity.Id,
                SchoolId = entity.SchoolId,
                AcademicYearId = entity.AcademicYearId,
                AdjustmentName = entity.AdjustmentName,
                AdjustmentTypeId = entity.FeeAdjustmentTypeId,
                Mode = entity.Mode.ToString(),
                Amount = entity.Amount,
                Percentage = entity.Percentage,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Remarks = entity.Remarks,
                IsActive = entity.IsActive
            };
        public static GetFeeAdjustmentRuleDto ToGetDto(StudentFeeAdjustmentRule entity) =>
            new GetFeeAdjustmentRuleDto
            {
                Id = entity.Id,
                SchoolId = entity.SchoolId,
                School = entity.School.SchoolName,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear.Description,
                AdjustmentName = entity.AdjustmentName,
                AdjustmentTypeId = entity.FeeAdjustmentTypeId,
                Type = entity.FeeAdjustmentType.FeeAdjustType,
                AdjustType = entity.FeeAdjustmentType.FeeAdjustType.ToString(),
                AdjustmentType = entity.FeeAdjustmentType.FeeAdjustmentNature,
                AdjustmentMode = entity.Mode,
                Mode = entity.Mode.ToString(),
                Amount = entity.Amount,
                Percentage = entity.Percentage,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Remarks = entity.Remarks,
                IsActive = entity.IsActive
            };

        public static StudentFeeAdjustmentRule ToEntity(CreateFeeAdjustmentRuleDto dto) =>
            new StudentFeeAdjustmentRule
            {
                SchoolId = dto.SchoolId,
                AcademicYearId = dto.AcademicYearId,
                AdjustmentName = dto.AdjustmentName,
                FeeAdjustmentTypeId = dto.AdjustmentTypeId,
                Mode = dto.Mode,
                Amount = dto.Amount,
                Percentage = dto.Percentage,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Remarks = dto.Remarks,
                IsActive = dto.IsActive
            };

        public static void UpdateEntity(StudentFeeAdjustmentRule entity, UpdateFeeAdjustmentRuleDto dto)
        {
            entity.SchoolId = dto.SchoolId;
            entity.AcademicYearId = dto.AcademicYearId;
            entity.AdjustmentName = dto.AdjustmentName;
            entity.FeeAdjustmentTypeId = dto.AdjustmentTypeId;
            entity.Mode = dto.Mode;
            entity.Amount = dto.Amount;
            entity.Percentage = dto.Percentage;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.Remarks = dto.Remarks;
            entity.IsActive = dto.IsActive;
        }

        public static StudentFeeAdjustmentRule ToCopy(StudentFeeAdjustmentRule source, int targetAcademicYearId)
        {
            return new StudentFeeAdjustmentRule
            {
                SchoolId = source.SchoolId,
                AcademicYearId = targetAcademicYearId,
                FeeAdjustmentTypeId = source.FeeAdjustmentTypeId,
                AdjustmentName = source.AdjustmentName,
                Mode = source.Mode,
                Amount = source.Amount,
                Percentage = source.Percentage,
                StartDate = source.StartDate,
                EndDate = source.EndDate,
                Remarks = source.Remarks,
                IsActive = source.IsActive,
                CreatedDate = DateTime.UtcNow
            };
        }
    }
}
