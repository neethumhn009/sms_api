using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class GetStudentFeeSummaryDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public decimal? TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public List<GetStudentFeeDueDateDto> FeeDueDates { get; set; } = new();
    }
    public class GetStudentFeeDueDateDto
    {
        public DateOnly DueDate { get; set; }
        public List<GetStudentFeeTransactionHeaderDto> FeeAssignments { get; set; } = new();
    }
}
