using SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcResultCognitiveMapper
    {
        public static SpcStudentProgressResultCognitive ToCreateSpcResultCognitiveDto(CreateSpcResultCognitiveDto dto)
        {
            return new SpcStudentProgressResultCognitive
            {
                StudentId = dto.StudentId,
                TeacherId = dto.TeacherId,
                ClassId = dto.ClassId,
                DivisionId = dto.DivisionId,
                AcademicYear = dto.AcademicYear,
                SpcStudentProgressResultCognitiveEntries = dto.SpcResultsEntry.Select(e => new SpcStudentProgressResultCognitiveEntry
                {
                    ItemId = e.ItemId,
                    LevelId = e.LevelId
                }).ToList()
            };
        }

        public static GetSpcResultCognitiveDto ToGetSpcResultCognitiveDto(SpcStudentProgressResultCognitive entity)
        {
            return new GetSpcResultCognitiveDto
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                TeacherId = entity.TeacherId,
                ClassId = entity.ClassId,
                DivisionId = entity.DivisionId,
                AcademicYear = entity.AcademicYear,
                SpcResultsEntry = entity.SpcStudentProgressResultCognitiveEntries?.Select(entry => new GetSpcResultCognitiveEntryDto
                {
                    Id = entry.Id,
                    ItemId = entry.ItemId,
                    LevelId = entry.LevelId
                }).ToList() ?? new List<GetSpcResultCognitiveEntryDto>()
            };
        }

        public static GetSpcResultCognitiveDataDto ToGetSpcResultCognitiveDataDto(SpcStudentProgressResultCognitive entity)
        {
            return new GetSpcResultCognitiveDataDto
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                StudentName = string.Join(" ", new[]
                    {
                        entity.Student?.FirstName,
                        entity.Student?.MiddelName,
                        entity.Student?.LastName
                    }.Where(n => !string.IsNullOrWhiteSpace(n))),

                            TeacherId = entity.TeacherId,
                            TeacherName = string.Join(" ", new[]
                    {
                        entity.Teacher?.FirstName,
                        entity.Teacher?.MiddleName,
                        entity.Teacher?.LastName
                    }.Where(n => !string.IsNullOrWhiteSpace(n))),

                ClassId = entity.ClassId,
                ClassName = entity.Class?.Name ?? string.Empty,

                DivisionId = entity.DivisionId,
                DivisionName = entity.Division?.Name ?? string.Empty,

                AcademicYear = entity.AcademicYear,

                SpcResultCognitiveDataEntryDtos = entity.SpcStudentProgressResultCognitiveEntries?.Select(entry => new GetSpcResultCognitiveDataEntryDto
                {
                    ItemId = entry.ItemId,
                    ItemName = entry.SpcCognitiveSectionItem?.ItemName ?? string.Empty,
                    LevelId = entry.LevelId,
                    LevelName = entry.SpcCognitivePerformanceLevel?.LevelName ?? string.Empty,
                    SectionId = entry.SpcCognitiveSectionItem?.SectionId ?? 0,
                    SectionName = entry.SpcCognitiveSectionItem?.SpcCognitiveSection?.SectionName ?? string.Empty,
                }).ToList() ?? new List<GetSpcResultCognitiveDataEntryDto>()
            };
        }

        public static void ToUpdateSpcResultCognitiveDto(UpdateSpcResultCognitiveDto dto, SpcStudentProgressResultCognitive entity)
        {
            entity.StudentId = dto.StudentId;
            entity.TeacherId = dto.TeacherId;
            entity.ClassId = dto.ClassId;
            entity.DivisionId = dto.DivisionId;
            entity.AcademicYear = dto.AcademicYear;
        }

    }
}
