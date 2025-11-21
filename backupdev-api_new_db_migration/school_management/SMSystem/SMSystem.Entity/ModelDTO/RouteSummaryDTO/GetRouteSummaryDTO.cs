using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.RouteSummaryDTO
{
    public class GetRouteSummaryDTO
    {
        public int RouteId { get; set; }
        public string RouteCode { get; set; }
        public int BusId { get; set; }
        public string StartPoint { get; set; }
        public int TotalAssignedStudents { get; set; }
        public string DriverName { get; set; }
        public string DriverPhone { get; set; }
        public string CaretakerName { get; set; }
        public string CaretakerPhone { get; set; }
        public int BoardingPointCount { get; set; }
        public string StartCoordinatePoints { get; set; }
        public string EndCoordinatePoints { get; set; }
        public string DriverProfileImage { get; set; }
        public string CaretakerProfileImage { get; set; }
    }
}
