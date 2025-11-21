using DocumentFormat.OpenXml.Vml.Office;
using SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcResultCompetencyMapper
    {
        public static SpcStudentProgressResultCompetency ToEntity(CreateSpcResultCompetencyDto dto)
        {
            return new SpcStudentProgressResultCompetency
            {
                StudentId = dto.StudentId,
                TeacherId = dto.TeacherId,
                ClassId = dto.ClassId,
                DivisionId = dto.DivisionId,
                AcademicYear = dto.AcademicYear,
                IsDeleted = false,
                SpcStudentProgressResultCompetencyItems = dto.SpcResultsEntry.Select(item => new SpcStudentProgressResultCompetencyItem
                {
                    ItemId = item.ItemId,
                    Entries = item.TermGrades.Select(g => new SpcStudentProgressResultCompetencyEntry
                    {
                        TermId = g.TermId,
                        GradeId = g.GradeId
                    }).ToList()
                }).ToList()
            };
        }


        public static GetSpcResultCompetencyDto ToDto(SpcStudentProgressResultCompetency entity)
        {
            return new GetSpcResultCompetencyDto
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                TeacherId = entity.TeacherId,
                ClassId = entity.ClassId,
                DivisionId = entity.DivisionId,
                AcademicYear = entity.AcademicYear,
                SpcResultsEntry = entity.SpcStudentProgressResultCompetencyItems?.Select(item => new GetSpcResultCompetencyEntryDto
                {
                    Id = item.Id,
                    ItemId = item.ItemId,
                    TermGrades = item.Entries?.Select(e => new TermGradeDto
                    {
                        Id = e.Id,
                        TermId = e.TermId,
                        GradeId = e.GradeId
                    }).ToList() ?? new List<TermGradeDto>()
                }).ToList() ?? new List<GetSpcResultCompetencyEntryDto>()
            };
        }



        public static GetSpcResultCompetencyDataDto ToGetSpcResultCompetencyDataDto(SpcStudentProgressResultCompetency entity)
        {
            return new GetSpcResultCompetencyDataDto
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                StudentName = $"{entity.Student?.FirstName} {entity.Student?.MiddelName} {entity.Student?.LastName}".Trim(),
                TeacherId = entity.TeacherId,
                TeacherName = $"{entity.Teacher?.FirstName} {entity.Teacher?.MiddleName} {entity.Teacher?.LastName}".Trim(),
                ClassId = entity.ClassId,
                ClassName = entity.Class?.Name ?? string.Empty,
                DivisionId = entity.DivisionId,
                DivisionName = entity.Division?.Name ?? string.Empty,
                AcademicYear = entity.AcademicYear,

                SpcResultsEntry = entity.SpcStudentProgressResultCompetencyItems?.Select(item => new GetSpcResultCompetencyDataEntryDto
                {
                    Id = item.Id,
                    ItemId = item.ItemId,
                    ItemName = item.Item?.ItemName ?? string.Empty,
                    SubSectionId = item.Item?.SubSectionId ?? 0,
                    SubSectionName = item.Item?.SubSection?.SubSectionName ?? string.Empty,
                    SectionId = item.Item?.SubSection?.SectionId ?? 0,
                    SectionName = item.Item?.SubSection?.Section?.SectionName ?? string.Empty,
                    TermGrades = item.Entries?.Select(e => new TermGradeDataDto
                    {
                        Id = e.Id,
                        TermId = e.TermId,
                        TermName = e.Term?.TermName ?? string.Empty,
                        GradeId = e.GradeId,
                        GradeName = e.Grade?.GradeName ?? string.Empty
                    }).ToList() ?? new List<TermGradeDataDto>()
                }).ToList() ?? new List<GetSpcResultCompetencyDataEntryDto>()
            };
        }


        public static void ToUpdateDto(UpdateSpcResultCompetencyDto dto, SpcStudentProgressResultCompetency entity)
        {
            entity.StudentId = dto.StudentId;
            entity.TeacherId = dto.TeacherId;
            entity.ClassId = dto.ClassId;
            entity.DivisionId = dto.DivisionId;
            entity.AcademicYear = dto.AcademicYear;
        }
    }
}
