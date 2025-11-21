using SMSystem.Entity.ModelDTO.BusJourneyConfigDto;
using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class BusJourneyConfigMapper
    {
        public static BusJourneyConfig ToModel(this BusJourneyConfigCreateDto dto)
        {
            return new BusJourneyConfig
            {
                MorningFromTime = dto.MorningFromTime,
                MorningToTime = dto.MorningToTime,
                EveningFromTime = dto.EveningFromTime,
                EveningToTime = dto.EveningToTime,
                SchoolId = dto.SchoolId,
                Days = dto.Days
            };
        }

        public static BusJourneyConfigResponseDto ToDto(this BusJourneyConfig model)
        {
            return new BusJourneyConfigResponseDto
            {
                Id = model.Id,
                MorningFromTime = model.MorningFromTime,
                MorningToTime = model.MorningToTime,
                EveningFromTime = model.EveningFromTime,
                EveningToTime = model.EveningToTime,
                SchoolId = model.SchoolId,
                Days = model.Days
            };
        }
    }

}
