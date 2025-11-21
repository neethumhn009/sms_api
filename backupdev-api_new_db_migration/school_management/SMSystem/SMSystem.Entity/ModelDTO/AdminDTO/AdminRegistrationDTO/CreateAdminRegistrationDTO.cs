using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class CreateAdminRegistrationDTO
{
    


    [Required(ErrorMessage = "First Name is Required")]
    [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First Name must contain only letters")]
    [DefaultValue("Anatt")]
    public string FirstName { get; set; } = null!;

    [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Middle Name must contain only letters")]
    [DefaultValue("Maria")]
    public string? MiddleName { get; set; }

    [Required(ErrorMessage = "Last Name is Required")]
    [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last Name must contain only letters")]
    [DefaultValue("Joseph")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    [ValidEmail(ErrorMessage = "Invalid email address. Please provide a valid email format (e.g., email@example.com).")]
    [MaxLength(50, ErrorMessage = "Email cannot exceed 50 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [MinLength(7, ErrorMessage = "Password must be at least 7 characters long.")]
    [MaxLength(30, ErrorMessage = "Password cannot exceed 50 characters.")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Confirm Password is required.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
    [Display(Name = "Confirm Password")]
    public string? ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Mobile number is required.")]
    [StringLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters.")]
    [MinLength(10, ErrorMessage = "Mobile number must be at least 10 digits long.")]
    public string? Mobile { get; set; }

    [Required(ErrorMessage = "School ID is required.")]
    public string SchoolName { get; set; } = null!;
    public string SchoolAddress { get; set; } = null!;

}

public class ValidEmailAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var email = value as string;
        if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
        {
            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        return ValidationResult.Success;
    }

    private bool IsValidEmail(string email)
    {
        // Regular expression to validate the email format
        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailPattern);
    }
}
