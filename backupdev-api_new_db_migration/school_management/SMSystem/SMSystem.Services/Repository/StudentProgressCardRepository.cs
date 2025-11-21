using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentProgressCardDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class StudentProgressCardRepository : IStudentProgressCardInterface
    {
        private readonly ApplicationDbContext _context;

        public StudentProgressCardRepository (ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<StudentProgressDto>> GetCombinedProgressBySchoolIdAsync(int schoolId, StudentProgressQueryDto query)
        {
            var studentsQuery = _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .Include(s => s.AcademicYear)
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted);

            if (query.ClassId.HasValue)
                studentsQuery = studentsQuery.Where(s => s.ClassId == query.ClassId.Value);
            if (query.DivisionId.HasValue)
                studentsQuery = studentsQuery.Where(s => s.DivisionId == query.DivisionId.Value);
            if (query.AcademicYearId.HasValue)
                studentsQuery = studentsQuery.Where(s => s.AcademicYearId == query.AcademicYearId.Value);
            if (!string.IsNullOrEmpty(query.StudentName))
                studentsQuery = studentsQuery.Where(s => s.FirstName.Contains(query.StudentName));

            var students = await studentsQuery
                .OrderBy(s => s.RollNo ?? int.MaxValue)
                .ToListAsync();
            if (!students.Any()) return new List<StudentProgressDto>();



            var studentIds = students.Select(s => s.StudentId).ToList();
            var parentList = await _context.ParentStudents
             .Include(ps => ps.Parent)
             .Where(ps => studentIds.Contains(ps.StudentId) && ps.Parent.isParentLoginRequired == true)
             .ToListAsync();

            var parentMap = parentList
                .ToLookup(ps => ps.StudentId, ps => ps.ParentId); // group by StudentId in-memory



            // Get all result IDs
            var cognitiveResults = await _context.SpcStudentProgressResultCognitives
                .Where(c => studentIds.Contains(c.StudentId) && !c.IsDeleted)
                .ToListAsync();

            var competencyResults = await _context.SpcStudentProgressResultCompetencies
                .Where(c => studentIds.Contains(c.StudentId) && !c.IsDeleted)
                .ToListAsync();

            var remarkResults = await _context.SpcStudentProgressResultRemarks
                .Where(r => studentIds.Contains(r.StudentId) && !r.IsDeleted)
                .ToListAsync();

            var cognitiveProgress = await GetSchoolCognitiveProgressAsync(schoolId, query.ClassId);
            var competencyProgress = await GetSchoolCompetencyProgressAsync(schoolId, query.ClassId);
            var publishedStudentIds = await _context.SpcStudentProgressResultPublications
                .Where(p => studentIds.Contains(p.StudentId))
                .Select(p => p.StudentId)
                .Distinct()
                .ToListAsync();

            var result = new List<StudentProgressDto>();

            foreach (var student in students)
            {
                var cog = cognitiveProgress.FirstOrDefault(p => p.StudentId == student.StudentId);
                var comp = competencyProgress.FirstOrDefault(p => p.StudentId == student.StudentId);

                double totalProgress = 0;
                int count = 0;

                if (cog != null)
                {
                    totalProgress += cog.ProgressPercent;
                    count++;
                }

                if (comp != null)
                {
                    totalProgress += comp.ProgressPercent;
                    count++;
                }

                double overallProgress = count > 0 ? Math.Round(totalProgress / count, 2) : 0;

                var statusEnum = overallProgress >= 100 ? ProgressStatus.Completed : ProgressStatus.Pending;

                var dto = new StudentProgressDto
                {
                    StudentId = student.StudentId,
                    StudentName = $"{student.FirstName ?? string.Empty} {student.MiddelName ?? string.Empty} {student.LastName ?? string.Empty}",
                    ProfilePic = student.ProfileImageName,
                    ClassId = student.ClassId,
                    ClassName = student.Class?.Name,
                    DivisionId = student.DivisionId,
                    DivisionName = student.Division?.Name,
                    AcademicYearId = student.AcademicYearId,
                    OverallProgress = overallProgress,
                    ProgressStatus = statusEnum,
                    Status = statusEnum.ToString(),
                    CognitiveResultId = cognitiveResults.FirstOrDefault(x => x.StudentId == student.StudentId)?.Id ?? 0,
                    CompetencyResultId = competencyResults.FirstOrDefault(x => x.StudentId == student.StudentId)?.Id ?? 0,
                    RemarkResultId = remarkResults.FirstOrDefault(x => x.StudentId == student.StudentId)?.Id ?? 0,
                    Remark = remarkResults.FirstOrDefault(x => x.StudentId == student.StudentId)?.RemarkText,
                    LoginIds = parentMap.Contains(student.StudentId)
                        ? parentMap[student.StudentId].ToList()
                        : new List<string>(),
                    IsPublished = publishedStudentIds.Contains(student.StudentId)
                };

                result.Add(dto);
            }

            if (query.ProgressStatus.HasValue)
            {
                result = result
                    .Where(r => r.ProgressStatus == query.ProgressStatus.Value)
                    .ToList();
            }

            return result;
        }







        public async Task<List<CognitiveProgressResponseDto>> GetSchoolCognitiveProgressAsync(int schoolId, int? classId)
        {
            var students = await _context.Students
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
                .Where(s => !classId.HasValue || s.ClassId == classId.Value)
                .ToListAsync();

            if (!students.Any())
                throw new Exception("No students found.");

            var studentIds = students.Select(s => s.StudentId).ToList();

            // Step 1: Get distinct (StudentId, ItemId, TemplateId) triplets
            var studentProgress = await _context.SpcStudentProgressResultCognitiveEntries
                .Include(e => e.StudentProgressResultCognitive)
                .Include(e => e.SpcCognitiveSectionItem)
                    .ThenInclude(i => i.SpcCognitiveSection)
                .Where(e => studentIds.Contains(e.StudentProgressResultCognitive.StudentId))
                .Select(e => new
                {
                    StudentId = e.StudentProgressResultCognitive.StudentId,
                    ItemId = e.ItemId,
                    TemplateId = e.SpcCognitiveSectionItem.SpcCognitiveSection.TemplateId
                })
                .Distinct()
                .ToListAsync();

            // Step 2: Group progress entries by student + template
            var groupedProgress = studentProgress
                .GroupBy(e => new { e.StudentId, e.TemplateId })
                .ToList();

            var results = new List<CognitiveProgressResponseDto>();

            foreach (var student in students)
            {
                var studentTemplateGroups = groupedProgress
                    .Where(g => g.Key.StudentId == student.StudentId)
                    .ToList();

                if (!studentTemplateGroups.Any())
                {
                    results.Add(new CognitiveProgressResponseDto
                    {
                        StudentId = student.StudentId,
                        CompletedItems = 0,
                        TotalItems = 0,
                        ProgressPercent = 0
                    });
                    continue;
                }

                int totalCompleted = 0;
                int totalPossible = 0;

                foreach (var group in studentTemplateGroups)
                {
                    int templateId = group.Key.TemplateId;

                    int totalItems = await _context.SpcCognitiveSectionItems
                        .Where(i => i.SpcCognitiveSection.TemplateId == templateId && !i.IsDeleted
                         && !i.SpcCognitiveSection.IsDeleted)
                        .Select(i => i.ItemId)
                        .CountAsync();

                    int completedItems = group
                        .Select(x => x.ItemId)
                        .Count();

                    totalCompleted += completedItems;
                    totalPossible += totalItems;
                }

                double progressPercent = totalPossible > 0
                    ? Math.Min(Math.Round(totalCompleted * 100.0 / totalPossible, 2), 100)
                    : 0;

                results.Add(new CognitiveProgressResponseDto
                {
                    StudentId = student.StudentId,
                    CompletedItems = totalCompleted,
                    TotalItems = totalPossible,
                    ProgressPercent = progressPercent
                });
            }

            return results;
        }




        public async Task<List<CompetencyProgressResponseDto>> GetSchoolCompetencyProgressAsync(int schoolId, int? classId)
        {
            // 1. Get all students in the school (filtered by class if provided)
            var students = await _context.Students
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
                .Where(s => !classId.HasValue || s.ClassId == classId.Value)
                .ToListAsync();

            if (!students.Any())
                throw new Exception("No students found.");

            var studentIds = students.Select(s => s.StudentId).ToList();

            // 2. Get distinct completed item+term per student
            var studentProgress = await _context.SpcStudentProgressResultCompetencyEntries
                .Include(e => e.ItemResult)
                    .ThenInclude(i => i.Result)
                .Include(e => e.ItemResult)
                    .ThenInclude(i => i.Item)
                        .ThenInclude(i => i.SubSection)
                            .ThenInclude(ss => ss.Section)
                .Where(e => studentIds.Contains(e.ItemResult.Result.StudentId))
                .Select(e => new
                {
                    StudentId = e.ItemResult.Result.StudentId,
                    ItemId = e.ItemResult.ItemId,
                    TermId = e.TermId,
                    TemplateId = e.ItemResult.Item.SubSection.Section.TemplateId
                })
                .Distinct()
                .ToListAsync();

            // 3. Process each student
            var results = new List<CompetencyProgressResponseDto>();

            foreach (var student in students)
            {
                var studentEntries = studentProgress
                    .Where(x => x.StudentId == student.StudentId)
                    .ToList();

                if (!studentEntries.Any())
                {
                    results.Add(new CompetencyProgressResponseDto
                    {
                        StudentId = student.StudentId,
                        CompletedItems = 0,
                        TotalItems = 0,
                        ProgressPercent = 0
                    });
                    continue;
                }

                var templateId = studentEntries.First().TemplateId;

                // 4. Total items for the template
                int totalItems = await _context.SpcCompetencySectionItems
                    .Where(i => i.SubSection.Section.TemplateId == templateId && !i.IsDeleted)
                    .CountAsync();

                // 5. Total terms for the template
                int totalTerms = await _context.SpcCompetencyTerms
                    .Where(t => t.TemplateId == templateId && !t.IsDeleted)
                    .CountAsync();

                int totalPossibleEntries = totalItems * totalTerms;

                // 6. Get completed item+term combinations
                int completedEntries = studentEntries
                    .Select(e => new { e.ItemId, e.TermId })
                    .Distinct()
                    .Count();

                // Clamp completed entries if more than possible
                completedEntries = Math.Min(completedEntries, totalPossibleEntries);

                // ✅ Completed terms = distinct TermIds student has entries for
                int completedTerms = studentEntries
                    .Select(e => e.TermId)
                    .Distinct()
                    .Count();

                // 7. Calculate percent
                double progressPercent = totalPossibleEntries > 0
                    ? Math.Round((completedEntries * 100.0) / totalPossibleEntries, 2)
                    : 0;

                results.Add(new CompetencyProgressResponseDto
                {
                    StudentId = student.StudentId,
                    CompletedItems = completedEntries,
                    TotalItems = totalPossibleEntries,
                    CompletedTerms = completedTerms,
                    TotalTerms = totalTerms,
                    ProgressPercent = progressPercent
                });

            }

            return results;
        }


    }
}
