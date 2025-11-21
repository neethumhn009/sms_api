using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class FeePaymentDto
    {
        public int? FeePaymentId { get; set; } 
        public int StudentId { get; set; }

        public decimal TotalAssignedAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalPendingAmount { get; set; }

        public PaymentMethod? PaymentMode { get; set; } 
        public DateTime PaymentDate { get; set; }
        public FeePaymentStatus? PaymentStatus { get; set; }  = FeePaymentStatus.Pending;
        public int? OrderDetailsId { get; set; } 

        public List<FeePaymentDetailDTO> PaymentDetails { get; set; } = new List<FeePaymentDetailDTO>();
    }

    public class FeePaymentDetailDTO
    {
        public int? Id { get; set; } 
        public int? StudentTermTutionFeeId { get; set; } 
        public int? CategoryFeeAssignmentId { get; set; } 
        public decimal PaidAmount { get; set; }
    }
}

