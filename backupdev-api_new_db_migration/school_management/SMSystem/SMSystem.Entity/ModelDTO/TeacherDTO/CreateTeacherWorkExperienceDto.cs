using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class CreateTeacherWorkExperienceDto
    {
        [Required]
        public List<TeacherWorkexperienceDto> workexperiences { get; set; }
    }
}
