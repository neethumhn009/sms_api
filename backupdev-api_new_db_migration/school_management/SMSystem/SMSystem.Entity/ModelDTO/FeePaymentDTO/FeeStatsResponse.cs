using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class FeeStatsResponse
    {
        public decimal TotalFee { get; set; }
        public decimal TotalReceived { get; set; }
        public decimal Pending { get; set; }
        public int TotalStudents { get; set; }
    }
}
