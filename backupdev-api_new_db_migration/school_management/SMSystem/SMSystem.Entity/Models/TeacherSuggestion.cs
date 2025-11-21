using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class TeacherSuggestion
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Recipient")]
        public required string RecipientId { get; set; }
        public virtual Applicationuser? Recipient { get; set; }

        [ForeignKey("Teacher")]
        public required string TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }

        public required string? Subject { get; set; }

        public required string Message { get; set; }

        public string? Attachments { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? Feedbacktype { get; set; }
        public bool? IsRead { get; set; } = false;
        [ForeignKey("AcademicYear")]
        public int? AcademicyearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public virtual School School { get; set; }
        [ForeignKey("Student")]
        public int? studentId { get; set; }
        public virtual Student Student { get; set; }

        public feedbackstatus Feedbackstatus { get; set; }
        public category? category { get; set; }
        public string? Reply { get; set; }
        public ICollection<TeacherSuggestionReply> RepliesToTeacherSuggestions { get; set; }

    }
}
