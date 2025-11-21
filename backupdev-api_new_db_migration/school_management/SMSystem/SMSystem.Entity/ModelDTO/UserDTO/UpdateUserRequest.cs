using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class UpdateUserRequest
    {
        [Required]
        public required Guid Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "First name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z]+(?: [a-zA-Z]+)*$", ErrorMessage = "First name can only contain letters and single spaces between words")]
        [Display(Name = "First Name")]
        public required string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Middle name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z]*(?: [a-zA-Z]+)*$", ErrorMessage = "Middle name can only contain letters and single spaces between words")]
        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Last name must be between 1 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z]+(?: [a-zA-Z]+)*$", ErrorMessage = "Last name can only contain letters and single spaces between words")]
        [Display(Name = "Last Name")]
        public required string LastName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [UserAgeValidation(18, 90, ErrorMessage = "User must be at least 18 years old and not older than 90 years")]
        public required DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public required Gender Gender { get; set; }

        [StringLength(10, ErrorMessage = "Blood group cannot exceed 10 characters")]
        [RegularExpression(@"^(A|B|AB|O)[+-]?$", ErrorMessage = "Please enter a valid blood group (A, B, AB, O with optional + or -)")]
        [Display(Name = "Blood Group")]
        public string? BloodGroup { get; set; }

        [Display(Name = "Marital Status")]
        public MaritalStatus? MaritalStatus { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(255, ErrorMessage = "Official email address cannot exceed 255 characters")]
        [Display(Name = "Official Email ID")]
        public required string OfficialEmail { get; set; }

        // [EmailAddress(ErrorMessage = "Please enter a valid personal email address")]
        // [StringLength(255, ErrorMessage = "Personal email address cannot exceed 255 characters")]
        // [Display(Name = "Personal Email ID")]
        // public string? PersonalEmail { get; set; }

        [Required]
        [Phone]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Phone number must be between 10 and 20 characters")]
        [RegularExpression(@"^[\+]?[1-9][\d\-\(\)]{9,19}$", ErrorMessage = "Please enter a valid phone number (no consecutive spaces or symbols)")]
        [Display(Name = "Phone Number")]
        public required string PhoneNumber { get; set; }

        [Phone]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Alternate phone number must be between 10 and 20 characters")]
        [RegularExpression(@"^[\+]?[1-9][\d\-\(\)]{9,19}$", ErrorMessage = "Please enter a valid alternate phone number (no consecutive spaces or symbols)")]
        [Display(Name = "Alternate Phone Number")]
        public string? AlternatePhoneNumber { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Current address must be between 10 and 500 characters")]
        [Display(Name = "Current Address")]
        public required string CurrentAddress { get; set; }

        [StringLength(500, MinimumLength = 10, ErrorMessage = "Permanent address must be between 10 and 500 characters")]
        [Display(Name = "Permanent Address")]
        public string? PermanentAddress { get; set; }

        [StringLength(50, ErrorMessage = "House type cannot exceed 50 characters")]
        [Display(Name = "House Type")]
        public string? HouseType { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Staying at Current Residence Since")]
        [NoFutureDate]
        [NolongpastDate(1800)]

        public DateTime? StayingAtCurrentResidenceSince { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Living in Current City Since")]
        [NoFutureDate]
        [NolongpastDate(1800)]
        public DateTime? LivingInCurrentCitySince { get; set; }

        [SingleFileOnly(ErrorMessage = "Only one profile image file is allowed. Please select a single image file.")]
        [Display(Name = "Profile Image")]
        public IFormFile? ProfileImageFile { get; set; }
        [Range(0, 50, ErrorMessage = "Work experience must be between 0 and 50 years")]
        public int? Workexperience { get; set; }
        // public List<string>? Roles { get; set; }
    }
}