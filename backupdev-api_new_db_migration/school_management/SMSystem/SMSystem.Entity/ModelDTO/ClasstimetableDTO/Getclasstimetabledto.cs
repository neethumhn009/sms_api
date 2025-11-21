using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class Getclasstimetabledto
    {
        public int classtimetableId { get; set; }


        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }

        public int classId { get; set; }
        public string ClassName { get; set; }

        public int divisionId { get; set; }
        public string DivisionName { get; set; }

        public int subId { get; set; }
        public string SubjectName { get; set; }

        public string teacherId { get; set; }
        public string TeacherName { get; set; }

    }
    public class GroupedTimetableDTO
    {
        public string Day { get; set; }
        public List<Getclasstimetabledto> Timetables { get; set; }
    }
}


