using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.EventDto
{
    public class GetEventDTO
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public TimeOnly? EndTime { get; set; } // ⏰ Optional End Time
        public string Description { get; set; }
    }
    public class EventCountDTO
    {
        public int ActiveEventCount { get; set; }
    }
    public class EventResponse
    {
        public string Type { get; set; } = string.Empty; // "Birthday" or "Anniversary"
        public string Name { get; set; } = string.Empty;
        public DateTime? OriginalDate { get; set; }
        public string? ProfileImage { get; set; }
    }

    public class EventListResponse
    {
        public List<EventResponse> Events { get; set; } = new();
    }


}
