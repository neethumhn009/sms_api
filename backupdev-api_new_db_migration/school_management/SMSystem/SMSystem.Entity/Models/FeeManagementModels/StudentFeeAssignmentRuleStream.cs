using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAssignmentRuleStream : BaseEntity
    {
        public int StudentFeeAssignmentRuleId { get; set; }
        public int StreamId { get; set; }
        [ForeignKey(nameof(StudentFeeAssignmentRuleId))]
        public virtual StudentFeeAssignmentRule StudentFeeAssignmentRule { get; set; } = null!;
        [ForeignKey(nameof(StreamId))]
        public virtual StreamSchool StreamSchool { get; set; } = null!;
    }
}
