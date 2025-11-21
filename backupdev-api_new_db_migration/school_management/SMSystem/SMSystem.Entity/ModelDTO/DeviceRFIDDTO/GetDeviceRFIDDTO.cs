using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DeviceRFIDDTO
{
    public class GetDeviceRFIDDTO
    {
        public int Id { get; set; }

        public int DeviceId { get; set; }
        public string? DeviceName { get; set; }

        public int VehicleId { get; set; }
        public string? VehicleName { get; set; }

        public int DeviceRFIDStatus { get; set; }        
        public string? DeviceRFIDStatusName { get; set; } 

        public string? FileUpload { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<GetDeviceAssighedRFIDDto> AssignedRFIDs { get; set; } = new ();

    }

    public class GetDeviceAssighedRFIDDto
    {
        public string RFID { get; set; } 

    }
}
