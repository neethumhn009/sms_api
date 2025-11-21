using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.GradeMarkDTO
{
    public class CreateGradeMarkDTO
    {
        [Required(ErrorMessage = "Grade Name is required")]
        [MinLength(1, ErrorMessage = "Grade Name must be at least 1 character long.")]
        [MaxLength(10, ErrorMessage = "Grade Name cannot exceed 10 characters.")]
        [RegularExpression(@"^([A-Z][\+\-]?|[A-Z][0-9]{1,2})$", ErrorMessage = "Grade Name must be a valid grade format (e.g., A, B+, C-, D, F, A1, B2, C12).")]
        public string GradeName { get; set; }

        [Required(ErrorMessage = "Percentage From is required")]
        [Range(0, 100, ErrorMessage = "Percentage From must be between 0 and 100")]
        public int PercentageFrom { get; set; }

        [Required(ErrorMessage = "Percentage Upto is required")]
        [Range(0, 100, ErrorMessage = "Percentage Upto must be between 0 and 100")]
        public int PercentageUpto { get; set; }

        [Required(ErrorMessage = "Grade Point is required")]
        [Range(0, 10, ErrorMessage = "Grade Point must be between 0 and 10")]
        public int? GradePoint { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\-_.,()]*$", ErrorMessage = "Description must contain at least one letter and cannot be only numbers or special characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "School Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "School Id must be greater than 0")]
        public int schoolId { get; set; }
    }
}
