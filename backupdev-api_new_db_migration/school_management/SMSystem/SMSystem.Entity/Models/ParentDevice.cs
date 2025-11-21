using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class ParentDevice
    {
        [Key]
        public int Id { get; set; }

        public string DeviceId { get; set; } = string.Empty;
        [ForeignKey("Parent")]
        public string ParentId { get; set; } = string.Empty;
       
        public Parent Parent { get; set; }
    }
}
