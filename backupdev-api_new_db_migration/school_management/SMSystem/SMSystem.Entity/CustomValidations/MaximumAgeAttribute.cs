using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.CustomValidations
{
    public class MaximumAgeAttribute: ValidationAttribute
    {
        private readonly int _maximumAge;

        public MaximumAgeAttribute(int maximumAge)
        {
            _maximumAge = maximumAge;
            ErrorMessage = $"The user cannot be older than {_maximumAge} years.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly dateOfBirth)
            {
                // Get today's date as DateOnly
                var today = DateOnly.FromDateTime(DateTime.Today);

                // Calculate the age based on the year difference
                var age = today.Year - dateOfBirth.Year;

                // Validate if the age exceeds the maximum limit
                if (age > _maximumAge)
                {
                    return new ValidationResult(ErrorMessage ?? $"The user cannot be older than {_maximumAge} years.");
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid DateOfBirth.");
        }
    }

}
