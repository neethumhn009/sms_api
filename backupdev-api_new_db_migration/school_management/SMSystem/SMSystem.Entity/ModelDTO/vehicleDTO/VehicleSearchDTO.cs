using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{
    public class VehicleSearchDTO
    {
        public int SchoolId { get; set; } // Now mandatory
        public string? VehicleNumber { get; set; }
        public VehicleType? Type { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? VehicleModel { get; set; }
        public DateOnly? ManufactureDate { get; set; }
        public DateOnly? LastServiceDate { get; set; }
        public DateOnly? NextServiceDueDate { get; set; }
        public string? InsuranceNO { get; set; }
        public DateOnly? InsuranceExpiryDate { get; set; }
        public string? PollutionControlCertificateNO { get; set; }
        public DateOnly? PUCExpiryDate { get; set; }
        public string? FuelType { get; set; }
        public string? Status { get; set; }
        public string? OdometerReading { get; set; }
    }
}
