using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class TeacherNotification
    {
        [Key]
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string RecipientUserId { get; set; } // The teacher's user ID
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
        [ForeignKey("Student")]
        public int? StudentId { get; set; } // <-- Add this
        public string? SenderUserId { get; set; }      // ✅ NEW
        public string? SenderRole { get; set; }
        public virtual Student Student { get; set; }
    }
}
