using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class StudentDetailsDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int? RollNo { get; set; }
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public DateOnly ExamDate { get; set; }
    }

}
