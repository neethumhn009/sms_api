using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.VehicleEmergencyContactDTO
{
    public class GetVehicleEmergencyContactDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Number { get; set; } = null!;
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public bool IsSOS { get; set; }
    }
}
