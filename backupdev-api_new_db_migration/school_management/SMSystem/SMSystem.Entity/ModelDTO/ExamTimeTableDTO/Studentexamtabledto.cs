using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Studentexamtabledto
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string ExamName { get; set; }
        public string? ClassName { get; set; }
        public IEnumerable<studentSubjectExamDto> Subjects { get; set; }
        public List<Examdetailsdto> Exams { get; set; }


    }
    public class studentSubjectExamDto
    {
        public string SubjectName { get; set; }
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string ExamEndTime { get; set; }
        public string TotalDuration { get; set; }
    }


}
