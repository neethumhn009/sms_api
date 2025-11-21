using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AllocateTeacherDTO
{
    public class AllocateTeacherPOSTDto
    {
        [Required(ErrorMessage = "Teacher Details Can't be null")]
        public required string TeacherId { get; set; }
        [Required(ErrorMessage = "Class Details Can't be null")]
        public int ClassId { get; set; }
        [Required(ErrorMessage = "Division Details Can't be null")]
        public int DivisionId { get; set; }
        [Required(ErrorMessage = "Subject Details Can't be null")]
        public int SubjectId { get; set; }
        [Required(ErrorMessage = "Academic Year Can't be null")]
        public int AcademicYearId { get; set; }

        public int? RequiredPeriodsPerWeek { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsUnpaid { get; set; }
    }
}
