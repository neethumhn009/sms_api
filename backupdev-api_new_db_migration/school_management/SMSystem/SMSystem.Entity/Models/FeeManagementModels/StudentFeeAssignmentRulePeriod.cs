using DocumentFormat.OpenXml.Drawing.Diagrams;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeAssignmentRulePeriod : BaseEntity
    {
        public int StudentFeeAssignmentRuleId { get; set; }
        public int? TermId { get; set; }
        public int? Year {  get; set; }
        public FeeMonth? Month { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Amount { get; set; } = 0m;
        public int? GracePeriod { get; set; } = 0;
        public int? AdjustTypeId { get; set; }
        public DateOnly? DueDate { get; set; } 
        public DateOnly? OverDueDate { get; set; }
        [ForeignKey(nameof(AdjustTypeId))]
        public virtual StudentFeeAdjustmentType FeeAdjustmentType { get; set; }
        [ForeignKey(nameof(StudentFeeAssignmentRuleId))]
        public virtual StudentFeeAssignmentRule StudentFeeAssignmentRule { get; set; } = null!;
        [ForeignKey(nameof(TermId))]
        public virtual AcademicTerm Term { get; set; } 
    }

}
