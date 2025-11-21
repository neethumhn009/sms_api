using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusJourneyConfigDto
{
    public class AttendanceResponseDto
    {
        public string RFIDNumber { get; set; }
        public string StudentName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }

        public string MorningTimestamp { get; set; }
        public decimal? MorningLatitude { get; set; }
        public decimal? MorningLongitude { get; set; }
        public string MorningDeviceIMEI { get; set; }

        public string EveningTimestamp { get; set; }
        public decimal? EveningLatitude { get; set; }
        public decimal? EveningLongitude { get; set; }
        public string EveningDeviceIMEI { get; set; }

        // 🔽 Newly added fields
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public string StudentPic { get; set; }
        public string RouteName { get; set; }
        public string ParentPhone { get; set; }
    }

}
