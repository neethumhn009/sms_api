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
    public class UpdateStaffWorkexperienceDto
    {
        [Required(ErrorMessage = "Institute name is required.")]
        public string Institute { get; set; } = null!;

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate] // Custom validation attribute to ensure no future dates
        public DateOnly EndDate { get; set; }
        public IFormFile? Document { get; set; }
    }
}
