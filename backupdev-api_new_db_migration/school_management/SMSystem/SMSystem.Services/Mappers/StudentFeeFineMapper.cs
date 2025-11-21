using SMSystem.Entity.ModelDTO.StudentFeeFineDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StudentFeeFineMapper
    {
        public static StudentFeeFine ToEntity(CreateStudentFeeFineDto dto)
        {
            return new StudentFeeFine
            {
                SchoolId = dto.SchoolId,
                AcademicYearId = dto.AcademicYearId,
                FineName = dto.FineName,
                Mode = dto.Mode,
                Amount = dto.Amount ??0m,
                Percentage = dto.Percentage ?? 0,
                MaxLimit = dto.MaxLimit,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                DayFromDue = dto.DayFromDue,
                Remarks = dto.Remarks,
                IsActive = dto.IsActive
            };
        }

        public static void UpdateEntity(StudentFeeFine entity, UpdateStudentFeeFineDto dto)
        {
            entity.SchoolId = dto.SchoolId;
            entity.AcademicYearId = dto.AcademicYearId;
            entity.FineName = dto.FineName;
            entity.Mode = dto.Mode;
            entity.Amount = dto.Amount ?? 0m;
            entity.Percentage = dto.Percentage ?? 0;
            entity.MaxLimit = dto.MaxLimit;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.DayFromDue = dto.DayFromDue;
            entity.Remarks = dto.Remarks;
            entity.IsActive = dto.IsActive;
        }

        public static StudentFeeFineResponseDto ToResponseDto(StudentFeeFine entity)
        {
            return new StudentFeeFineResponseDto
            {
                Id = entity.Id,
                FineName = entity.FineName,
                AdjustmentMode = entity.Mode,
                Mode = entity.Mode.ToString(),
                Amount = entity.Amount,
                Percentage = entity.Percentage,
                MaxLimit = entity.MaxLimit,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                DayFromDue = entity.DayFromDue,
                Remarks = entity.Remarks,
                IsActive = entity.IsActive,
                SchoolId = entity.SchoolId,
                AcademicYearId = entity.AcademicYearId
            };
        }

        public static GetStudentFeeFineResponseDto ToGetResponseDto(StudentFeeFine entity)
        {
            return new GetStudentFeeFineResponseDto
            {
                Id = entity.Id,
                FineName = entity.FineName,
                AdjustmentMode = entity.Mode,
                Mode = entity.Mode.ToString(),
                Amount = entity.Amount,
                Percentage = entity.Percentage,
                MaxLimit = entity.MaxLimit,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                DayFromDue = entity.DayFromDue,
                Remarks = entity.Remarks,
                IsActive = entity.IsActive,
                SchoolId = entity.SchoolId,
                School = entity.School.SchoolName,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear.Description

            };
        }
        public static StudentFeeFine ToCopy(StudentFeeFine source, int targetAcademicYearId)
        {
            return new StudentFeeFine
            {
                SchoolId = source.SchoolId,
                AcademicYearId = targetAcademicYearId,
                FineName = source.FineName,
                Mode = source.Mode,
                Amount = source.Amount,
                Percentage = source.Percentage,
                MaxLimit = source.MaxLimit,
                StartDate = source.StartDate,
                EndDate = source.EndDate,
                DayFromDue = source.DayFromDue,
                Remarks = source.Remarks,
                IsActive = source.IsActive,
                CreatedDate = DateTime.UtcNow
            };
        }
    }
}
