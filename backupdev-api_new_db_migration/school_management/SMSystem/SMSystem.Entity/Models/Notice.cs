using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class Notice: BaseTimeEntry
    {
        [Key]
        public int NoticeId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MinLength(3, ErrorMessage = "Title is too short.")]
        [MaxLength(100, ErrorMessage = "Title is too long.")]
        [RegularExpression(@"^(?!^\d+$)(?!^[^A-Za-z]+$)(?!\s)(?!.*\s{2,})[A-Za-z0-9\s]*$", ErrorMessage = "Title must contain letters, cannot start with a space, and cannot contain only numbers, special characters, or consecutive spaces.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        public DateOnly Date { get; set; }

        public TimeOnly? StartTime { get; set; }
        
        public TimeOnly? EndTime { get; set; }

        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        
        public string Message { get; set; }

        public bool isPublished { get; set; } = false;
        public string? createdby { get; set; }

        [Required(ErrorMessage = "SchoolId is required.")]
        public int SchoolId { get; set; }
        public School School { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        public ICollection<NoticeRecipient> NoticeRecipients { get; set; }
        public ICollection<NoticeClass> NoticeClasses { get; set; }
    }
}
