using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
   public class Studentsibiling
    {
        [Key]
        public int Id { get; set; }
        
        public string sibilingname { get; set; }
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        [ForeignKey("Class")]
        public int? ClassId { get; set; }
        public Class Class { get; set; }
        [ForeignKey("Division")]
        public int? divisionId { get; set; }
        public Division Division { get; set; }

    }
}
