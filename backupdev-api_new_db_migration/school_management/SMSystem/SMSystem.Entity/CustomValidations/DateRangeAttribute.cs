using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.CustomValidations
{
    public class DateRangeAttribute : ValidationAttribute
    {
        private readonly int _minYears; // Minimum years in the past
        private readonly int _maxYears; // Maximum years in the future

        public DateRangeAttribute(int minYears, int maxYears)
        {
            _minYears = minYears;
            _maxYears = maxYears;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly dateValue) // Ensure value is DateOnly type
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                DateOnly minDate = today.AddYears(-_minYears); // Minimum past date
                DateOnly maxDate = today.AddYears(_maxYears);  // Maximum future date

                if (dateValue < minDate || dateValue > maxDate)
                {
                    return new ValidationResult(ErrorMessage ??
                        $"Date must be between {minDate} and {maxDate}.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
