using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class CreateFeePaymentDto
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public int StudentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? PaymentMethodDetails { get; set; }
        public List<FeeAssignmentDto> Assignments { get; set; } = new();
    }

    public class FeeAssignmentDto
    {
        public decimal Amount { get; set; }
        public int TransactionId { get; set; } 
    }
}
