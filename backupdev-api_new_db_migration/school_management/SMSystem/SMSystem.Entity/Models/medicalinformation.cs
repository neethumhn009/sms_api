using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class medicalinformation
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("student")]
        public int studentid { get; set; }
        public virtual Student student { get; set; }
        public string? longtermmedicalcondition { get; set; }
        public string? Allergies { get; set; }

        public string? specialneeds { get; set; }
        public string? medicaldocuments { get; set; }

    }
}
