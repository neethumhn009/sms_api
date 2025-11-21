using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class FeeCategory : BaseEntity
    {
        public required string CategoryName { get; set; }
        public FeeCategoryType CategoryType { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public required int SchoolId { get; set; }
        public bool Optional { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; }

        public virtual ICollection<StudentFeeTransactionHeader> StudentFeeTransactionHeader { get; set; } = new List<StudentFeeTransactionHeader>();
        public virtual ICollection<StudentFeeAssignmentRule> StudentFeeAssignmentRules { get; set; }
= new List<StudentFeeAssignmentRule>();

    }
}
