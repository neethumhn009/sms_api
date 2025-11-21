using SMSystem.Entity.ModelDTO.StudentProgressCardPublishDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcResultPublicationMapper
    {
        public static SpcStudentProgressResultPublication ToEntity(CreateSpcResultPublicationDto request)
        {
            return new SpcStudentProgressResultPublication
            {
                ParentId = request.ParentId,
                StudentId = request.StudentId,
                AcademicYearId = request.AcademicYearId,
                CognitiveResultId = request.CognitiveResultId,
                CompetencyResultId = request.CompetencyResultId,
                RemarkResultId = request.RemarkResultId,
                PublishedAt = DateTime.UtcNow
            };
        }

        public static SpcResultPublicationDto ToDto(SpcStudentProgressResultPublication entity)
        {
            return new SpcResultPublicationDto
            {
                Id = entity.Id,
                ParentId = entity.ParentId,
                StudentId = entity.StudentId,
                CognitiveResultId = entity.CognitiveResultId,
                CompetencyResultId = entity.CompetencyResultId,
                RemarkResultId = entity.RemarkResultId,
                PublishedAt = entity.PublishedAt
            };
        }

        public static GetSpcResultPublicationDto ToGetDto(SpcStudentProgressResultPublication model)
        {
            return new GetSpcResultPublicationDto
            {
                Id = model.Id,
                ParentId = model.ParentId,
                StudentId= model.StudentId,
                StudentName = $"{model.Student.FirstName ?? string.Empty} {model.Student.MiddelName ?? string.Empty} {model.Student.LastName ?? string.Empty}",
                Photo = model.Student.ProfileImageName,
                Location = model.Student.School.City ?? string.Empty,
                Address = model.Student.School.Address ?? string.Empty,
                ClassId = model.Student.ClassId,
                Class = model.Student.Class.Name ?? string.Empty,
                DivisionId = model.Student.DivisionId,
                Division = model.Student.Division.Name ?? string.Empty,
                AcademicYearId = model.AcademicYearId,
                AcademicYearStartDate = model.AcademicYear.StartDate,
                AcademicYearEndDate = model.AcademicYear.EndDate,
                PublishedAt = model.PublishedAt,
                CognitiveResult = model.CognitiveResult == null ? null : new SpcStudentProgressResultCognitiveDto
                {
                    Id = model.CognitiveResult.Id,
                    StudentId = model.CognitiveResult.StudentId,
                    CognitiveEntries = model.CognitiveResult.SpcStudentProgressResultCognitiveEntries?
                        .Select(e => new SpcStudentProgressResultCognitiveEntryDto
                        {
                            Id = e.Id,
                            ItemId = e.ItemId,
                            SectionId = e.SpcCognitiveSectionItem.SectionId,
                            Section = e.SpcCognitiveSectionItem.SpcCognitiveSection.SectionName,
                            Item = e.SpcCognitiveSectionItem?.ItemName ?? string.Empty,
                            LevelId = e.LevelId,
                            Level = e.SpcCognitivePerformanceLevel?.LevelName ?? string.Empty,
                            TemplateId = e.SpcCognitiveSectionItem.SpcCognitiveSection.TemplateId,
                        }).ToList() ?? new()
                },

                CompetencyResult = model.CompetencyResult == null ? null : new SpcStudentProgressResultCompetencyDto
                {
                    Id = model.CompetencyResult.Id,
                    StudentId = model.CompetencyResult.StudentId,
                    CompetencyItems = model.CompetencyResult.SpcStudentProgressResultCompetencyItems?
                        .Select(item => new SpcStudentProgressResultCompetencyItemDto
                        {
                            Id = item.Id,
                            ItemId = item.ItemId,
                            SubSectionId = item.Item.SubSectionId,
                            SubSection = item.Item.SubSection.SubSectionName,
                            SectionId = item.Item.SubSection.SectionId,
                            Section = item.Item.SubSection.Section.SectionName ?? string.Empty,
                            TemplateId = item.Item.SubSection.Section.TemplateId,

                            Item = item.Item?.ItemName ?? string.Empty,
                            Entries = item.Entries?
                                .Select(entry => new SpcStudentProgressResultCompetencyEntryDto
                                {
                                    Id = entry.Id,
                                    TermId = entry.TermId,
                                    Term = entry.Term?.TermName ?? string.Empty,
                                    GradeId = entry.GradeId,
                                    Grade = entry.Grade?.GradeName ?? string.Empty
                                }).ToList() ?? new()
                        }).ToList() ?? new()
                },

                RemarkResult = model.RemarkResult == null ? null : new SpcStudentProgressResultRemarkDto
                {
                    Id = model.RemarkResult.Id,
                    StudentId = model.RemarkResult.StudentId,
                    RemarkText = model.RemarkResult.RemarkText
                }
            };
        }

    }
}
