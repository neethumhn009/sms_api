using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AcademicYearDTO
{
    public class GetAcademicYearDTO
    {
        public int AcademicYearId { get; set; }
        public int SchoolId { get; set; }
        public DateOnly StartDate { get; set; } 
        public DateOnly EndDate { get; set; }
        public int NumberofTerms { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyActive { get; set; } 
        public string Description { get; set; }
        
    }
}
