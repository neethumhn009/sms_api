using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class SpaceValidation: ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string name)
            {
                // Check for leading, trailing, and interspersed spaces
                // Split by space and check if any parts are empty
                if (name.Split(' ').Any(part => string.IsNullOrWhiteSpace(part)))
                {
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} cannot contain leading, trailing, or interspersed spaces.");
                }
            }

            return ValidationResult.Success;
        }

      
    }
}
