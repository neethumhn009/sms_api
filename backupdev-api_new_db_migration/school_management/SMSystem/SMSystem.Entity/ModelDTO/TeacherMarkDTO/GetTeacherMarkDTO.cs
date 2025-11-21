using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherMarkDTO
{
    public class GetTeacherMarkDTO
    {
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int ParticularMarks { get; set; }
        public int WrittenMarks { get; set; }
        public int VivaMarks { get; set; }
        public int TotalMarks { get; set; }
    }
}
