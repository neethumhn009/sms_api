using SMSystem.Entity.ModelDTO.EventDto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface EventInterface
    {
        Task<List<Event>> GetAllAsync(int schoolId, DateOnly? startDate = null, DateOnly? endDate = null);
        Task<Event?> GetEventByIdAsync(int id);
        Task<Event> CreateEventAsync(Event _Event);

        Task<Event?> UpdateEventAsync(int id, Event _Event);
        Task<Event?> DeleteEventAsync(int id);
        Task<IEnumerable<Event>> GetUpcomingEventsAsync(int schoolId, DateOnly currentDate, int limit);
        Task<EventCountDTO> GetActiveEventCountAsync(int schoolId);
        Task<List<EventDTO>> GetEventsBySchoolIdAsync(int schoolId);

    }
}
