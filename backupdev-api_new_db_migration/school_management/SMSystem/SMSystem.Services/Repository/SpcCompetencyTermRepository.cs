using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcCompetencyTermDTO;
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
    public class SpcCompetencyTermRepository : ISpcCompetencyTermInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcCompetencyTermRepository> _logger;

        public SpcCompetencyTermRepository(ApplicationDbContext context, ILogger<SpcCompetencyTermRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SpcCompetencyTerm> CreateTermAsync(SpcCompetencyTerm entity)
        {
            await _context.SpcCompetencyTerms.AddAsync(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Competency term created: {Name}", entity.TermName);
            return entity;
        }

        public async Task<List<SpcCompetencyTerm>> GetAllCompetencyTermsAsync(int? templateId)
        {
            try
            {
                var query = _context.SpcCompetencyTerms
                                    .Include(x => x.SpcTemplate)
                                    .Where(x => !x.IsDeleted);

                if (templateId.HasValue)
                    query = query.Where(x => x.TemplateId == templateId.Value);

                var list = await query.ToListAsync();
                _logger.LogInformation("Fetched {Count} competency terms for TemplateId: {TemplateId}", list.Count, templateId);
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching competency terms with TemplateId: {TemplateId}", templateId);
                throw;
            }
        }

        public async Task<SpcCompetencyTerm?> GetByIdAsync(int id)
        {
            return await _context.SpcCompetencyTerms
                .FirstOrDefaultAsync(t => t.TermId == id && !t.IsDeleted);
        }

        public async Task<SpcCompetencyTerm> UpdateTermAsync(UpdateSpcCompetencyTermDto dto)
        {
            var entity = await GetByIdAsync(dto.Id);
            if (entity == null)
                throw new KeyNotFoundException($"Term with ID {dto.Id} not found");

            SpcCompetencyTermMapper.UpdateEntity(entity, dto);
            _context.SpcCompetencyTerms.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.SpcCompetencyTerms.FirstOrDefaultAsync(t => t.TermId == id);
            if (entity == null)
                return false;

            entity.IsDeleted = true;
            _context.SpcCompetencyTerms.Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
