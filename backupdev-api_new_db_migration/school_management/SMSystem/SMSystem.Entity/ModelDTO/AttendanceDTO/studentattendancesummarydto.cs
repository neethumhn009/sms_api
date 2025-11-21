using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class studentattendancesummarydto
    {
        public string academicyearname { get; set; }
        public int StudentId { get; set; }      // Student ID
        public int? RollNo { get; set; }     // Roll Number
        public string Name { get; set; } = string.Empty;           // Student Name
                                                                   // Gender
        public List<AttendanceDetailsDTO> AttendanceDetails { get; set; } = new List<AttendanceDetailsDTO>(); // Attendance list with date and status
    }
    public class AttendanceDetailsDTO
    {
        public DateOnly Date { get; set; }            // Attendance Date
        public string Status { get; set; } = string.Empty;         // Attendance Status (Present/Absent)
    }
    public class StudentAttendanceMonthlyDTO
    {
        public int StudentId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
    }

}


