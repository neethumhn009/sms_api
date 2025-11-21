using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusJourneyConfigDto
{
    public class BulkAttendanceStatusDto
    {
        public string RFIDNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string? Class { get; set; }
        public string? Division { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;

        // Morning swipe data
        public string? MorningTimestamp { get; set; }
        public decimal? MorningLatitude { get; set; }
        public decimal? MorningLongitude { get; set; }
        public string? MorningDeviceIMEI { get; set; }

        // Evening swipe data
        public string? EveningTimestamp { get; set; }
        public decimal? EveningLatitude { get; set; }
        public decimal? EveningLongitude { get; set; }
        public string? EveningDeviceIMEI { get; set; }
    }

}
