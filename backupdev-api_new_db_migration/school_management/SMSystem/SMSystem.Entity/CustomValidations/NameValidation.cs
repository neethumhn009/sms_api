using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.CustomValidations;

public class NameValidation : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // If value is null or empty, return success without validation
        if (value is null || string.IsNullOrEmpty(value.ToString()))
        {
            return ValidationResult.Success;
        }

        if (value is string name)
        {
            name = name.Trim(); // Trim whitespace to prevent bypassing validation

            if (string.IsNullOrEmpty(name)) // Disallow only spaces
            {
                return new ValidationResult("Name cannot contain only spaces.");
            }
            if (name.Any(char.IsDigit)) // Disallow any numbers
            {
                return new ValidationResult("Name cannot contain numbers.");
            }
            if (name.Length > 2 && name.Distinct().Count() == 1)
            {
                return new ValidationResult("Name cannot be a repeated character.");
            }
            if (name.All(ch => !char.IsLetterOrDigit(ch) && !char.IsWhiteSpace(ch)))
            {
                return new ValidationResult("Name cannot be only symbols.");
            }
            if (Regex.IsMatch(name, @"\s{2,}")) // Checks for multiple consecutive spaces
            {
                return new ValidationResult("Name cannot contain long white spaces.");
            }
            if (!char.IsLetterOrDigit(name.Last())) // Prevents symbols at the end
            {
                return new ValidationResult("Name cannot end with a symbol.");
            }
        }
        else
        {
            return new ValidationResult("Invalid name format.");
        }

        return ValidationResult.Success;
    }
}
