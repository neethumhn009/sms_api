using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class GetgradeDTO
    {
        public int PercentageFrom { get; set; }
        public int PercentageUpto { get; set; }
        public string GradeName { get; set; } 
    }
    public class ExamGradeDTO
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public List<GetgradeDTO> Grading { get; set; } = new List<GetgradeDTO>();
    }
}
