using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Promotion
    {
        [Key]
        public int? Id { get; set; }
        public int? studentId { get; set; } 
        public int? fromAcademicyear { get; set; }
        public int? fromClassId { get; set; }
        public int? fromDivisionId { get; set; }
        public int? ToAcademicyear { get; set; }
        public int? ToClassId { get; set; }
        public int? ToDivisionId { get; set; }
        public Student student { get; set; }
        //public AcademicYear academicyear { get; set; }
    }
   
}
