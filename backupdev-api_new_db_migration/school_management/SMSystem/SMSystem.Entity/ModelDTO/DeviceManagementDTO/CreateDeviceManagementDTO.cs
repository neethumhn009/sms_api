

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.DeviceManagementDTO
{
    public class CreateDeviceManagementDTO
    {
        [Required]
        public string DeviceId { get; set; }
        [Required]
        public int VehicleId { get; set; }
        [Required]
        public int SchoolId { get; set; }
        
        public int? SlNo { get; set; }
        
        public string? Model { get; set; }

       
        [RegularExpression(@"^\d{15}$", ErrorMessage = "IMEI should be a 15-digit number.")]
        public string? IMEI { get; set; }

        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
      ErrorMessage = "Sim number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? SimNumber { get; set; }
    }
}
