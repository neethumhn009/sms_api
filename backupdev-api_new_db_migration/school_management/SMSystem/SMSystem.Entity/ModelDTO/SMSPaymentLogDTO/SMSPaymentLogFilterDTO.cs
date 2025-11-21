namespace SMSystem.Entity.ModelDTO.SMSPaymentLogDTO
{
    public class SMSPaymentLogFilterDTO
    {
        public int? SchoolId { get; set; }
        public int? AcademicyearId { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public int? MinSMSQuantity { get; set; }
        public int? MaxSMSQuantity { get; set; }
    }
}