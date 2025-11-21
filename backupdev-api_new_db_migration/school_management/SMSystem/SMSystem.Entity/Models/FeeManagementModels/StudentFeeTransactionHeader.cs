using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeTransactionHeader : BaseEntity
    {
        public int AcademicYearId { get; set; }
        public int SchoolId { get; set; }
        public int StudentId { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? TransactionRule { get; set; }
        public string? TransactionDescription { get; set; }
        public int? FeeCategoryId { get; set; }
        public int? TrasactionLineTermId {  get; set; }
        public DateOnly? TransactionLineDates { get; set; }
        public int FrequencyCount { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseAmount { get; set; }
        public decimal? AdjustmentAmount { get; set; }
        public decimal? FineAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public decimal? PaidAmount { get;set; }
        public decimal? NetBalanceAmount { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly GracePeriodDate { get; set; }
        public FeePaymentStatus PaymentStatus { get; set; }
        public string? Remarks { get; set; }
        public int? PaymentId { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; }
        [ForeignKey(nameof(StudentId))]
        public virtual Student Student { get; set; }
        [ForeignKey(nameof(AcademicYearId))]
        public virtual AcademicYear AcademicYear { get; set; }
        [ForeignKey(nameof(TrasactionLineTermId))]
        public virtual AcademicTerm AcademicTerm { get; set; }
        [ForeignKey(nameof(FeeCategoryId))]
        public virtual FeeCategory FeeCategory { get; set; }
        [ForeignKey(nameof(PaymentId))]
        public virtual FeePayment FeePayment { get; set; }
        public ICollection<StudentFeeAdjustmentTransaction> StudentFeeAdjustmentTransactions { get; set; } 
            = new List<StudentFeeAdjustmentTransaction>();
        public ICollection<StudentFeeFineTransaction> StudentFeeFineTransactions { get; set; }
           = new List<StudentFeeFineTransaction>();


    }
}
