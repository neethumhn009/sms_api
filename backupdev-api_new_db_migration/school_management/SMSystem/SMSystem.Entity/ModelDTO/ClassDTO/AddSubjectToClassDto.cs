using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class AddSubjectToClassDto
    {
        [Required(ErrorMessage = "Subject id can't be null")]
        public List<int> SubjectId { get; set; } = new List<int>();
    }
}
