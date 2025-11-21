using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class FeeType : BaseTimeEntry
    {
        [Key]
        public int FeeTypeId { get; set; }
        public string? FeeName { get; set; }
        public FeeTypeTerm FeeTerm { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }
        public School? School { get; set; } = null;
        public AcademicYear? AcademicYear { get; set; } = null;

        public ICollection<Income> Income { get; set; }
        public ICollection<ExtraFee> ExtraFee { get; set; }
        public ICollection<AssignFee>? AssignFees { get; set; }



    }
}
