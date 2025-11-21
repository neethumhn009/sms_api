using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.VehicleEmergencyContactDTO
{
    public class UpdateVehicleEmergencyContactDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [MaxLength(20, ErrorMessage = "Number cannot exceed 20 characters.")]
        public string Number { get; set; } = null!;
        public required int SchoolId { get; set; }

        public bool IsSOS { get; set; }
    }
}
