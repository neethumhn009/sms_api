namespace SMSystem.Entity.ModelDTO.SMSPaymentLogDTO
{
    public class GetSMSPaymentLogDTO
    {
        public int Id { get; set; }
        public string? PaymentCaptureId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public int SMSQuantity { get; set; }
        public int? SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public int? AcademicyearId { get; set; }
        public string? AcademicYearDescription { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}