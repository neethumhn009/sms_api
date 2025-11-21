using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{
    public class GetvehiclesDTO
    {
        public int Id { get; set; }
        public int schoolId { get; set; }
        public string vehicleCode { get; set; }
        public string vehicleRegistrationNumber { get; set; }
        public VehicleType type { get; set; }
        public string? VehicleModel { get; set; }

        public string VehicleMake { get; set; }
        public int seatcapacity { get; set; }

        public string? vehicleRegistrationDoc { get; set; } = string.Empty;
        public string? insuranceDocument { get; set; } = string.Empty;
        public string? PUCcertificates { get; set; } = string.Empty;
        public string? fitnesscertificate { get; set; } = string.Empty;
        public string? busimage { get; set; } = string.Empty;
        //public string? driversLicense { get; set; } = string.Empty;
        public string? Status { get; set; } = string.Empty;


        public string? DriverId { get; set; }
        public string DriverName { get; set; }

        public string? CaretakerId { get; set; }
        public string CaretakerName { get; set; }

    }
    public class GetvehiclesstatusDTO
    {
        public int Id { get; set; }
        public int schoolId { get; set; }
        public string vehicleNumber { get; set; }
        public VehicleType type { get; set; }
        public string? VehicleModel { get; set; }

        public string VehicleMake { get; set; }
        public int seatcapacity { get; set; }

        public string? vehicleRegistrationDoc { get; set; } = string.Empty;
        public string? insuranceDocument { get; set; } = string.Empty;
        public string? PUCcertificates { get; set; } = string.Empty;
        public string? fitnesscertificate { get; set; } = string.Empty;
        //public string? driversLicense { get; set; } = string.Empty;
        public string? Status { get; set; } = string.Empty;


    }
}
