using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class CreateFeePaymentRequest
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime PaymentDate { get; set; }
        public FeePaymentStatus PaymentStatus { get; set; }
        public List<CreateFeePaymentCategoryRequest> Categories { get; set; } = new();
    }

    public class CreateFeePaymentCategoryRequest
    {
        public int FeeCategoryId { get; set; }

    }
}
