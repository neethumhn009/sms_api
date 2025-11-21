using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Fees
{
    public class MonthlyFeeStatusDto
    {
        public string Month { get; set; } = null!;
        public decimal ReceivedAmount { get; set; }
        public decimal PendingAmount { get; set; }
    }
}
