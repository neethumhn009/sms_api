using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.Studentresults;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class SubmissionStatusUpdateDTO
    {
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int ExamId { get; set; }
        public int AcademicYearId { get; set; }

    }

}
