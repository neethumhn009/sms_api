using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class CreateattendanceDTO
    {
        public int schoolId { get; set; }
        public int academicyearId { get; set; }
        public DateOnly Attendancedate { get; set; }
        public Boolean AttendanceStatus { get; set; } = true;

        public int studentid { get; set; }
        public int classid { get; set; }
        public int divisionid { get; set; }


    }
    public class WeeklyAttendanceResponseDTO
    {  public int classId { get; set; }
        public string ClassName { get; set; }
        public int divisionId { get; set; }
        public string DivisionName { get; set; }
        public int AcademicYearId { get; set; }
        public List<WeeklyStatDTO> WeeklyAttendance { get; set; }
    }

    public class WeeklyStatDTO
    {
        public string Week { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
    }

}
