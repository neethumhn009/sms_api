using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class PreviousstudentattendanceDTO
    {
        public string Id { get; set; } = string.Empty;        // Student ID
        public string RollNo { get; set; } = string.Empty;    // Roll Number
        public string Name { get; set; } = string.Empty;      // Student Name
        public string Gender { get; set; } = string.Empty;    // Gender
        public string Status { get; set; } = string.Empty;    // Attendance Status 
    }
    public class AttendanceDateDTO
    {
        public string Date { get; set; } = string.Empty;        // Attendance Date
        public List<PreviousstudentattendanceDTO> Students { get; set; } = new List<PreviousstudentattendanceDTO>(); // List of students
    }

    public class ClassAttendanceDTO
    {
        public string Class { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string academicyearName { get; set; } = string.Empty;
        public List<AttendanceDateDTO> Attendance { get; set; } = new List<AttendanceDateDTO>(); // Attendance list for each date
    }
}
