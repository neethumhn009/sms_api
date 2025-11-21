using Microsoft.EntityFrameworkCore.ChangeTracking;
using SMSystem.Entity.ModelDTO.StudentFeeAssignmentRuleDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StudentFeeAssignmentRuleMapper
    {
        public static StudentFeeAssignmentRule ToEntity(StudentFeeAssignmentRuleRequestDto dto)
        {
            var entity = new StudentFeeAssignmentRule
            {
                SchoolId = dto.SchoolId,
                AcademicYearId = dto.AcademicYearId,
                FeeAssignmentRuleName = dto.FeeAssignmentRuleName,
                AssignmentRule = dto.AssignmentRule,
                FeeCategoryId = dto.FeeCategoryId,
                AssignmentApplicable = dto.AssignmentApplicable,
                Remarks = dto.Remarks,
                DisplayMessage = dto.DisplayMessage,
                IsActive = dto.IsActive,
            };
            if (dto.Students != null)
                entity.StudentFeeAssignmentRuleStudents = dto.Students
                    .Select(a => new StudentFeeAssignmentRuleStudent { StudentId = a.StudentId })
                    .ToList();

            if (dto.Adjustments != null)
                entity.StudentFeeAssignmentRuleAdjusts = dto.Adjustments
                    .Select(a => new StudentFeeAssignmentRuleAdjust { AdjustId = a.AdjustId })
                    .ToList();

            if (dto.Fines != null)
                entity.StudentFeeAssignmentRuleFines = dto.Fines
                    .Select(f => new StudentFeeAssignmentRuleFine { FineId = f.FineId })
                    .ToList();

            if (dto.Stages != null)
                entity.StudentFeeAssignmentRuleStages = dto.Stages
                    .Select(s => new StudentFeeAssignmentRuleStage { AcademicStageId = s.AcademicStageId })
                    .ToList();

            if (dto.Periods != null)
                entity.StudentFeeAssignmentRulePeriods = dto.Periods
                    .Select(p => new StudentFeeAssignmentRulePeriod
                    {
                        TermId = p.TermId,
                        Year = p.Year,
                        Month = p.Month,
                        Amount = p.Amount,
                        AdjustTypeId = p.AdjustTypeId,
                        GracePeriod = p.GracePeriod,
                        DueDate = p.DueDate,
                    })
                    .ToList();

            if (dto.Classes != null)   
                entity.StudentFeeAssignmentRuleClasses = dto.Classes
                    .Select(c => new StudentFeeAssignmentRuleClass { ClassId = c.ClassId })
                    .ToList();

            if (dto.Streams != null)
                entity.StudentFeeAssignmentRuleStreams = dto.Streams
                    .Select(c => new StudentFeeAssignmentRuleStream { StreamId = c.StreamId })
                    .ToList();

            return entity;
        }
        public static StudentFeeAssignmentRule ToCopy(StudentFeeAssignmentRule src, int targetAcademicYearId)
        {
            var copy = new StudentFeeAssignmentRule
            {
                SchoolId = src.SchoolId,
                AcademicYearId = targetAcademicYearId,
                FeeAssignmentRuleName = src.FeeAssignmentRuleName,
                AssignmentRule = src.AssignmentRule,
                FeeCategoryId = src.FeeCategoryId,
                AssignmentApplicable = src.AssignmentApplicable,
                Remarks = src.Remarks,
                IsActive = src.IsActive,
                DisplayMessage = src.DisplayMessage,
                Publish = false,
                CreatedDate = DateTime.UtcNow
            };

            // Copy children tables

            copy.StudentFeeAssignmentRulePeriods =
                src.StudentFeeAssignmentRulePeriods?
                .Select(p => new StudentFeeAssignmentRulePeriod
                {
                    TermId = p.TermId,
                    Year = p.Year,
                    Month = p.Month,
                    Amount = p.Amount,
                    AdjustTypeId = p.AdjustTypeId,
                    GracePeriod = p.GracePeriod,
                    DueDate = p.DueDate,
                    OverDueDate = p.OverDueDate
                }).ToList();

            copy.StudentFeeAssignmentRuleStudents =
                src.StudentFeeAssignmentRuleStudents?
                .Select(s => new StudentFeeAssignmentRuleStudent { StudentId = s.StudentId }).ToList();

            copy.StudentFeeAssignmentRuleAdjusts =
                src.StudentFeeAssignmentRuleAdjusts?
                .Select(a => new StudentFeeAssignmentRuleAdjust { AdjustId = a.AdjustId }).ToList();

            copy.StudentFeeAssignmentRuleFines =
                src.StudentFeeAssignmentRuleFines?
                .Select(f => new StudentFeeAssignmentRuleFine { FineId = f.FineId }).ToList();

            copy.StudentFeeAssignmentRuleStages =
                src.StudentFeeAssignmentRuleStages?
                .Select(s => new StudentFeeAssignmentRuleStage { AcademicStageId = s.AcademicStageId }).ToList();

            copy.StudentFeeAssignmentRuleClasses =
                src.StudentFeeAssignmentRuleClasses?
                .Select(c => new StudentFeeAssignmentRuleClass { ClassId = c.ClassId }).ToList();

            copy.StudentFeeAssignmentRuleStreams =
                src.StudentFeeAssignmentRuleStreams?
                .Select(c => new StudentFeeAssignmentRuleStream { StreamId = c.StreamId }).ToList();

            return copy;
        }

        public static StudentFeeAssignmentRuleResponseDto ToResponseDto(StudentFeeAssignmentRule entity)
        {
            return new StudentFeeAssignmentRuleResponseDto
            {
                Id = entity.Id,
                SchoolId = entity.SchoolId,
                School = entity.School.SchoolName,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear.Description,
                FeeAssignmentRuleName = entity.FeeAssignmentRuleName,
                AssignmentRule = entity.AssignmentRule,
                Assignment = entity.AssignmentRule.ToString(),
                FeeCategoryId = entity.FeeCategoryId,
                FeeCategory = entity.FeeCategory?.CategoryName ?? string.Empty,
                FeeCategoryType = entity.FeeCategory?.CategoryType ?? null,
                CategoryType = entity.FeeCategory?.CategoryType.ToString() ?? string.Empty,
                AssignmentApplicable = entity.AssignmentApplicable,
                Applicable = entity.AssignmentApplicable.ToString(),
                PublishDate = entity.PublishDate,
                IsPublish = entity.Publish,
                Remarks = entity.Remarks,
                IsActive = entity.IsActive,
                IsTeacherMarked = entity.IsTeacherMarked,
                DisplayMessage = entity.DisplayMessage,

                Adjustments = entity.StudentFeeAssignmentRuleAdjusts
                    .Select(a => new StudentFeeAssignmentRuleAdjustResponseDto
                    {
                        Id = a.Id,
                        AdjustId = a.AdjustId,
                        AdjustmentName = a.FeeAdjustmentRule?.AdjustmentName
                    }).ToList(),

                Fines = entity.StudentFeeAssignmentRuleFines
                    .Select(f => new StudentFeeAssignmentRuleFineResponseDto
                    {
                        Id = f.Id,
                        FineId = f.FineId,
                        FineName = f.StudentFeeFine?.FineName
                    }).ToList(),

                Stages = entity.StudentFeeAssignmentRuleStages
                    .Select(s => new StudentFeeAssignmentRuleStageResponseDto
                    {
                        Id = s.Id,
                        AcademicStageId = s.AcademicStageId,
                        StageName = s.AcademicStage?.levelName
                    }).ToList(),

                Periods = entity.StudentFeeAssignmentRulePeriods
                    .Select(p => new StudentFeeAssignmentRulePeriodResponseDto
                    {
                        Id = p.Id,
                        TermId = p.TermId,
                        TermName = p.Term?.TermName,
                        Year = p.Year,
                        Month = p.Month,
                        FeeMonth = p.Month.ToString(),
                        Amount = p.Amount,
                        GracePeriod = p.GracePeriod,
                        DueDate = p.DueDate,
                        OverDueDate = p.OverDueDate,
                        AdjustTypeId = p.AdjustTypeId,
                        AdjustmentTypeName = p.FeeAdjustmentType?.FeeAdjustType.ToString() ?? string.Empty,

                    }).ToList(),

                Classes = entity.StudentFeeAssignmentRuleClasses
                    .Select(c => new StudentFeeAssignmentRuleClassResponseDto
                    {
                        Id = c.Id,
                        ClassId = c.ClassId,
                        ClassName = c.Class?.Name
                    }).ToList(),

                Streams = entity.StudentFeeAssignmentRuleStreams
                    .Select(c => new StudentFeeAssignmentRuleStreamResponseDto
                    {
                        Id = c.Id,
                        StreamId = c.StreamId,
                        StreamName = c.StreamSchool?.streamName,
                        LevelName = c.StreamSchool?.AcademicsStage?.levelName ?? string.Empty,
                    }).ToList(),

                Students = entity.StudentFeeAssignmentRuleStudents
                    .Select(c => new StudentFeeAssignmentRuleStudentResponseDto
                    {
                        Id = c.Id,
                        StudentId = c.StudentId,
                        StudentName = c.Student?.FirstName + " " + c.Student?.MiddelName + " " + c.Student?.LastName ,
                    }).ToList()
            };
        }
        public static IEnumerable<StudentFeeAssignmentRuleResponseDto> ToResponseDto(IEnumerable<StudentFeeAssignmentRule> entities)
        {
            return entities.Select(e => ToResponseDto(e));
        }


           

            public static StudentFeeAssignmentRuleUpdateDto ToUpdateDto(StudentFeeAssignmentRule entity)
            {
                return new StudentFeeAssignmentRuleUpdateDto
                {
                    Id = entity.Id,
                    SchoolId = entity.SchoolId,
                    AcademicYearId = entity.AcademicYearId,
                    FeeAssignmentRuleName = entity.FeeAssignmentRuleName,
                    AssignmentRule = entity.AssignmentRule,
                    FeeCategoryId = entity.FeeCategoryId,
                    AssignmentApplicable = entity.AssignmentApplicable,
                    PublishDate = entity.PublishDate,
                    Remarks = entity.Remarks,
                    DisplayMessage = entity.DisplayMessage,
                    IsActive = entity.IsActive,

                    Students = entity.StudentFeeAssignmentRuleStudents?
                        .Select(s => new StudentFeeAssignmentRuleStudentUpdateDto
                        {
                            Id = s.Id,
                            StudentId = s.StudentId
                        }).ToList(),

                    Classes = entity.StudentFeeAssignmentRuleClasses?
                        .Select(c => new StudentFeeAssignmentRuleClassUpdateDto
                        {
                            Id = c.Id,
                            ClassId = c.ClassId
                        }).ToList(),

                    Streams = entity.StudentFeeAssignmentRuleStreams?
                        .Select(c => new StudentFeeAssignmentRuleStreamUpdateDto
                        {
                            Id = c.Id,
                            StreamId = c.StreamId
                        }).ToList(),

                    Stages = entity.StudentFeeAssignmentRuleStages?
                        .Select(s => new StudentFeeAssignmentRuleStageUpdateDto
                        {
                            Id = s.Id,
                            AcademicStageId = s.AcademicStageId
                        }).ToList(),

                    Periods = entity.StudentFeeAssignmentRulePeriods?
                        .Select(p => new StudentFeeAssignmentRulePeriodUpdateDto
                        {
                            Id = p.Id,
                            TermId = p.TermId,
                            Year = p.Year,
                            Month = p.Month,
                            Amount = p.Amount,
                            AdjustTypeId = p.AdjustTypeId,
                            GracePeriod = p.GracePeriod,
                            DueDate = p.DueDate,
                            OverDueDate = p.OverDueDate
                        }).ToList(),

                    Adjustments = entity.StudentFeeAssignmentRuleAdjusts?
                        .Select(a => new StudentFeeAssignmentRuleAdjustUpdateDto
                        {
                            Id = a.Id,
                            AdjustId = a.AdjustId
                        }).ToList(),

                    Fines = entity.StudentFeeAssignmentRuleFines?
                        .Select(f => new StudentFeeAssignmentRuleFineUpdateDto
                        {
                            Id = f.Id,
                            FineId = f.FineId
                        }).ToList()
                };
            }
        }
}
