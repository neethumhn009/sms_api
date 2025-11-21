using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO
{
    public class CopyStudentFeeAdjustmentRuleDto
    {
        public int SourceAcademicYearId { get; set; }
        public int TargetAcademicYearId { get; set; }
        public List<int> RuleIds { get; set; } = new();
    }
}
