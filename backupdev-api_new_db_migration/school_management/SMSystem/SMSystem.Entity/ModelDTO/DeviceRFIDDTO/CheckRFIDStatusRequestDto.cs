using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DeviceRFIDDTO
{
    public class CheckRFIDStatusRequestDto
    {
        public int DeviceId { get; set; }
        public int VehicleId { get; set; }
        public IFormFile? FileUpload { get; set; }
        public string? CommaSeparatedRFIDs { get; set; } // e.g., "123456,987654"
    }
}
