using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class PaymentHistory : BaseTimeEntry
    {
        [Key]
        public int PaymentHistoryId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentStatus { get; set; }
        public PaymentMethodEnum? PaymentMethod { get; set; }
        public string? Comment { get; set; }
        public int TransactionId { get; set; }

        // Foreign keys
        [Required]
        [ForeignKey("StudentFee")]
        public int StudentFeeId { get; set; }

        // Navigation properties
        public StudentFee StudentFee { get; set; }

    }

}
