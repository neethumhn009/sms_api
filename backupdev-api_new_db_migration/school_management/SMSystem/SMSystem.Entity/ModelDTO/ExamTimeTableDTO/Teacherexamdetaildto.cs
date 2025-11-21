using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Teacherexamdetaildto
    {
        public int ExamID { get; set; }
        public string ExamName { get; set; }
        public string? ClassName { get; set; }
        public List<string> DivisionNames { get; set; }
        public IEnumerable<teacherSubjectsExamDto> Subjects { get; set; }
    }
    public class teacherSubjectsExamDto
    {
        public string SubjectName { get; set; }
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string ExamEndTime { get; set; }
        public string TotalDuration { get; set; }
        

        public int? ExamTotalMarks { get; set; }
        public int? ExamMinimumMarks { get; set; }
        public string? portions { get; set; }

    }
}


