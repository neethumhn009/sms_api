using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignFeeDTO
{
    public class StudentFeeTransactionDTO
    {
        public int StudentFeeTransactionId { get; set; }
        public int StudentId { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? StudentName { get; set; }
        public string? ClassName { get; set; }
        public string? DivisionName { get; set; }
        public int AssignFeeId { get; set; }
        public decimal AssignedAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal PendingAmount { get; set; }
        //public DateTime DueDate { get; set; }
        public DateTime? LastPaidOn { get; set; }
        public string Status { get; set; }
        public string InstallmentStatus { get; set; }

        public AssignFeeDTO AssignFee { get; set; }
        public OrderDetailsDTO OrderDetails { get; set; }
    }

    public class AssignFeeDTO
    {
        public int AssignFeeId { get; set; }
        public decimal FeeAmount { get; set; }
        public DateOnly? DueDate { get; set; }
        public string? Description { get; set; }
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolEmail { get; set; }
        public string? SchoolAddress { get; set; }
        public string? Schoolcity { get; set; }
        public string? schoolpincode { get; set; }
        public string? schoollogo { get; set; }
        public string? schoolnumber { get; set; }
        //public DateOnly StartDate { get; set; }
        //public DateOnly EndDate { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicyearName { get; set; }
        public string? MobileNumber { get; set; }
        public string? principalphone { get; set; }
        public decimal? ExtraFee { get; set; }
        public decimal? LateCharge { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? GSTPercentage { get; set; }
        public decimal TotalFee { get; set; }
        public int feetypeId { get; set; }
        public string feetypename { get; set; }
    }

    public class OrderDetailsDTO
    {
        public int OrderDetailsId { get; set; }
        public string OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string paymentmethod { get; set; }
        public string? PaymentCaptureId { get; set; }

    }

}
