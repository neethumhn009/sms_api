using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class InsufficientInputAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string routeName && routeName.Length < 3)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} have Insufficient Input.");
            }

            return ValidationResult.Success;
        }
    }
}
