using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Examsnamestudent
    {
        public int ExamID { get; set; }
        public string? ExamName { get; set; }
        public DateOnly? ExamDate { get; set; } // Add the exam date property
    }
}
