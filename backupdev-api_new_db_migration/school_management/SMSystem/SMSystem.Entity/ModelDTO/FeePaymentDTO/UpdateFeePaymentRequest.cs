using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class UpdateFeePaymentRequest
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime PaymentDate { get; set; }
        public FeePaymentStatus PaymentStatus { get; set; }
        public List<UpdateFeePaymentCategoryRequest> Categories { get; set; } = new();
    }

    public class UpdateFeePaymentCategoryRequest
    {
        public int Id { get; set; }
        public int FeeCategoryId { get; set; }

    }
}
