using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Examnamesdto
    {
        public int ExamID { get; set; }
        public string? ExamName { get; set; }
        public List<ClassDto> Classes { get; set; }
    }
    public class ClassDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
    }
}
