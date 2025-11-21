using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class SMSUsageLog : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        
        public int SchoolId { get; set; }
        public virtual School School { get; set; }
        
        public int SMSBalanceId { get; set; }
        public virtual SMSBalance SMSBalance { get; set; }
        
        public int QuantityUsed { get; set; }
        public string? Purpose { get; set; }
        public string? RecipientType { get; set; } // e.g., "Student", "Parent", "Teacher"
        public string? RecipientId { get; set; }
        public string? MessageContent { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }
}