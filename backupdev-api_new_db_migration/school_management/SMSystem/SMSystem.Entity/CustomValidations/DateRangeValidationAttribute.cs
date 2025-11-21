using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SMSystem.Entity.CustomValidations
{
    public class DateRangeValidationAttribute : ValidationAttribute
    {
        private readonly string _startDatePropertyName;

        public DateRangeValidationAttribute(string startDatePropertyName)
        {
            _startDatePropertyName = startDatePropertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success; // Let Required attribute handle null values
            }

            var endDate = (DateTime)value;

            // Get the start date property
            var startDateProperty = validationContext.ObjectType.GetProperty(_startDatePropertyName);
            if (startDateProperty == null)
            {
                return new ValidationResult($"Property '{_startDatePropertyName}' not found.");
            }

            var startDateValue = startDateProperty.GetValue(validationContext.ObjectInstance);
            if (startDateValue == null)
            {
                return ValidationResult.Success; // Cannot validate if start date is not set
            }

            var startDate = (DateTime)startDateValue;

            // Validate that end date is not before start date
            if (endDate < startDate)
            {
                return new ValidationResult(ErrorMessage ?? "End date cannot be before start date.");
            }

            // Validate that the date range is not more than 1 year
            if ((endDate - startDate).TotalDays > 365)
            {
                return new ValidationResult("Holiday period cannot exceed 1 year.");
            }

            return ValidationResult.Success;
        }
    }
}