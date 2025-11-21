using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class CreateUserRequest
    {
        [Required]
        [Display(Name = "School Id")]
        public required int SchoolId { get; set; }
        public  string? EmployeeId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "First name must be between 1 and 50 characters")]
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
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(255, ErrorMessage = "Email address cannot exceed 255 characters")]
        [Display(Name = "Email Address")]
        public required string Email { get; set; }

        [Required]
        [Phone]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Phone number must be between 10 and 20 characters")]
        [RegularExpression(@"^[\+]?[1-9][\d\-\(\)]{9,19}$", ErrorMessage = "Please enter a valid phone number (no consecutive spaces or symbols)")]
        [Display(Name = "Phone Number")]
        public required string PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [UserAgeValidation(18, 90, ErrorMessage = "User must be at least 18 years old and not older than 90 years")]
        public required DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public required Gender Gender { get; set; }

        [Required(ErrorMessage = "At least one role must be assigned")]
        [MinLength(1, ErrorMessage = "At least one role must be assigned")]
        public required List<string> Roles { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Joining")]
        [DateOfJoiningValidation(ErrorMessage = "Date of joining cannot be in the future and cannot be more than 10 years ago")]
        public required DateTime DateOfJoining { get; set; }
        public int? DepartmentId { get; set; }

        // public string? SubDepartment { get; set; }

        public int DesignationId { get; set; }

        [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+(?: [a-zA-Z0-9]+)*$", ErrorMessage = "Job title can only contain letters, numbers, and single spaces between words")]
        public string? JobTitle { get; set; }

        [GuidValidation(ErrorMessage = "Reporting manager must be a valid GUID string")]
        public string? ReportingManager { get; set; }

        [StringLength(200, ErrorMessage = "Work location cannot exceed 200 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+(?: [a-zA-Z0-9]+)*$", ErrorMessage = "Work location can only contain letters, numbers, and single spaces between words")]
        public string? WorkLocation { get; set; }

        public JobType? EmployeeType { get; set; }

        // [StringLength(50, ErrorMessage = "Company type cannot exceed 50 characters")]
        // [RegularExpression(@"^[a-zA-Z]+(?: [a-zA-Z]+)*$", ErrorMessage = "Company type can only contain letters and single spaces between words")]
        public CompanyType? CompanyType { get; set; }

        [Range(0, 365)]
        public int? ProbationPeriodInDays { get; set; }
    }

    // Add this to your CustomValidations folder
    public class GuidValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string guidStr && !string.IsNullOrWhiteSpace(guidStr))
            {
                if (!Guid.TryParse(guidStr, out _))
                {
                    return new ValidationResult(ErrorMessage ?? "Value must be a valid GUID.");
                }
            }
            return ValidationResult.Success;
        }
    }

    // Add this custom validation attribute in your CustomValidations folder
    public class DateOfJoiningValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dateOfJoining)
            {
                var today = DateTime.Today;
                var tenYearsAgo = today.AddYears(-90);

                if (dateOfJoining > today)
                {
                    return new ValidationResult("Date of joining cannot be in the future.");
                }
                if (dateOfJoining < tenYearsAgo)
                {
                    return new ValidationResult("Date of joining cannot be more than 10 years ago.");
                }
            }
            return ValidationResult.Success;
        }
    }


}