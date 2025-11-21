using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class AcademicTerm : BaseEntity
    {
        public required int AcademicYearId { get; set; }
        public required int SchoolId { get; set; }
        public required string TermName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int DueDay { get; set; }
        public int GracePeriod { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly OverDueDate { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; } = null!; 

        [ForeignKey(nameof(AcademicYearId))]
        public virtual AcademicYear AcademicYear { get; set; } = null!;

        public virtual ICollection<StudentFeeAssignmentRulePeriod> StudentFeeAssignmentRulePeriods { get; set; }
= new List<StudentFeeAssignmentRulePeriod>();
        public virtual ICollection<StudentFeeTransactionHeader> StudentFeeTransactionHeader { get; set; } = new List<StudentFeeTransactionHeader>();

    }
}
