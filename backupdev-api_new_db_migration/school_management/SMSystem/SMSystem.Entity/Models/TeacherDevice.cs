using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class TeacherDevice
    {
        [Key]
        public int Id { get; set; }

        public string DeviceId { get; set; } = string.Empty;
        [ForeignKey("Teacher")]
        public string TeacherId { get; set; } = string.Empty;

        public Teacher Teacher { get; set; }
    }
}
