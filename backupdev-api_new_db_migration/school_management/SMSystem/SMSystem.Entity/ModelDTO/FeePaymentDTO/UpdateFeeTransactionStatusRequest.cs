using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class UpdateFeeTransactionStatusRequest
    {
        public List<int> Ids { get; set; } = new();
        public bool IsActive { get; set; }
    }
}
