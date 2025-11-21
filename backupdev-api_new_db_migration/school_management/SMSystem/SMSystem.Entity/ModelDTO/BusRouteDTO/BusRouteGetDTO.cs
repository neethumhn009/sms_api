using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusRouteDTO
{
    public class BusRouteGetDTO
    {
        public int RouteId { get; set; }

        public string? RouteNo { get; set; }

        public string? RouteName { get; set; }

        public string DriverId { get; set; }
        public string CaretakerId { get; set; }
        public string? CaretakerName { get; set; }
        public int TotalAssignedStudents { get; set; }
        public int RemainingCapacity { get; set; }

        public int VehicleId { get; set; }

        public string? DriverName { get; set; }

        public string? BusNo { get; set; }

        public string? RouteTimings { get; set; }

        public int SchoolId { get; set; }

        public string? SchoolName { get; set; }
    }
}
