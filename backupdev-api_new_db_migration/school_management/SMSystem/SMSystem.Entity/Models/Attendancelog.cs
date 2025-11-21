using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Attendancelog
    {
        [Key] 
        public int AttendanceLogId { get; set; } // Primary Key
        [ForeignKey("Class")]
        public int ClassId { get; set; }
        [ForeignKey("Division")]
        public int DivisionId { get; set; }
        public DateOnly Attendancedate { get; set; }
       public Boolean IsAttendanceMarked { get; set; }=false; 
        [ForeignKey("AcademicYear")]
        public int academicyearId { get; set; }
        [ForeignKey("School")]
        public int schoolId { get; set; }

        // Navigation property
        public virtual AcademicYear? AcademicYear { get; set; }
        public virtual Class Class { get; set; } = null!;
        public virtual Division Division { get; set; } = null!;
        public virtual School? School { get; set; } = null;
        public virtual ICollection<Attendance>? Attendances { get; set; }

    }
}
