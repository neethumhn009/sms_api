using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class AssignFee:BaseTimeEntry
    {
        [Key]
        public int AssignFeeId { get; set; }
        public decimal FeeAmount { get; set; }
        public DateOnly DueDate { get; set; }
        public string? OtherFeeName { get; set; }
        public string? Description { get; set; }

        [ForeignKey("Class")]
        public int ClassId { get; set; }

        [ForeignKey("Division")]
        public int DivisionId { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }

        [ForeignKey("FeeType")]
        public int FeeTypeId { get; set; }
        public decimal? ExtraFee { get; set; } 
        public decimal? LateCharge { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? GSTPercentage { get; set; }
        public decimal TotalFee
        {
            get
            {
                decimal extraFee = ExtraFee ?? 0;
                decimal lateCharge = LateCharge ?? 0;
                decimal discount = DiscountPercentage ?? 0;
                decimal gst = GSTPercentage ?? 0;

                decimal discountAmount = (FeeAmount * (discount / 100));
                decimal taxableAmount = FeeAmount - discountAmount;
                decimal gstAmount = taxableAmount * (gst / 100);

                return taxableAmount + gstAmount + extraFee + lateCharge;
            }
        }
        public virtual AcademicYear? AcademicYear { get; set; }
        public virtual Class Class { get; set; } = null!;
        public virtual Division Division { get; set; } = null!;
        public virtual School? School { get; set; } = null;
        public virtual FeeType FeeType { get; set; } = null!;
        public ICollection<StudentFeeTransaction> StudentFeeTransactions { get; set; }

    }
}
