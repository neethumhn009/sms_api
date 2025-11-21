namespace SMSystem.Entity.ModelDTO.SMSBalanceDTO
{
    public class SMSDebitResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int QuantityDebited { get; set; }
        public int RemainingBalance { get; set; }
        public int UsageLogId { get; set; }
        public DateTime? DebitedAt { get; set; }
    }
}