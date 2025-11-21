using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
using SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcCognitiveSectionMapper
    {
        public static SpcCognitiveSection ToCreateSpcCognitiveSectionDto(CreateSpcCognitiveSectionDto dto)
        {
            return new SpcCognitiveSection
            {
                SectionName = dto.SectionName,
                TemplateId = dto.TemplateId,
                SectionItems = dto.Items.Select(i => new SpcCognitiveSectionItem
                {
                    ItemName = i.ItemName
                }).ToList()
            };
        }

        public static GetSpcCognitiveSectionDto ToGetSpcCognitiveSectionDto(SpcCognitiveSection entity)
        {
            return new GetSpcCognitiveSectionDto
            {
                SectionId = entity.SectionId,
                SectionName = entity.SectionName,
                TemplateId = entity.TemplateId,
                Items = entity.SectionItems?.Select(item => new GetSpcCognitiveSectionItemsDto
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName
                }).ToList()
            };
        }
        public static GetSpcCognitiveSectionDataDto ToGetSpcCognitiveSectionDataDto(SpcCognitiveSection entity)
        {
            return new GetSpcCognitiveSectionDataDto
            {
                SectionId = entity.SectionId,
                SectionName = entity.SectionName,
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.SpcTemplate.TemplateTitle,
                Items = entity.SectionItems?.Select(item => new GetSpcCognitiveSectionItemsDataDto
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    SectionId = item.SectionId,
                    SectionName = item.SpcCognitiveSection.SectionName
                }).ToList()
            };
        }

        public static void ToUpdateSpcCognitiveSectionDto(SpcCognitiveSection entity, UpdateSpcCognitiveSectionDto dto)
        {
            entity.SectionName = dto.SectionName;
            entity.TemplateId = dto.TemplateId;
        }
    }
}
