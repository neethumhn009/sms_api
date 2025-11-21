using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class ParentGradebookDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public List<SubjectPerformanceDTO> SubjectPerformances { get; set; }
        public decimal OverallPercentage { get; set; }
        public string OverallGrade { get; set; }
    }

}
