using Mono.TextTemplating;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class District
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("nameofstates")]
        public int StateId { get; set; }
        public nameofstates nameofstates { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}
