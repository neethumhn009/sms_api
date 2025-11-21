using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class ExamSubjectsDTO
    {
        public int ExamId { get; set; }
        public string? ExamName { get; set; }
        public List<examClassSubjectsDTO> ClassSubjects { get; set; } = new List<examClassSubjectsDTO>();
    }
    public class examClassSubjectsDTO
    {
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public List<examSubjectDTO> Subjects { get; set; } = new List<examSubjectDTO>();
    }

    public class examSubjectDTO
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
    }
}
