using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class FeeAssignFilterDto
    {
        public int SchoolId { get; set; }             
        public int AcademicYearId { get; set; }
        public int? CategoryId { get; set; }
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
    }
}
