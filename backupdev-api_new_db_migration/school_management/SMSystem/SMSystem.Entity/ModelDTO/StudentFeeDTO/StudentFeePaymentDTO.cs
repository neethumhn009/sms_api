using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeDTO
{
    public class StudentFeePaymentDTO
    {
        public string FeeName { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public decimal AssignedAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal PendingAmount { get; set; }
        public string Status { get; set; } = null!;
    }
}
