using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class ResidentStatuses
    {
        [Key]
        public int ResidentStatusId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public virtual ICollection<Student> Student { get; set; }
    }
}
