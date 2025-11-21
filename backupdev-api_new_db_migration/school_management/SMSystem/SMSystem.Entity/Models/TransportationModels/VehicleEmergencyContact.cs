using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.TransportationModels
{
    public class VehicleEmergencyContact
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; } 

        [MaxLength(20)]
        public required string Number { get; set; } 

        public bool IsSOS { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        public bool IsDeleted { get; set; }

        public virtual School School { get; set; }
    }
}
