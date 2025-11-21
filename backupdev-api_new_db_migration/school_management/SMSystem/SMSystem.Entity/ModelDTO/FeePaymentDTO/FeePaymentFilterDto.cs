using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class FeePaymentFilterDto
    {
        public int? FeeCategoryId { get; set; }
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
        public FeeCategoryFrequency? Frequency { get; set; }
        public FeePaymentStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
