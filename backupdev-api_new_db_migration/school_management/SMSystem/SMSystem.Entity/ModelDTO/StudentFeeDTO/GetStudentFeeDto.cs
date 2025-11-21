using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentFeeDto
    {
        // Student Fee details
        public int StudentFeeId { get; set; }
        public decimal RemainingAmountToPay { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal TotalStudentFeeAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        
        // Fee type details
        public int FeeTypeId { get; set; }
        public decimal FeeAmount { get; set; }
        public string? Description { get; set; }
        public DateOnly DueDate { get; set; }
           
        //student details
        public int StudentId { get; set; }
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }
        public string StudentName { get; set; }
        //public int rollNo { get; set; }
        //public int classId { get; set; }
        //public string className { get; set; }
        //public int DivisonId { get; set; }
        //public string DivisionName { get; set; }



    }
}
