using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DeviceRFIDDTO
{
    public class StudentRFIDStatusDto
    {
        public string? VehicleCode { get; set; }
        public int DeviceId { get; set; }
        public string? IMEI { get; set; }
        public string CardId { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
