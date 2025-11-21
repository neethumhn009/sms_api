using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class DeviceAssignedRFID
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DeviceRFIDId { get; set; }
        [Required]
        public int StudentRFIDId { get; set; }

        public DeviceRFIDStatus DeviceRFIDStatus { get; set; }


        [ForeignKey("StudentRFIDId")]
        public virtual StudentRFID StudentRFID { get; set; }

        [ForeignKey("DeviceRFIDId")]
        public virtual DeviceRFID DeviceRFID { get; set; }
    }
}
