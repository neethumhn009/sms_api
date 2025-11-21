using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentProgressCardDTO
{
    public class CompetencyProgressResponseDto
    {
        public int StudentId { get; set; }
        public int CompletedItems { get; set; }  
        public int TotalItems { get; set; }
        public int CompletedTerms { get; set; }
        public int TotalTerms { get; set; }
        public double ProgressPercent { get; set; }
    }
}
