using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class CreateGradebookDTO
    {
        [Required(ErrorMessage = "Enter Certificate Name")]
        [DisplayName("Enter Certificate Name")]
        public required string CertificateName { get; set; }
        [Required(ErrorMessage = "Enter Exam Id")]
        [DisplayName("Enter Exam Id")]
        public int ExamId { get; set; }
        [Required(ErrorMessage = "Enter School Id")]
        [DisplayName("Enter School Id")]
        public int SchoolId { get; set; }
        public string? ExamCenter { get; set; }
        public string? BodyText { get; set; }
        public string? FooterText { get; set; }
        [Required(ErrorMessage = "Enter Printing Date")]
        [DataType(DataType.Date)]
        [DisplayName("Enter Printing Date")]
        [DateRangeAttribute(1,1)]
        public DateOnly PrintingDate { get; set; }
        [Required(ErrorMessage = "Enter Result Date")]
        [DataType(DataType.Date)]
        [DisplayName("Enter Result Date")]
        [DateRangeAttribute(1, 1)]
        public DateOnly ResultDate { get; set; }
        public IFormFile? BackgroundImage { get; set; }
    }
}
