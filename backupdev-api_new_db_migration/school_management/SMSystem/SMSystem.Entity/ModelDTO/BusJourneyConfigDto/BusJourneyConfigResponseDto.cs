using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusJourneyConfigDto
{
    public class BusJourneyConfigResponseDto
    {
        public int Id { get; set; }
        public TimeSpan MorningFromTime { get; set; }
        public TimeSpan MorningToTime { get; set; }
        public TimeSpan EveningFromTime { get; set; }
        public TimeSpan EveningToTime { get; set; }
        public string? Days { get; set; } // e.g. "Monday,Tuesday"
        public int SchoolId { get; set; }
    }

}
