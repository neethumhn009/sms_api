using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffattendanceDTO
{
    public class staffmonthattendanceDto
    {
        public int academicyearId { get; set; }
        public int schoolId { get; set; }
        //public int StaffId { get; set; }
        public int Month { get; set; } // Month as an integer (1 for January, 2 for February, etc.)
        public int Year { get; set; }  // Year as an integer
    }
    public class staffattendancesummarydto
    {
       
        public int StaffId { get; set; }      // Student ID
            // Roll Number
        public string Name { get; set; } = string.Empty;           // Student Name
                                                                   // Gender
        public List<staffAttendanceDetailsDTO> staffAttendanceDetails { get; set; } = new List<staffAttendanceDetailsDTO>(); // Attendance list with date and status
    }
    public class staffAttendanceDetailsDTO
    {
        public DateOnly Date { get; set; }            // Attendance Date
        public string Status { get; set; } = string.Empty;         // Attendance Status (Present/Absent)
    }
    public class dateStaffAttendanceDTO
    {
        public int Id { get; set; }
        
        public string? Name { get; set; } = null!;

        public string Status { get; set; } = null!;
    }

    public class staffAttendanceByDateDTO
    {
        public DateOnly Date { get; set; }
        public List<dateStaffAttendanceDTO> Staffs { get; set; } = new();
    }
    public class staffdetailAttendanceResponseDTO
    {
        
        public string AcademicyearName { get; set; } = null!;
        public List<staffAttendanceByDateDTO> Attendance { get; set; } = new();
    }

}
