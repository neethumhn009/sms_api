using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class SpcResultPublicationRepository : ISpcResultPublicationRepository
    {
        private readonly ApplicationDbContext _context;

        public SpcResultPublicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SpcStudentProgressResultPublication> CreateAsync(SpcStudentProgressResultPublication entity)
        {
            bool exists = await _context.SpcStudentProgressResultPublications
        .AnyAsync(p => p.ParentId == entity.ParentId
                       && p.StudentId == entity.StudentId
                       && p.AcademicYearId == entity.AcademicYearId);

            if (exists)
                throw new InvalidOperationException("A publication for this student and academic year already exists.");
            _context.SpcStudentProgressResultPublications.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<SpcStudentProgressResultPublication?> GetByParentIdAsync(string parentId, int? studentId,int? academicYearId)
        {
            var query = _context.SpcStudentProgressResultPublications
                .Include(p => p.AcademicYear)
                .Include(p => p.Student)
                    .ThenInclude(s => s.Class)
                    .Include(p => p.Student)
                    .ThenInclude(s => s.School)
                .Include(p => p.Student)
                    .ThenInclude(s => s.Division)
                .Include(p => p.CognitiveResult)
                    .ThenInclude(c => c.SpcStudentProgressResultCognitiveEntries)
                        .ThenInclude(e => e.SpcCognitiveSectionItem)
                        .ThenInclude(e => e.SpcCognitiveSection)
                        .ThenInclude(e => e.SpcTemplate)
                .Include(p => p.CognitiveResult)
                    .ThenInclude(c => c.SpcStudentProgressResultCognitiveEntries)
                        .ThenInclude(e => e.SpcCognitivePerformanceLevel)
                .Include(p => p.CompetencyResult)
                    .ThenInclude(c => c.SpcStudentProgressResultCompetencyItems)
                        .ThenInclude(i => i.Item)
                        .ThenInclude(i => i.SubSection)
                        .ThenInclude(ss => ss.Section)
                        .ThenInclude(e => e.Template)
                .Include(p => p.CompetencyResult)
                    .ThenInclude(c => c.SpcStudentProgressResultCompetencyItems)
                        .ThenInclude(i => i.Entries)
                            .ThenInclude(e => e.Term)
                .Include(p => p.CompetencyResult)
                    .ThenInclude(c => c.SpcStudentProgressResultCompetencyItems)
                        .ThenInclude(i => i.Entries)
                            .ThenInclude(e => e.Grade)
                .Include(p => p.RemarkResult)
                .Where(p => p.ParentId == parentId && !p.Parent.IsDeleted);

            if (studentId.HasValue)
                query = query.Where(p => p.StudentId == studentId.Value);

            if (academicYearId.HasValue)
                query = query.Where(p => p.AcademicYearId == academicYearId.Value);

            return await query.FirstOrDefaultAsync();
        }
    }
}
