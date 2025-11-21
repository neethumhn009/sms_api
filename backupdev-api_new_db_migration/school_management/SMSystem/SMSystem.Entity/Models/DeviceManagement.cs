using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class DeviceManagement
    {
        [Key]
        public int Id { get; set; }

        public string DeviceId { get; set; }

        [ForeignKey("vehicles")]
        public int VehicleId { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public int? SlNo { get; set; }
        public string? Model { get; set; }
        public string? IMEI { get; set; }
        public string? SimNumber { get; set; }

        public virtual School? School { get; set; }
        public virtual VehicleManagement? vehicles { get; set; }
        public virtual ICollection<DeviceRFID>? DeviceRFID { get; set; }

    }
}
