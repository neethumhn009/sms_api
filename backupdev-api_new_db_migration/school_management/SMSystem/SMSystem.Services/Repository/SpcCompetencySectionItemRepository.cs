using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionItemDTO;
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
    public class SpcCompetencySectionItemRepository : ISpcCompetencySectionItemInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcCompetencySectionItemRepository> _logger;

        public SpcCompetencySectionItemRepository(ApplicationDbContext context, ILogger<SpcCompetencySectionItemRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SpcCompetencySectionItem> CreateItemAsync(SpcCompetencySectionItem entity)
        {
            await _context.SpcCompetencySectionItems.AddAsync(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Competency section item created: {Name}", entity.ItemName);
            return entity;
        }

        public async Task<SpcCompetencySectionItem> UpdateItemAsync(UpdateSpcCompetencySectionItemDto dto)
        {
            var item = await _context.SpcCompetencySectionItems
                                     .FirstOrDefaultAsync(i => i.ItemId == dto.ItemId && !i.IsDeleted);

            if (item == null)
                throw new KeyNotFoundException($"Item with ID {dto.ItemId} not found.");

            dto.ToUpdateSpcCompetencySectionItemDto(item); // Extension method in Mapper

            _context.SpcCompetencySectionItems.Update(item);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated competency item: {ItemId}", item.ItemId);
            return item;
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            var entity = await _context.SpcCompetencySectionItems.FindAsync(id);
            if (entity == null || entity.IsDeleted)
                return false;

            entity.IsDeleted = true;
            _context.SpcCompetencySectionItems.Update(entity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Soft deleted SpcCompetencySectionItem with ID {ItemId}", id);
            return true;
        }
    }
}
