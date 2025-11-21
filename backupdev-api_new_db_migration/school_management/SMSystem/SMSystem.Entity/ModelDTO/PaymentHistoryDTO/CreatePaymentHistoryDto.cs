using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.PaymentHistoryDTO
{
    public class CreatePaymentHistoryDto
    {

        [Required(ErrorMessage = "Amount can't be null")]

        public required decimal AmountPaid { get; set; }

        [Required(ErrorMessage = "Payment Date can't be null")]
        public DateTime PaymentDate { get; set; }

        [Required(ErrorMessage = "Payment Method can't be null")]
        public PaymentMethodEnum? PaymentMethod { get; set; }

        [Required(ErrorMessage = "TransactionId can't be null")]
        public int TransactionId { get; set; }

        [Required(ErrorMessage = "Payment Status can't be null")]
        public string PaymentStatus { get; set; }

        public string? Comment { get; set; }

    }

}
