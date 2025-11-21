using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.GradeMarkDTO
{
    public class GetGradeMarkDTO
    {
        public int GradeId { get; set; }
        public string ExamName { get; set; }
        public string GradeName { get; set; }
        public int PercentageFrom { get; set; }
        public int PercentageUpto { get; set; }
        public int? GradePoint { get; set; }
        public string Description { get; set; }
        public int? schoolId { get; set; }
    }
    public class exportgrademarkDTO
    { 
        public string gradename { get; set; }
        public int PercentageFrom { get; set; }
        public int PercentageUpto { get; set; }
        public int? GradePoint { get; set; }
        public string Description { get; set; }

    }
}
