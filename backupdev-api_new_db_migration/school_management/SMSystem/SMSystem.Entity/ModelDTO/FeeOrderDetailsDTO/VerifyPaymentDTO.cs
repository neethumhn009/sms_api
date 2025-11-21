using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeOrderDetailsDTO
{
    public class VerifyPaymentDTO
    {
        public string PaymentId { get; set; }

    }
    public class PaymentSuccessDTO
    {
        public string Message { get; set; }
        public string TransactionId { get; set; }
        public string FeeName { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime? PaidOn { get; set; }
        public string PaymentMode { get; set; }
    }

}
