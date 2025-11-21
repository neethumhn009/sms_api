using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.EmergencyContactDTO
{
    public class GetEmergencyContactDTO
    {
        public int EmergId { get; set; }
        public string Name { get; set; } = null!;
        public string Relationship { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public int StudentId { get; set; }
    }
}
