using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class DeviceRFID
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DeviceId { get; set; }

        public int VehicleId { get; set; }

        public string? FileUpload {  get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }


        [ForeignKey("DeviceId")]
        public virtual DeviceManagement DeviceManagement { get; set; }

        [ForeignKey("VehicleId")]
        public virtual VehicleManagement VehicleManagement { get; set; }

        public virtual ICollection<DeviceAssignedRFID> DeviceAssignedRFIDs { get; set; } = new List<DeviceAssignedRFID>();

    }
}
