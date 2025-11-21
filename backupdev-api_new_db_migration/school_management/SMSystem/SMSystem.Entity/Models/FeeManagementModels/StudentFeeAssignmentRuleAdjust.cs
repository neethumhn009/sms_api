using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAssignmentRuleAdjust : BaseEntity
    {
        public int StudentFeeAssignmentRuleId { get; set; }
        public int AdjustId { get; set; }
        [ForeignKey(nameof(StudentFeeAssignmentRuleId))]
        public virtual StudentFeeAssignmentRule StudentFeeAssignmentRule  { get; set; }
        [ForeignKey(nameof(AdjustId))]
        public virtual StudentFeeAdjustmentRule  FeeAdjustmentRule{ get; set; }
    }
}
