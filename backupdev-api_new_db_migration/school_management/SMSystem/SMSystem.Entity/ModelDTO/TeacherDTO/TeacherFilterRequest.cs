using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class TeacherFilterRequest
    {
        [Required(ErrorMessage = "Academic Stage ID is required")]
        public int AcademicStageId { get; set; }

        [Required(ErrorMessage = "Subject ID is required")]
        public int SubjectId { get; set; }

    }
}
