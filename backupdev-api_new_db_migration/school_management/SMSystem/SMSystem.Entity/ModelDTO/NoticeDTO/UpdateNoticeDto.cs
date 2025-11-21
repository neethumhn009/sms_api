using SMSystem.Entity.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.NoticeDTO
{
    public class UpdateNoticeDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(3, ErrorMessage = "Title is too short.")]
        [StringLength(150, ErrorMessage = "Title can't be long input")]
        [RegularExpression(@"^(?!\s)(?!.*\s{2,})(?!\s$).*$", ErrorMessage = "Title must not have leading, trailing, or excessive interspersed spaces.")]

        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required.")]
        [FutureDateOnly()]
        public DateOnly Date { get; set; }

        public TimeOnly? StartTime { get; set; }

        public TimeOnly? EndTime { get; set; }

        [Required(ErrorMessage = "Message is required.")]

        //[MaxLength(500, ErrorMessage = "Message is too long.")]
        //[RegularExpression(@"^(?=.*[A-Za-z])(?=.*[A-Za-z0-9\s.,!?:/-])[A-Za-z0-9\s.,!?:/-]+$",
        //                     ErrorMessage = "Message must contain at least one letter and can include numbers, spaces, dates, times, and basic punctuation (.,!?:/-). Invalid inputs like 0000, @#$%^, or 123456 are not allowed.")]
        public string Message { get; set; } = "This is message field";


        [RequiredNonEmptyList(ErrorMessage = "Recipient details can't be null ")]
        public List<string?> RecipientRoleIds { get; set; }

        [RequiredNonEmptyList(ErrorMessage = "Class details can't be null ")]
        public List<string?> ClassIds { get; set; }

        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string? createdbyId { get; set; }


    }
}
