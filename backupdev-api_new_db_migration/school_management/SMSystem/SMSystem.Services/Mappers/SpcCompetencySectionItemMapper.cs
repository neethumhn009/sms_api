using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionItemDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcCompetencySectionItemMapper
    {
        public static SpcCompetencySectionItem ToCreateSpcCompetencySectionItemDto(CreateSpcCompetencySectionItemDto dto)
        {
            return new SpcCompetencySectionItem
            {
                ItemName = dto.ItemName,
                SubSectionId = dto.SubSectionId
            };
        }

        public static GetSpcCompetencySectionItemDto ToGetSpcCompetencySectionItemDto(SpcCompetencySectionItem entity)
        {
            return new GetSpcCompetencySectionItemDto
            {
                ItemId = entity.ItemId,
                ItemName = entity.ItemName,
                SubSectionId = entity.SubSectionId,
            };
        }

        public static void ToUpdateSpcCompetencySectionItemDto(this UpdateSpcCompetencySectionItemDto dto, SpcCompetencySectionItem entity)
        {
            entity.ItemName = dto.ItemName;
        }

    }
}
