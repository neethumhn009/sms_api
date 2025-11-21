using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public MinimumAgeAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
            ErrorMessage = $"The user must be at least {_minimumAge} years old and cannot have today's date as their Date of Birth.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly dateOfBirth)
            {
                // Get today's date as DateOnly
                var today = DateOnly.FromDateTime(DateTime.Today);

                // Calculate the age based on the year difference
                var age = today.Year - dateOfBirth.Year;

                // Validate if the age is less than the minimum or if the date of birth is today's date
                if (age < _minimumAge || dateOfBirth == today)
                {
                    return new ValidationResult(ErrorMessage ?? $"The user must be at least {_minimumAge} years old and cannot have today's date as their Date of Birth.");
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid DateOfBirth.");
        }

    }
}
