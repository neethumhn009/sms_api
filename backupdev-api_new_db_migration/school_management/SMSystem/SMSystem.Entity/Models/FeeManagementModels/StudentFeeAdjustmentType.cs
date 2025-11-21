using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAdjustmentType : BaseEntity
    {
        public FeeAdjustType FeeAdjustType { get; set; }
        public required string FeeAdjustmentNature { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<StudentFeeAdjustmentRule> FeeAdjustmentRules { get; set; } = new List<StudentFeeAdjustmentRule>();

        public virtual ICollection<StudentFeeAssignmentRulePeriod> StudentFeeAssignmentRulePeriods { get; set; }
= new List<StudentFeeAssignmentRulePeriod>();

    }
}
