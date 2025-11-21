using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class FutureDateOnlyAttribute: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var maxDate = today.AddYears(5);

                if (date < today)
                {
                    return new ValidationResult("The date cannot be in the past.");
                }
                if (date > maxDate)
                {
                    return new ValidationResult("The date cannot be too future.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
