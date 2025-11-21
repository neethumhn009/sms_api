using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class StaffWorkexperienceDto
    {
        [Required(ErrorMessage = "Institute name is required.")]
        public string Institute { get; set; } = null!;

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate]
        [NolongpastDate(1980, ErrorMessage = "Work experience date cannot be earlier than 1980.")]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate] // Custom validation attribute to ensure no future dates
        [NolongpastDate(1980, ErrorMessage = "Work experience date cannot be earlier than 1980.")]
        public DateOnly EndDate { get; set; }

        // [Required(ErrorMessage = "Experience document content is required.")]
        // public string ExperienceDocumentString { get; set; } = null!;
        [Required]
        public IFormFile Document { get; set; }

    }
}
