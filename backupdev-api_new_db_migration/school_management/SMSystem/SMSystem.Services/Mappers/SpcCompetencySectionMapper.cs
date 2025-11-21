using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcCompetencySectionMapper
    {
        public static SpcCompetencySection ToCreateCompetencySectionDto(CreateSpcCompetencySectionDto dto)
        {
            return new SpcCompetencySection
            {
                SectionName = dto.SectionName,
                TemplateId = dto.TemplateId,
                SubSections = dto.SubSections.Select(sub => new SpcCompetencySubSection
                {
                    SubSectionName = sub.SubSectionName,
                    SubSectionItems = sub.Items.Select(item => new SpcCompetencySectionItem
                    {
                        ItemName = item.ItemName
                    }).ToList()
                }).ToList()
            };
        }

        public static GetSpcCompetencySectionDto ToGetCompetencySectionDto(SpcCompetencySection entity)
        {
            return new GetSpcCompetencySectionDto
            {
                SectionId = entity.SectionId,
                SectionName = entity.SectionName,
                TemplateId = entity.TemplateId,
                SubSections = entity.SubSections?
                .Where(ss => !ss.IsDeleted)
                .Select(sub => new GetSpcCompetencySubSectionDto
                {
                    Id = sub.SubSectionId,
                    SubSectionName = sub.SubSectionName,
                    SectionId = sub.SectionId,
                    Items = sub.SubSectionItems?
                    .Where(ss => !ss.IsDeleted)
                    .Select(item => new GetSpcCompetencySectionItemsDto
                    {
                        ItemId = item.ItemId,
                        ItemName = item.ItemName
                    }).ToList()
                }).ToList()
            };
        }

        public static GetSpcCompetencySectionDataDto ToGetSpcCompetencySectionDataDto(SpcCompetencySection entity)
        {
            return new GetSpcCompetencySectionDataDto
            {
                SectionId = entity.SectionId,
                SectionName = entity.SectionName,
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.Template?.TemplateTitle,
                SubSections = entity.SubSections?.Select(sub => new GetSpcCompetencySubSectionDataDto
                {
                    Id = sub.SubSectionId,
                    SubSectionName = sub.SubSectionName,
                    SectionId = sub.SectionId,
                    SectionName = sub.Section.SectionName,
                    Items = sub.SubSectionItems?.Select(item => new GetSpcCompetencySectionItemsDataDto
                    {
                        ItemId = item.ItemId,
                        ItemName = item.ItemName,
                        SubSectionId = item.SubSectionId,
                        SubSectionName = sub.Section.SectionName,
                    }).ToList()
                }).ToList()
            };
        }

        public static void ToUpdateSpcCompetencySectionDto(SpcCompetencySection entity, UpdateSpcCompetencySectionDto dto)
        {
            entity.SectionName = dto.SectionName;
            entity.TemplateId = dto.TemplateId;
        }
    }
}
