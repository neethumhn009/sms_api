using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        [ForeignKey("Sender")]
        public string SenderId { get; set; } = string.Empty;

        [ForeignKey("Receiver")]
        public string ReceiverId { get; set; } = string.Empty;

        public string? Message { get; set; } = string.Empty;
        public string? Attachments { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool? IsRead { get; set; } = false;

        public virtual Applicationuser? Sender { get; set; }
        public virtual Applicationuser? Receiver { get; set; }
    }
}
