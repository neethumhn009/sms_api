using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class FeePaymentResponse
    {
        public int Id { get; set; }
        public string? PaymentId { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public PaymentMethod Method { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? PaymentDate { get; set; }
        public FeePaymentStatus PaymentStatus { get; set; }
        public string Status { get; set; }
        public decimal TotalAssignedAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalPendingAmount { get; set; }
        public decimal Amount { get; set; }
        public int? StudentTermTutionFeeId { get; set; }
        public int? CategoryFeeAssignmentId { get; set; }
        public string? CategoryName { get; set; }
        public int? OrderDetailsId { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public OrderDetailsResponse? OrderDetails { get; set; }
    }

    public class OrderDetailsResponse
    {
        public int OrderDetailsId { get; set; }
        public string OrderId { get; set; }
        public string? PaymentCaptureId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

