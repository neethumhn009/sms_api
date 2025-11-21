using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentTransportationDTO
{
    public class StudentTransportDetailsDTO
    {
        public string AllocationId { get; set; } = "Not yet assigned";
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? StudentImageName { get; set; }
        public string? StudentClass { get; set; } = "N/A";
        public string? StudentDivision { get; set; } = "N/A";
        public string? StudentAdmission { get; set; }
        public string? Gender { get; set; }
        public string? ParentName { get; set; }
        public string? ParentMobile { get; set; }
        public string? StudentRFIDNumber { get; set; }
        public DeviceRFIDStatus? RFIDStatus { get; set; }
        public TransportInfoDTO TransportDetails { get; set; } = new();
    }

    public class TransportInfoDTO
    {
        public string? RequestedPickupPoint { get; set; }
        public int? PickupPointId { get; set; }
        public int? RouteId { get; set; }
        public int? VehicleId { get; set; }
        public string? VehicleNumber { get; set; }
        public string? PickupPointName { get; set; }
        public string? RouteName { get; set; }
        public string? Status { get; set; }
        public decimal? SchoolLatitude { get; set; }
        public decimal? SchoolLongitude { get; set; }
    }

}
