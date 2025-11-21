using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class UpdateAssignStudentsToRuleRequestDto
    {
        public List<UpdateRuleStudentAssignmentRequestDto> UpdateAssignments { get; set; } = new List<UpdateRuleStudentAssignmentRequestDto>();
    }
    public class UpdateRuleStudentAssignmentRequestDto
    {
        public int RuleId { get; set; }
        public List<int> StudentIds { get; set; } = new List<int>();
    }
}

