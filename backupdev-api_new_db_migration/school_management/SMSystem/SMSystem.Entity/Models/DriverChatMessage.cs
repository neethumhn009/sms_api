using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    public class DriverChatMessage
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public string? Message { get; set; } = string.Empty;
        public string? Attachments { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool? IsRead { get; set; } = false;
    }
}
