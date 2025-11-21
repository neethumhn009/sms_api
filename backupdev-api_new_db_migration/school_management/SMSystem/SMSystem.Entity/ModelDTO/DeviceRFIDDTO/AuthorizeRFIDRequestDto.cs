using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Entity.ModelDTO.DeviceRFIDDTO
{
    public class AuthorizeRFIDRequestDto
    {
        [Required]
        public int DeviceId { get; set; }

        [Required]
        public int VehicleId { get; set; }

        public IFormFile? FileUpload { get; set; }


        public string? CommaSeparatedRFIDs { get; set; } // Example: "123456,987654,112233"
    }
   
}
