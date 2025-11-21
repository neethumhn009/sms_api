using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class RouteSummary
    {
        [Key]
        public int Id { get; set; }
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
        public string CoordinatePoints { get; set; }
    }
}
