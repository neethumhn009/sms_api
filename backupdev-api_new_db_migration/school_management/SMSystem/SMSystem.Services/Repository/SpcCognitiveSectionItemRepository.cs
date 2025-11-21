using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO;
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
    public class SpcCognitiveSectionItemRepository : ISpcCognitiveSectionItemInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcCognitiveSectionItemRepository> _logger;

        public SpcCognitiveSectionItemRepository(ApplicationDbContext context, ILogger<SpcCognitiveSectionItemRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SpcCognitiveSectionItem> CreateItemAsync(SpcCognitiveSectionItem entity)
        {
            await _context.SpcCognitiveSectionItems.AddAsync(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Cognitive item created: {ItemName}", entity.ItemName);
            return entity;
        }

        public async Task<SpcCognitiveSectionItem> UpdateItemAsync(UpdateSpcCognitiveSectionItemDto dto)
        {
            var item = await _context.SpcCognitiveSectionItems
                                     .FirstOrDefaultAsync(i => i.ItemId == dto.ItemId && !i.IsDeleted);

            if (item == null)
                throw new KeyNotFoundException($"Item with ID {dto.ItemId} not found.");

            dto.ToUpdateSpcCognitiveSectionItemDto(item); 

            _context.SpcCognitiveSectionItems.Update(item);
            await _context.SaveChangesAsync();

            return item;
        }


        public async Task<bool> DeleteItemAsync(int id)
        {
            var entity = await _context.SpcCognitiveSectionItems.FindAsync(id);
            if (entity == null || entity.IsDeleted)
                return false;

            entity.IsDeleted = true;
            _context.SpcCognitiveSectionItems.Update(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Soft deleted SpcCognitiveSectionItem with ID {ItemId}", id);
            return true;
        }

    }
}
