using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcCompetencyGradeDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class SpcCompetencyGradeRepository : ISpcCompetencyGradeInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcCompetencyGradeRepository> _logger;

        public SpcCompetencyGradeRepository(ApplicationDbContext context, ILogger<SpcCompetencyGradeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<SpcCompetencyGrade>> CreateGradesAsync(List<SpcCompetencyGrade> entities)
        {
            await _context.SpcCompetencyGrades.AddRangeAsync(entities);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created {Count} competency grades for TemplateId: {TemplateId}",
                entities.Count, entities.FirstOrDefault()?.TemplateId);

            return entities;
        }


        public async Task<List<SpcCompetencyGrade>> GetAllGradesAsync(int? templateId)
        {
            try
            {
                var query = _context.SpcCompetencyGrades
                    .Include(g => g.SpcTemplate)
                    .Where(g => !g.IsDeleted);

                if (templateId.HasValue)
                    query = query.Where(g => g.TemplateId == templateId.Value);

                var list = await query.ToListAsync();
                _logger.LogInformation("Fetched {Count} competency grades for TemplateId: {TemplateId}", list.Count, templateId);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching competency grades for TemplateId: {TemplateId}", templateId);
                throw;
            }
        }

        public async Task<SpcCompetencyGrade?> GetByIdAsync(int id)
        {
            return await _context.SpcCompetencyGrades
                                 .FirstOrDefaultAsync(x => x.GradeId == id && !x.IsDeleted);
        }

        public async Task<SpcCompetencyGrade> UpdateGradeAsync(UpdateSpcCompetencyGradeDto dto)
        {
            var entity = await GetByIdAsync(dto.Id);
            if (entity == null)
                throw new KeyNotFoundException($"Grade with ID {dto.Id} not found.");

            SpcCompetencyGradeMapper.UpdateEntity(entity, dto);
            _context.SpcCompetencyGrades.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteGradeAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
                return false;

            entity.IsDeleted = true;
            _context.SpcCompetencyGrades.Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
