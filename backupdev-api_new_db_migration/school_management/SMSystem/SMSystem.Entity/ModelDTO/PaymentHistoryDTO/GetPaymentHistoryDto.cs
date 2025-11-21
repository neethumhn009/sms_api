using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.PaymentHistoryDTO
{
    public class GetPaymentHistoryDto
    {
        // Payment History details
        public int PaymentHistoyId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentStatus { get; set; }
        public PaymentMethodEnum? PaymentMethod { get; set; }
        public int TransactionId { get; set; }
        public string Comment { get; set; }

    }
    
}
