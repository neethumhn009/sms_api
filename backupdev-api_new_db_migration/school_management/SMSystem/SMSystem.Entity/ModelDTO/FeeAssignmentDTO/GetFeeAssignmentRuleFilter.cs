using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class GetFeeAssignmentRuleFilter
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public FeeAssignmentRule? AssignmentRule { get; set; }
        public bool? Optional { get; set; }
        public bool? IsTeacherMarked { get; set; }
    }
}
