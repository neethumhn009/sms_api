
using SMSystem.Entity.ModelDTO.PaymentHistoryDTO;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentFeeDTO
{
    public class GetStudentFeeDetailsDto
    {
        // Student Fee details
        public int StudentFeeId { get; set; }
        public decimal RemainingAmountToPay { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal TotalStudentFeeAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }

        // Fee type details
        public int FeeTypeId { get; set; }
        public decimal FeeAmount { get; set; }
        public string? Description { get; set; }
        public DateOnly DueDate { get; set; }

        // Payment History
        public ICollection<GetPaymentHistoryDto> paymentHistoryDtos { get; set; }
    }
}
