using System;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.HolidayDTO
{
    public class CreateHolidayRequest
    {
        [Required(ErrorMessage = "School Id is required")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Holiday Id is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Holiday Id must be between 1 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9][a-zA-Z0-9_-]*$", ErrorMessage = "Holiday Id can contain letters, numbers, hyphens, and underscores. Must start with a letter or number.")]
        [Display(Name = "Holiday ID")]
        public string HolidayId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Holiday name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Holiday name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z]+(?:[\s-][a-zA-Z]+)*$", ErrorMessage = "Holiday name can only contain letters, spaces, and hyphens")]
        [Display(Name = "Holiday Name")]
        public string HolidayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required")]
        // [StringLength(30, MinimumLength = 2, ErrorMessage = "Type must be between 2 and 30 characters")]
        // [RegularExpression(@"^[a-zA-Z]+(?:[\s-][a-zA-Z]+)*$", ErrorMessage = "Type can only contain letters, spaces, and hyphens")]
        [Display(Name = "Holiday Type")]
        public HolidayType Type { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        [DateRangeValidation("StartDate", ErrorMessage = "End date must be on or after start date and within 1 year")]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s\.,!?\-()]*$", ErrorMessage = "Remarks can only contain letters, numbers, spaces, and basic punctuation")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }
    }
}