using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{

    // To store each student's fees
    public class StudentFee:BaseTimeEntry  
    {
        [Key]
        public int StudentFeeId { get; set; }

        [ForeignKey("FeeType")]
        public int FeeTypeId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        // The amount of fee assigned to the student from FeeType
        public decimal TotalFeeAmount { get; set; }

        public decimal TotalPaidAmount { get; set; }
        // The remaining balance after payments
        public decimal RemainingAmount { get; set; }

        // The status of the fee (Paid, Pending, Partially Paid, etc.)
        public PaymentStatus PaymentStatus { get; set; }

        // Navigation properties
        public FeeType FeeType { get; set; }
        public Student Student { get; set; }
        public School School { get; set; }

        // List of payment histories related to this fee
        public ICollection<PaymentHistory> PaymentHistories { get; set; }
    }
}
