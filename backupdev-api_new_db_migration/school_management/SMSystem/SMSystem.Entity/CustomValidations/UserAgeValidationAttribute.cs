
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class UserAgeValidationAttribute : ValidationAttribute
    {
        private readonly int _minAge;
        private readonly int _maxAge;

        public UserAgeValidationAttribute(int minAge, int maxAge)
        {
            _minAge = minAge;
            _maxAge = maxAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dob)
            {
                var today = DateTime.Today;
                var age = today.Year - dob.Year;
                if (dob > today.AddYears(-age)) age--;

                if (age < _minAge || age > _maxAge)
                {
                    return new ValidationResult(ErrorMessage ?? $"Age must be between {_minAge} and {_maxAge} years.");
                }
            }
            return ValidationResult.Success;
        }
    }
}