using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class TopPerformerDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public string Division { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int TotalMarks { get; set; }
    }
    public class TopperDTO
    {
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public int TotalMarks { get; set; }
    }


}
