using SMSystem.Entity.CustomValidations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.NoticeDTO
{
    public class CreateNoticeDTO
    {

        [Required(ErrorMessage = "Title is required.")]
        [RegularExpression(@"^(?!\s)(?!.*\s{2,})(?!\s$).*$",ErrorMessage = "Title must not have leading, trailing, or excessive interspersed spaces.")]
        [DefaultValue("Title")]
        [StringLength(250, ErrorMessage ="Title can't be long input")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required.")]
        [NoPastDate(ErrorMessage = "Notice date cannot be in the past. Please select today's date or a future date.")]
        public DateOnly Date { get; set; }

        [DefaultValue("10:00:00")]
        public TimeOnly? StartTime { get; set; }

        [DefaultValue("12:00:00")]
        public TimeOnly? EndTime { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [MinLength(5, ErrorMessage = "Message is too short.")]
        [MaxLength(500, ErrorMessage = "Message is too long.")]
        [RegularExpression(@"^(?!^\d+$)(?!^[^A-Za-z0-9]+$).+$",
    ErrorMessage = "Message cannot be only numbers or only special characters.")]
        public string Message { get; set; } = "This is message field";


        // List of role IDs for recipients 
        [RequiredNonEmptyList(ErrorMessage = "Recipient details can't be null ")]
        public List<string> RecipientRoleIds { get; set; }

        // List of class IDs and division IDs for targeted classes/divisions
        [RequiredNonEmptyList(ErrorMessage = "Class details can't be null ")]
        public List<string> ClassIds { get; set; }
        //public List<int> DivisionIds { get; set; }

        [Required(ErrorMessage = "School details can't be null")]
        public int SchoolId { get; set; }
        [Required(ErrorMessage = "AcademicYear Id is required.")]
        public int AcademicYearId { get; set; }
        public string? createdbyId { get; set; }
    }
    public class NoticeResponseDTO
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public DateOnly Date { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
    }
    public class TeacherNoticeDTO
    {
        public string Title { get; set; }
        public DateOnly Date { get; set; }
        public string IssuedBy { get; set; } // Assuming static "Admin/Office"
        public string Participants { get; set; } // Comma-separated class names
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string Remarks { get; set; } // Message content
    }


}
