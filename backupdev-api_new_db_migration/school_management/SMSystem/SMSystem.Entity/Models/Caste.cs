using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class Caste
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;


        [ForeignKey("Religion")]
        public int ReligionId { get; set; }
        public Religion Religion { get; set; } = null!;
        public virtual ICollection<Student> Student { get; set; }
        public virtual ICollection<Applicants> Applicants { get; set; }

    }
}
