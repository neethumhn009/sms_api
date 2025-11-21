using System;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.HolidayDTO
{
    public class UpdateHolidayRequest
    {
        [Required(ErrorMessage = "School Id is required")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Holiday Id is required")]
        [StringLength(200, ErrorMessage = "Holiday Id cannot exceed 200 characters")]
        public string HolidayId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Holiday name is required")]
        [StringLength(200, ErrorMessage = "Holiday name cannot exceed 200 characters")]
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\-_()&]*$", ErrorMessage = "Holiday name must contain at least one letter and can include letters, numbers, spaces, hyphens, underscores, parentheses, and ampersands")]
        public string HolidayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required")]
        // [StringLength(50, ErrorMessage = "Type cannot exceed 50 characters")]
        // [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\-_]*$", ErrorMessage = "Type must contain at least one letter and can include letters, numbers, spaces, hyphens, and underscores")]
        public HolidayType Type { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\.,!?\-()]*$", ErrorMessage = "Remarks must contain at least one letter and can include letters, numbers, spaces, and basic punctuation")]
        public string? Remarks { get; set; }
    }
}