using SMSystem.Entity.ModelDTO.EventDto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class EventMapper
    {
        public static GetEventDTO ToGetEventDTO(this Event EventDTO)
        {

            return new GetEventDTO
            {
                EventId = EventDTO.EventId,
                Title = EventDTO.Title,
                Date = EventDTO.Date,
                Time = EventDTO.Time,
                EndTime = EventDTO.EndTime,
                Description = EventDTO.Description,
            };
        }
        public static Event ToCreateEventDTO(this CreateEventDTO EventDTO)
        {

            return new Event
            {
                Title = EventDTO.Title,
                Date = EventDTO.Date,
                Time = EventDTO.Time,
                EndTime = EventDTO.EndTime, // ⏰ Optional mapping
                Description = EventDTO.Description,
                SchoolId= EventDTO.SchoolId,

            };
        }
    }
}
