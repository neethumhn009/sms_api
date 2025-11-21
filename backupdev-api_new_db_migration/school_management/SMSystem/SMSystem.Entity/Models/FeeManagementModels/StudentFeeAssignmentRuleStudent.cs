using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAssignmentRuleStudent : BaseEntity
    {
        public int StudentFeeAssignmentRuleId { get; set; }
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentFeeAssignmentRuleId))]
        public virtual StudentFeeAssignmentRule StudentFeeAssignmentRule { get; set; } = null!;
        [ForeignKey(nameof(StudentId))]
        public virtual Student Student { get; set; }
    }
}
