using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class FeePaymentGetFilter
    {
        public int? SchoolId { get; set; }
        public int? StudentId { get; set; }
        public int? AcademicYearId { get; set; }
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
        public int? FeeCategoryId { get; set; }
        public FeePaymentStatus? PaymentStatus { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set;}
        public bool? CurrentMonth { get; set; }
        public MonthSelectionType? MonthSelectionType { get; set; }
        public int? MonthCount { get; set; }


    }
}
