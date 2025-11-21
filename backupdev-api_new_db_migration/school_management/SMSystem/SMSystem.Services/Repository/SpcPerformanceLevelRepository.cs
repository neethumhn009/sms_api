using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcPerformanceLevelDTO;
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
    public class SpcPerformanceLevelRepository : ISpcPerformanceLevelInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcPerformanceLevelRepository> _logger;

        public SpcPerformanceLevelRepository(ApplicationDbContext context, ILogger<SpcPerformanceLevelRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<SpcCognitivePerformanceLevel>> CreatePerformanceLevelsAsync(List<SpcCognitivePerformanceLevel> entities)
        {
            try
            {
                await _context.SpcCognitivePerformanceLevels.AddRangeAsync(entities);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Performance levels created successfully for TemplateId: {TemplateId}", entities.FirstOrDefault()?.TemplateId);
                return entities;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating performance levels.");
                throw;
            }
        }

        public async Task<List<SpcCognitivePerformanceLevel>> GetAllPerformanceLevelsAsync(int? templateId)
        {
            try
            {
                var query = _context.SpcCognitivePerformanceLevels
                                    .Where(x => !x.IsDeleted);

                if (templateId.HasValue)
                    query = query.Where(x => x.TemplateId == templateId.Value);

                var list = await query.ToListAsync();
                _logger.LogInformation("Fetched {Count} performance levels for TemplateId: {TemplateId}", list.Count, templateId);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching performance levels with TemplateId: {TemplateId}", templateId);
                throw;
            }
        }

        public async Task<SpcCognitivePerformanceLevel?> GetByIdAsync(int id)
        {
            return await _context.SpcCognitivePerformanceLevels
                                 .FirstOrDefaultAsync(x => x.LevelId == id && !x.IsDeleted);
        }

        public async Task<SpcCognitivePerformanceLevel> UpdatePerformanceLevelAsync(UpdateSpcCognitivePerformanceLevelDto dto)
        {
            var entity = await _context.SpcCognitivePerformanceLevels
                                       .FirstOrDefaultAsync(x => x.LevelId == dto.Id && !x.IsDeleted);

            if (entity == null)
                throw new KeyNotFoundException($"Performance level with ID {dto.Id} not found.");

            SpcPerformanceLevelMapper.UpdateEntity(entity, dto);

            _context.SpcCognitivePerformanceLevels.Update(entity);
            await _context.SaveChangesAsync();

            return entity;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var level = await _context.SpcCognitivePerformanceLevels
                                      .FirstOrDefaultAsync(x => x.LevelId == id);
            if (level == null)
                return false;

            level.IsDeleted = true;
            _context.SpcCognitivePerformanceLevels.Update(level);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
