using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusJourneyConfigDto
{
    public class AttendanceStatusResponseDto
    {
        public string RFIDNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;

        // Optional Morning Swipe Data
        public string? MorningTimestamp { get; set; }
        public decimal? MorningLatitude { get; set; }
        public decimal? MorningLongitude { get; set; }
        public string? MorningLocalTime { get; set; }

        public string? MorningDeviceIMEI { get; set; }

        // Optional Evening Swipe Data
        public string? EveningTimestamp { get; set; }
        public decimal? EveningLatitude { get; set; }
        public string? EveningLocalTime { get; set; }
        public string? EveningDeviceIMEI { get; set; }

        public decimal? EveningLongitude { get; set; }
    }


}
