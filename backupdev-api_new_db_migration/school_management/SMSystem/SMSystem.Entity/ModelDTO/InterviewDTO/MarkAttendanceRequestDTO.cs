using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class MarkAttendanceRequestDTO
    {
        [Required(ErrorMessage = "Interview ID is required")]
        public int InterviewId { get; set; }

        [Required(ErrorMessage = "IsPresent status is required")]
        public bool IsPresent { get; set; }

        public string? Remarks { get; set; }
    }
}