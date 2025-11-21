using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ClassDTO
{
    public class AssignTeacherToClass
    {
        [Required(ErrorMessage = "Class Details can't be null")]
        public required int ClassId { get; set; }

        [Required(ErrorMessage = "Division Details can't be null")]
        public required int DivisionId { get; set; }
        
        [Required(ErrorMessage = "Teacher Details can't be null")]
        public required string TeacherId { get; set; }

    }
}
