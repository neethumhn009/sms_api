using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class Dailytimedto
    {
        public string Day { get; set; }
        public List<SubjectsTimeDTO> Timetables { get; set; }
    }
    public class SubjectsTimeDTO
    {
        public int classtimetableId { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public int subId { get; set; }
        public string SubjectName { get; set; }
        public string teacherId { get; set; }
        public string TeacherName { get; set; }
    }

    public class TimetableResponseDTO
    {
        public int classId { get; set; }
        public string ClassName { get; set; }
        public int divisionId { get; set; }
        public string DivisionName { get; set; }
        public string AcademicYear { get; set; } // Include Academic Year
        public string SchoolName { get; set; }
        public int schoolId { get; set; }
        public List<Dailytimedto> DayTimetables { get; set; }
    }
}
