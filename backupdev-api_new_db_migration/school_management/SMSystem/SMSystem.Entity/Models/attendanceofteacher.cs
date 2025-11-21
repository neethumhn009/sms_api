using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
   public class attendanceofteacher
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("logattendanceteacher")]
        public int? teacherlogId { get; set; }
        public logattendanceteacher logattendanceteacher { get; set; } = null!;

        public Boolean AttendanceStatus { get; set; } = true;
        [ForeignKey("Teacher")]
        public string? teacherid { get; set; }
        public virtual Teacher teacher { get; set; }
    }
}
