using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeDashboardDTO
{
    public class RecentPaymentDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
