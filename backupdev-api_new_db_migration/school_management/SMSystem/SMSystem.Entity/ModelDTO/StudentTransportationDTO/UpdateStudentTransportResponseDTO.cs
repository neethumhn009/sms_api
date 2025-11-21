using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentTransportationDTO
{
    public class UpdateStudentTransportResponseDTO
    {
        public int StudentTransportAllocationId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentRFID { get; set; } = string.Empty; // Added Student RFID
        public string RouteName { get; set; } = string.Empty; // Added Route Name
        public string UpdatedPickupPoint { get; set; } = string.Empty;
    }
}
