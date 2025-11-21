using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{
    public class viewvehiclesDTO
    {
        public int Id { get; set; }
        public int schoolId { get; set; }
        public string vehicleCode { get; set; }
        public string? VehicleImage { get; set; }
        public VehicleType type { get; set; }
        public string VehicleregistrationNumber { get; set; }
        public string VehicleModel  { get; set; }
        public string VehicleMake { get; set; }
        public int seatcapacity { get; set; }
        public string Status { get; set; }
        public string? DriverId { get; set; }
        public string DriverName { get; set; }

        public string? CaretakerId { get; set; }
        public string CaretakerName { get; set; }


    }
}
