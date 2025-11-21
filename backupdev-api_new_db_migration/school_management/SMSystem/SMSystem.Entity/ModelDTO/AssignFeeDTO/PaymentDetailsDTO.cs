using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignFeeDTO
{
    public class PaymentDetailsDTO
    {
        public string? PaymentCaptureId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public int OrderDetailsId { get; set; }
        public string? OrderId { get; set; }

    }
}
