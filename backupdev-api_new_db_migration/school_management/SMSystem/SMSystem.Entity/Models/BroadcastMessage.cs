using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class BroadcastMessage : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Teacher")]
        public required string TeacherId { get; set; }

        [ForeignKey("Class")]
        public int ClassId { get; set; }

        public string? Message { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // Attachment fields
        public string? AttachmentUrl { get; set; }
        public string? AttachmentFileName { get; set; }
        public string? AttachmentFileType { get; set; }

        [ForeignKey("Division")]
        public int? DivisionId { get; set; }

        public virtual Class Class { get; set; }
        public virtual Division Division { get; set; }
        public virtual Teacher Teacher { get; set; }

    }
}