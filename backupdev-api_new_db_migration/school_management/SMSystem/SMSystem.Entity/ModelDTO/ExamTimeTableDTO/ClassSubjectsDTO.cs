using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class ClassSubjectsDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public List<SubjectDTO> Subjects { get; set; }
    }
    public class SubjectDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
    }
}
