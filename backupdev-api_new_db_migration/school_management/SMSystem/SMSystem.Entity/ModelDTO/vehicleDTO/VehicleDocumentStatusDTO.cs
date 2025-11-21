using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{
    public class VehicleDocumentStatusDTO
    {
        public string VehicleCode { get; set; }
        public int DrivingLicense { get; set; }
        public int VehicleInsurance { get; set; }
        public int VehicleImage { get; set; }
       public int VehicleRegistrationdocuments { get; set; }
      public int  VehiclePollutioncontroldocuments { get; set; }
       public int Vehiclefitnesscertificates { get; set; }
    }
}
