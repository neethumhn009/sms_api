using SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcCognitiveSectionItemMapper
    {
        public static SpcCognitiveSectionItem ToCreateSpcCognitiveSectionItemDto(CreateSpcCognitiveSectionItemDto dto)
        {
            return new SpcCognitiveSectionItem
            {
                ItemName = dto.ItemName,
                SectionId = dto.SectionId
            };
        }

        public static GetSpcCognitiveSectionItemDto ToGetSpcCognitiveSectionItemDto(SpcCognitiveSectionItem entity)
        {
            return new GetSpcCognitiveSectionItemDto
            {
                ItemId = entity.ItemId,
                ItemName = entity.ItemName,
                SectionId = entity.SectionId
            };
        }

        public static void ToUpdateSpcCognitiveSectionItemDto(this UpdateSpcCognitiveSectionItemDto dto, SpcCognitiveSectionItem entity)
        {
            entity.ItemName = dto.ItemName;
            entity.SectionId = dto.SectionId;
        }

    }
}
