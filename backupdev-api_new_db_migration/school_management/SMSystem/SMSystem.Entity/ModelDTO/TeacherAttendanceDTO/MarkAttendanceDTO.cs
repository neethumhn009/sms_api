using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.TeacherAttendanceDTO
{
    public class MarkAttendanceDTO
    {
        public string TeacherId { get; set; }  // Ensure it's a string as per your model
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public AttendanceStatus Status { get; set; } // Using Enum for Present/Absent
    }
}
