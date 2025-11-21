using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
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
    public class SpcCompetencySectionRepository : ISpcCompetencySectionInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcCompetencySectionRepository> _logger;
        private readonly ISpcTemplateInterface _spcTemplateInterface;

        public SpcCompetencySectionRepository(ApplicationDbContext context, 
            ILogger<SpcCompetencySectionRepository> logger, 
            ISpcTemplateInterface spcTemplateInterface)
        {
            _context = context;
            _logger = logger;
            _spcTemplateInterface = spcTemplateInterface;
        }

        public async Task<SpcCompetencySection> CreateSectionAsync(SpcCompetencySection entity)
        {
            var template = await _spcTemplateInterface.GetSpcTemplateByIdAsync(entity.TemplateId);
            if (template == null || template.Remarks != true)
            {
                throw new InvalidOperationException("Competency section is not enabled in this template.");
            }
            await _context.SpcCompetencySections.AddAsync(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Competency section created: {Name}", entity.SectionName);
            return entity;
        }
        public async Task<SpcCompetencySection> UpdateSectionAsync(UpdateSpcCompetencySectionDto dto)
        {
            var section = await _context.SpcCompetencySections
             .Include(s => s.SubSections.Where(ss => !ss.IsDeleted))
                 .ThenInclude(ss => ss.SubSectionItems.Where(i => !i.IsDeleted))
             .FirstOrDefaultAsync(s => s.SectionId == dto.SectionId && !s.IsDeleted);


            if (section == null)
                throw new KeyNotFoundException("Section not found");

            SpcCompetencySectionMapper.ToUpdateSpcCompetencySectionDto(section, dto);

            // Keep track of updated sub-section IDs
            var updatedSubSectionIds = dto.SubSections
                .Where(s => s.Id.HasValue)
                .Select(s => s.Id.Value)
                .ToList();

            // Delete removed subsections
            var toDeleteSubSections = section.SubSections
                .Where(ss => !updatedSubSectionIds.Contains(ss.SubSectionId))
                .ToList();

            foreach (var sub in toDeleteSubSections)
            {
                sub.IsDeleted = true;

                if (sub.SubSectionItems != null)
                {
                    foreach (var item in sub.SubSectionItems)
                    {
                        item.IsDeleted = true;
                    }
                }
            }


            // Update or Add SubSections
            foreach (var dtoSub in dto.SubSections)
            {
                if (dtoSub.Id.HasValue)
                {
                    // Update existing
                    var existingSub = section.SubSections.FirstOrDefault(s => s.SubSectionId == dtoSub.Id);
                    if (existingSub != null)
                    {
                        existingSub.SubSectionName = dtoSub.SubSectionName;

                        // Handle SubSectionItems
                        var updatedItemIds = dtoSub.Items
                            .Where(i => i.ItemId.HasValue)
                            .Select(i => i.ItemId.Value)
                            .ToList();

                        var toDeleteItems = existingSub.SubSectionItems
                            .Where(x => !updatedItemIds.Contains(x.ItemId))
                            .ToList();

                        foreach (var item in toDeleteItems)
                            item.IsDeleted = true;

                        foreach (var itemDto in dtoSub.Items.Where(i => i.ItemId.HasValue))
                        {
                            var item = existingSub.SubSectionItems.FirstOrDefault(i => i.ItemId == itemDto.ItemId);
                            if (item != null)
                                item.ItemName = itemDto.ItemName;
                        }

                        foreach (var newItemDto in dtoSub.Items.Where(i => !i.ItemId.HasValue))
                        {
                            existingSub.SubSectionItems.Add(new SpcCompetencySectionItem
                            {
                                ItemName = newItemDto.ItemName,
                                IsDeleted = false
                            });
                        }
                    }
                }
                else
                {
                    // Add new SubSection
                    var newSub = new SpcCompetencySubSection
                    {
                        SubSectionName = dtoSub.SubSectionName,
                        IsDeleted = false,
                        SubSectionItems = dtoSub.Items.Select(i => new SpcCompetencySectionItem
                        {
                            ItemName = i.ItemName,
                            IsDeleted = false
                        }).ToList()
                    };

                    section.SubSections.Add(newSub);
                }
            }

            await _context.SaveChangesAsync();
            return section;
        }


        public async Task<List<SpcCompetencySection>> GetSectionsByTemplateIdAsync(int templateId)
        {
            return await _context.SpcCompetencySections
                .Include(s => s.Template)
                .Include(s => s.SubSections.Where(i => !i.IsDeleted))
                .ThenInclude(s => s.SubSectionItems.Where(i => !i.IsDeleted))
                .Where(s => s.TemplateId == templateId && !s.IsDeleted)
                .ToListAsync();
        }

        public async Task<bool> DeleteSectionAsync(int sectionId)
        {
            var section = await _context.SpcCompetencySections
                .Include(s => s.SubSections)
                .ThenInclude(s => s.SubSectionItems)
                .FirstOrDefaultAsync(s => s.SectionId == sectionId && !s.IsDeleted);

            if (section == null) return false;

            section.IsDeleted = true;
            section.SubSections?
       .Where(sub => !sub.IsDeleted)
       .ToList()
       .ForEach(sub =>
       {
           sub.IsDeleted = true;
           sub.SubSectionItems?
               .Where(item => !item.IsDeleted)
               .ToList()
               .ForEach(item => item.IsDeleted = true);
       });
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
