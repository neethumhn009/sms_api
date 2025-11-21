using SMSystem.Entity.ModelDTO.SpcResultRemarkDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcResultRemarkMapper
    {
        public static SpcStudentProgressResultRemark ToCreateSpcResultRemarkDto(CreateSpcResultRemarkDto dto)
        {
            return new SpcStudentProgressResultRemark
            {
                StudentId = dto.StudentId,
                TeacherId = dto.TeacherId,
                ClassId = dto.ClassId,
                RemarkText = dto.RemarkText,
                DivisionId = dto.DivisionId,
                AcademicYear = dto.AcademicYear,
                TemplateId = dto.TemplateId,
                IsDeleted = false
            };
        }

        public static GetSpcResultRemarkDto ToGetSpcResultRemarkDto(SpcStudentProgressResultRemark entity)
        {
            return new GetSpcResultRemarkDto
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                TeacherId = entity.TeacherId,
                ClassId = entity.ClassId,
                RemarkText = entity.RemarkText,
                DivisionId = entity.DivisionId,
                AcademicYear = entity.AcademicYear,
                TemplateId = entity.TemplateId
            };
        }

        public static GetSpcResultRemarkDataDto ToGetSpcResultRemarkDataDto(SpcStudentProgressResultRemark entity)
        {
            return new GetSpcResultRemarkDataDto
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                StudentName = entity.Student?.FirstName +" "+ 
                              entity.Student?.MiddelName + " " +
                              entity.Student?.LastName, 
                TeacherId = entity.TeacherId,
                TeacherName = entity.Teacher?.FirstName + " " +
                              entity.Teacher?.MiddleName + " " +
                              entity.Student?.LastName,
                ClassId = entity.ClassId,
                Class = entity.Class?.Name,
                RemarkText = entity.RemarkText,
                DivisionId = entity.DivisionId,
                Division = entity.Division?.Name,
                AcademicYear = entity.AcademicYear,
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.SpcTemplate?.TemplateTitle
            };
        }

        public static SpcStudentProgressResultRemark ToUpdateSpcResultRemarkDto(UpdateSpcResultRemarkDto dto, SpcStudentProgressResultRemark entity)
        {
            entity.Id = dto.Id;
            entity.StudentId = dto.StudentId;
            entity.TeacherId = dto.TeacherId;
            entity.ClassId = dto.ClassId;
            entity.RemarkText = dto.RemarkText;
            entity.DivisionId = dto.DivisionId;
            entity.AcademicYear = dto.AcademicYear;
            entity.TemplateId = dto.TemplateId;
            
            return entity;
        }

    }
}
