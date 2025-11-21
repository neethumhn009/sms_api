using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class classdivisionDTO
    {

        public string SubjectName { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
    }
    public class ClassDivisionTimetableDTO
    {
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public List<classdivisionDTO> Timetables { get; set; }
    }

    public class DayClassDivisionTimetableDTO
    {
        public string Day { get; set; }
        public List<ClassDivisionTimetableDTO> ClassDivisionTimetables { get; set; }
    }
}
