using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class StudentGenderStatsDTO
    {
        public int TotalStudents { get; set; }
        public int TotalBoys { get; set; }
        public int TotalGirls { get; set; }
        public int TotalOthers { get; set; }
        public double PercentageBoys { get; set; }
        public double PercentageGirls { get; set; }
        public double PercentageOthers { get; set; }
    }


}
