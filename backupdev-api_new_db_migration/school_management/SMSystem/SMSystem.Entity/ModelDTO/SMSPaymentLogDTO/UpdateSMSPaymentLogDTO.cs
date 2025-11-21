using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.SMSPaymentLogDTO
{
    public class UpdateSMSPaymentLogDTO
    {
        [StringLength(100, ErrorMessage = "Payment Capture ID cannot exceed 100 characters.")]
        public string? PaymentCaptureId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal? Amount { get; set; }

        [StringLength(50, ErrorMessage = "Payment Method cannot exceed 50 characters.")]
        public string? PaymentMethod { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "SMS Quantity must be at least 1.")]
        public int? SMSQuantity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "School ID must be a positive integer.")]
        public int? SchoolId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Academic Year ID must be a positive integer.")]
        public int? AcademicyearId { get; set; }
    }
}