using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAssignmentRuleStage : BaseEntity
    {
        public int StudentFeeAssignmentRuleId { get; set; }
        public int AcademicStageId { get; set; }
        [ForeignKey(nameof(AcademicStageId))]
        public virtual AcademicsStage AcademicStage { get; set; }
        [ForeignKey(nameof(StudentFeeAssignmentRuleId))]
        public virtual StudentFeeAssignmentRule StudentFeeAssignmentRule { get; set; } = null!;

    }
}
