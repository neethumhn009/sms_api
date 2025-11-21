

using SMSystem.Entity.Models.FeeManagementModels;

namespace SMSystem.Entity.Models
{
    public class OrderDetails
    {
        public int OrderDetailsId { get; set; }
        public string OrderId { get; set; }
        public string? PaymentCaptureId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Status { get; set; }
        public string? PaymentMethod { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<StudentFeeTransaction> StudentFeeTransactions { get; set; }    
    }
}
