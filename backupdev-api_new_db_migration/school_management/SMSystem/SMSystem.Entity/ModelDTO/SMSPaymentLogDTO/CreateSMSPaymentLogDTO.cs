using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.SMSPaymentLogDTO
{
    public class CreateSMSPaymentLogDTO
    {
        [Required(ErrorMessage = "Payment Capture ID is required.")]
        [StringLength(100, ErrorMessage = "Payment Capture ID cannot exceed 100 characters.")]
        public string PaymentCaptureId { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [StringLength(50, ErrorMessage = "Payment Method cannot exceed 50 characters.")]
        public string? PaymentMethod { get; set; }

        [Required(ErrorMessage = "SMS Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "SMS Quantity must be at least 1.")]
        public int SMSQuantity { get; set; }

        [Required(ErrorMessage = "School ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "School ID must be a positive integer.")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Academic Year ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Academic Year ID must be a positive integer.")]
        public int AcademicyearId { get; set; }
    }
}

