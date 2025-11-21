using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.CustomValidations
{
    public class NumberOnlyAttribute : ValidationAttribute
    {
        private static readonly Regex NumberOnlyRegex = new Regex(@"^\d+$"); // Regex to ensure only digits

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string current)
            {
                current = current.Trim(); // Trim leading and trailing spaces

                // Check if the value is empty or consists only of spaces
                if (string.IsNullOrWhiteSpace(current))
                {
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} cannot be empty or consist of only white spaces.");
                }

                // Check if the value contains only numbers
                if (NumberOnlyRegex.IsMatch(current))
                {
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} cannot contain only numbers.");
                }

                // Check if the string is all zeros or consists of the same repeating digit
                if (IsAllSameDigits(current))
                {
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} cannot be all zeros or consist of the same repeating digit.");
                }
            }

            return ValidationResult.Success;
        }

        // Method to check if all digits are the same
        private bool IsAllSameDigits(string current)
        {
            return current.All(c => c == current[0]); // Check if all characters are the same as the first character
        }
    }

}
