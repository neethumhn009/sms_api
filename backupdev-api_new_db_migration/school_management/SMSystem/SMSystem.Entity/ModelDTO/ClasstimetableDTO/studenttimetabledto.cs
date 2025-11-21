using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class studenttimetabledto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public string SubjectName { get; set; }
        public string TeacherName { get; set; }
        //public List<Examdetailsdto> Exams { get; set; }
    }
    public class DailyTimetableDTO
    {
        public string Day { get; set; }
        public List<studenttimetabledto> Timetables { get; set; } = new List<studenttimetabledto>();
    }

}
