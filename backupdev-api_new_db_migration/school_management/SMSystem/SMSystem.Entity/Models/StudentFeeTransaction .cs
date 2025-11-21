using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class StudentFeeTransaction : BaseTimeEntry
    {
        [Key]
        public int StudentFeeTransactionId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        [ForeignKey("AssignFee")]
        public int AssignFeeId { get; set; }
        public AssignFee AssignFee { get; set; } = null!;

        public decimal AssignedAmount { get; set; } // Total fee assigned
        public decimal PaidAmount { get; set; } = 0; // Total paid by the student
        public decimal PendingAmount { get; set; } // Remaining amount

        public DateTime DueDate { get; set; }
        public DateTime? LastPaidOn { get; set; }

        public decimal DiscountPercentage { get; set; }
        public decimal GSTPercentage { get; set; }
        public decimal LateFee { get; set; }

        public string Status { get; set; } = "Pending"; // Paid, Pending, Overdue

        [ForeignKey("OrderDetails")]
        public int? OrderDetailsId { get; set; }
        public OrderDetails? OrderDetails { get; set; } // Razorpay transaction details

        public string InstallmentStatus { get; set; } // e.g., "9 of 10 Paid"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
