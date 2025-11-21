using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
   public class logattendanceteacher
    {
        [Key]
        public int Id { get; set; }
        
        [ForeignKey("AcademicYear")]
        public int academicyearId { get; set; }
        [ForeignKey("School")]
        public int schoolId { get; set; }
       public DateOnly Attendancedate { get; set; }

        // Navigation property
        public virtual AcademicYear? AcademicYear { get; set; }
        public virtual School school { get; set; } = null!;
        public virtual ICollection<attendanceofteacher> Attendanceofteachers { get; set; }
    }
}
