using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{
    public class GetAssignVehicleDTO
    {
        public int AssignVehicleId { get; set; }
        public string VehicleNumber { get; set; }
        public string DriverName { get; set; }
        public string CaretakerName { get; set; }
    }
}
