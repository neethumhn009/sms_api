using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class CreateClassDTO
    {
        [Required(ErrorMessage = "School Id can't be null")]
        public int schoolId { get; set; }
        
        [Required(ErrorMessage = "Class Name can't be null")]
        [RegularExpression(@"^(1[0-2]|[1-9])$", ErrorMessage = "Class Name must be an integer between 1 and 12")]
        public string Name { get; set; }
    }
}
