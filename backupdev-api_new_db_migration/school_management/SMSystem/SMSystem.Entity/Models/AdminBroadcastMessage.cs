using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class AdminBroadcastMessage
    {
        [Key]
        public int Id { get; set; }
        public required string Message { get; set; }
        public required string SentBy { get; set; }  // AdminId or System
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public required string ReceiverRoleId { get; set; } // Teacher RoleId
        public required string SchoolId { get; set; }       // So messages are school-specific
    }
}
