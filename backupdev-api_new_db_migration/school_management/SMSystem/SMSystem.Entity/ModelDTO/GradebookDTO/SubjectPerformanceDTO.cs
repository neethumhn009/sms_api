using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class SubjectPerformanceDTO
    {
        public string SubjectName { get; set; }
        public int? ExamScore { get; set; }
        public int? AssignmentScore { get; set; }
        public string FinalGrade { get; set; }
    }
}
