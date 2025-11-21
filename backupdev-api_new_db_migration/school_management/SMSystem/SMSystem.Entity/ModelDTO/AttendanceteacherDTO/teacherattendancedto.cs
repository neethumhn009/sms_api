using SMSystem.Entity.CustomValidations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceteacherDTO
{
   public class teacherattendancedto
    {

        public int schoolId { get; set; }
        public int academicyearId { get; set; }

        [TodayOnly]
        public DateOnly Attendancedate { get; set; }

        public List<teachersAttendanceDTO> teacherData { get; set; } = new List<teachersAttendanceDTO>();

    }
    public class teachersAttendanceDTO
    {
        public bool AttendanceStatus { get; set; }
        public string teacherid { get; set; }



    }
    public class dateteacherAttendanceDTO
    {
        public string Id { get; set; }
        
        public string? Name { get; set; } = null!;

        public string Status { get; set; } = null!;
    }

    public class teacherAttendanceByDateDTO
    {
        public DateOnly Date { get; set; }
        public List<dateteacherAttendanceDTO> teachers { get; set; } = new();
    }
    public class teacherdetailAttendanceResponseDTO
    {

        public string AcademicyearName { get; set; } = null!;
        public List<teacherAttendanceByDateDTO> Attendance { get; set; } = new();
    }
}
