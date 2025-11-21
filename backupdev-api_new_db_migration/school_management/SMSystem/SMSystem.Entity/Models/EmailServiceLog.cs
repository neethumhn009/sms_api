namespace SMSystem.Entity.Models
{

    // Keep Email sent Status Log
    public class EmailServiceLog
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public string FromEmail { get; set; }
        public string ToEmail { get; set; }
        public string Description { get; set; }
        public bool IsSent { get; set; }
        public bool IsFail { get; set; }
        public DateTime SendAt { get; set; }
    }
}