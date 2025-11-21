namespace SMSystem.Entity.ModelDTO.SMSBalanceDTO
{
    public class GetSMSBalanceDTO
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public int TotalRecharged { get; set; }
        public int TotalUsed { get; set; }
        public int AvailableBalance { get; set; }
        public DateTime? LastRechargeDate { get; set; }
        public DateTime? LastUsedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}