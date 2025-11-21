using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SMSystem.Entity.Models
{
    public class ParentChat
    {
        public int Id { get; set; }
        public string ParentId { get; set; }
        public string TeacherId { get; set; }
        public string? Content { get; set; }
        public string? AttachmentPath { get; set; } // Store file path
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    }
}
