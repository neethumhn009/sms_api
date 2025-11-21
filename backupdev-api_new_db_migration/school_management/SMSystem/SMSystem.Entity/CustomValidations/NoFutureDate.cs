using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class NoFutureDate : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dateTimeValue)
            {
                // Compare DateTime (ignoring time part)
                if (dateTimeValue.Date > DateTime.Today.Date)
                {
                    return new ValidationResult("The date cannot be in the future");
                }
            }
            else if (value is DateOnly dateOnlyValue)
            {
                // Compare DateOnly directly
                if (dateOnlyValue > DateOnly.FromDateTime(DateTime.Today))
                {
                    return new ValidationResult("The date cannot be in the future");
                }
            }

            return ValidationResult.Success;
        }

    }

}
