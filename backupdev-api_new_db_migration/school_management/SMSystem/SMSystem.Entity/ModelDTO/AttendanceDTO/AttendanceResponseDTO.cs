using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    public class AttendanceResponseDTO

    {
        public string Class { get; set; } = null!;
        public string Division { get; set; } = null!;
        public string AcademicYearName { get; set; } = null!;
        public List<AttendanceDayDTO> Attendance { get; set; } 
    }

    public class AttendanceDayDTO
    {
        public string Date { get; set; }
        public List<StudentsAttendanceDTO> Students { get; set; } 
    }

    public class StudentsAttendanceDTO
    {
        public int Id { get; set; }
        public int? RollNo { get; set; }
        public string Name { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Status { get; set; } = null!;
    }

}
