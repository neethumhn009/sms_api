using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class GetStudentFeeTransactionHeaderDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYear {  get; set; }
        public int SchoolId { get; set; }
        public string School { get; set; }
        public string? SchoolAddress { get; set; }
        public string? SchoolLogo { get; set; }
        public string? SchoolPhone { get; set; }
        public string SchoolEmail { get; set; }
        public int StudentId { get; set; }
        public string Student { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? TransactionRule { get; set; }
        public string? TransactionDescription { get; set; }
        public int? FeeCategoryId { get; set; }
        public string? FeeCategory { get; set; }
        public string? FeeCategoryType { get; set; }
        public int? TrasactionLineTermId { get; set; }
        public DateOnly? TransactionLineDates { get; set; }
        public int FrequencyCount { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal? AdjustmentAmount { get; set; }
        public decimal? FineAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? NetBalanceAmount { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly GracePeriodDate { get; set; }
        public string PaymentStatus { get; set; }
        public string? Remarks { get; set; }

        public List<GetStudentFeeAdjustmentTransactionDto> Adjustments { get; set; } = new();
        public List<GetStudentFeeFineTransactionDto> Fines { get; set; } = new();
        public GetFeePaymentDto? FeePayment { get; set; }
    }

    public class GetStudentFeeAdjustmentTransactionDto
    {
        public int Id { get; set; }
        public string? TransactionAdjustId { get; set; }
        public string TransactionLineRule { get; set; }
        public int StudentAdjustmentId { get; set; }
        public string StudentAdjustmentName { get; set; }
        public decimal? AdjustmentAmount { get; set; }
        public decimal? AdjustmentPercentange { get; set; }
        public string AdjustmentStatus { get; set; }
        public string? Remarks { get; set; }
    }

    public class GetStudentFeeFineTransactionDto
    {
        public int Id { get; set; }
        public string? TransactionFineId { get; set; }
        public string TransactionLineRule { get; set; }
        public int StudentFineId { get; set; }
        public string StudentFineName { get; set; }
        public decimal? FineAmount { get; set; }
        public decimal? FinePercentange { get; set; }
        public DateOnly FineDate { get; set; }
        public string FineStatus { get; set; }
        public string? Remarks { get; set; }
    }
    public class GetFeePaymentDto
    {
        public int Id { get; set; }
        public string PaymentId { get; set; }
        public string? PaymentCaptureId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentMethodDetails { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
