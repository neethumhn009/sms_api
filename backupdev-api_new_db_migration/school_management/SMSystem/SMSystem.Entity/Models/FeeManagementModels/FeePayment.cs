using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class FeePayment : BaseEntity
    {
        public FeePaymentStatus PaymentStatus { get; set; }
        public string PaymentId { get; set; }
        public string? PaymentCaptureId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public PaymentMethod? PaymentMethod { get; set; }
        public string? PaymentMethodDetails { get; set; }
        public DateTime? PaymentDate { get; set; }
        public virtual ICollection<StudentFeeTransactionHeader> StudentFeeTransactionHeader { get; set; } = new List<StudentFeeTransactionHeader>();


    }
}
