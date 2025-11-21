using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{
    public class VehicleDetailsDTO
    {
        public int VehicleId { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleModel { get; set; }
        public VehicleType Type { get; set; }
        public string RegistrationNumber { get; set; }
        public int SeatCapacity { get; set; }
        public string Status { get; set; }
        public string BusImageName { get; set; }
        public string VehicleMake { get; set; }
        public DateOnly? LastServiceDate { get; set; }
        public DateOnly? NextServiceDueDate { get; set; }
        public string InsuranceNo { get; set; }
        public DateOnly? InsuranceExpiryDate { get; set; }
        public string PollutionControlCertificateNo { get; set; }
        public DateOnly? PUCExpiryDate { get; set; }
        public fueltype? FuelType { get; set; }
        public string OdometerReading { get; set; }
    }
}
