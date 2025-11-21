using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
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
    public class SpcCognitiveSectionRepository : ISpcCognitiveSectionInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcCognitiveSectionRepository> _logger;
        private readonly ISpcTemplateInterface _spcTemplateInterface;

        public SpcCognitiveSectionRepository(ApplicationDbContext context,
            ILogger<SpcCognitiveSectionRepository> logger,
            ISpcTemplateInterface spcTemplateInterface)
        {
            _context = context;
            _logger = logger;
            _spcTemplateInterface = spcTemplateInterface;
        }

        public async Task<SpcCognitiveSection> CreateSectionAsync(SpcCognitiveSection entity)
        {
            var template = await _spcTemplateInterface.GetSpcTemplateByIdAsync(entity.TemplateId);
            if (template == null || template.Remarks != true)
            {
                throw new InvalidOperationException("Cognitive section is not enabled in this template.");
            }
            await _context.SpcCognitiveSections.AddAsync(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Cognitive section created: {Name}", entity.SectionName);
            return entity;
        }

        public async Task<SpcCognitiveSection> UpdateSectionAsync(UpdateSpcCognitiveSectionDto dto)
        {
            var section = await _context.SpcCognitiveSections
                .Include(s => s.SectionItems)
                .FirstOrDefaultAsync(s => s.SectionId == dto.SectionId && !s.IsDeleted);

            if (section == null)
                throw new KeyNotFoundException("Section not found");

            SpcCognitiveSectionMapper.ToUpdateSpcCognitiveSectionDto(section, dto);

            var existingItems = section.SectionItems ?? new List<SpcCognitiveSectionItem>();

            var updatedItemIds = dto.Items.Where(i => i.ItemId.HasValue).Select(i => i.ItemId.Value).ToList();

            // 1. Delete removed items
            var toDelete = existingItems.Where(x => !updatedItemIds.Contains(x.ItemId)).ToList();
            _context.SpcCognitiveSectionItems.RemoveRange(toDelete);

            // 2. Update existing
            foreach (var itemDto in dto.Items.Where(i => i.ItemId.HasValue))
            {
                var item = existingItems.FirstOrDefault(x => x.ItemId == itemDto.ItemId);
                if (item != null)
                {
                    item.ItemName = itemDto.ItemName;
                }
            }

            // 3. Add new
            foreach (var newItem in dto.Items.Where(i => !i.ItemId.HasValue))
            {
                section.SectionItems.Add(new SpcCognitiveSectionItem
                {
                    ItemName = newItem.ItemName,
                });
            }

            await _context.SaveChangesAsync();
            return section;
        }

        public async Task<List<SpcCognitiveSection>> GetSectionsByTemplateIdAsync(int templateId)
        {
            try
            {
                var list = await _context.SpcCognitiveSections
                    .Include(s => s.SpcTemplate)
                    .Include(s => s.SectionItems.Where(i => !i.IsDeleted))
                    .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                    .ToListAsync();

                _logger.LogInformation("Fetched {Count} cognitive sections for TemplateId: {TemplateId}", list.Count, templateId);

                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cognitive sections with TemplateId: {TemplateId}", templateId);
                throw;
            }
        }

        public async Task<bool> DeleteSectionAsync(int sectionId)
        {
            try
            {
                var section = await _context.SpcCognitiveSections
                    .Include(s => s.SectionItems)
                    .FirstOrDefaultAsync(s => s.SectionId == sectionId && !s.IsDeleted);

                if (section == null)
                {
                    _logger.LogWarning("Section not found for delete: SectionId {SectionId}", sectionId);
                    return false;
                }

                // Soft delete section
                section.IsDeleted = true;

                // Soft delete items using LINQ + ForEach
                section.SectionItems?.Where(i => !i.IsDeleted)
                                     .ToList()
                                     .ForEach(i => i.IsDeleted = true);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Soft deleted section and items: SectionId {SectionId}", sectionId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting section and its items: SectionId {SectionId}", sectionId);
                throw;
            }
        }



    }
}


