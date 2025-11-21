using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using System.ComponentModel.DataAnnotations;


namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class TeacherWorkexperienceDto
    {
        [Required(ErrorMessage = "Institute name is required.")]
        public string Institute { get; set; } = null!;

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate]

        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate] // Custom validation attribute to ensure no future dates

        public DateOnly EndDate { get; set; }

        // [Required(ErrorMessage = "Experience document content is required.")]
        // public string ExperienceDocumentString { get; set; } = null!;
        [Required]
        public IFormFile Document { get; set; }


    }

}
