using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class FutureDateWithinRangeAttribute : ValidationAttribute
    {
        private readonly int _maxDaysInFuture;

        public FutureDateWithinRangeAttribute(int maxDaysInFuture)
        {
            _maxDaysInFuture = maxDaysInFuture;
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return true; // Nulls are allowed; use [Required] if needed

            if (value is DateOnly dateOnly)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var maxFutureDate = today.AddDays(_maxDaysInFuture);

                // Allow today as a valid date
                return dateOnly >= today && dateOnly <= maxFutureDate;
            }

            if (value is DateTime dateTime)
            {
                var today = DateTime.Today;
                var maxFutureDate = today.AddDays(_maxDaysInFuture);

                // Allow today as a valid date
                return dateTime.Date >= today && dateTime.Date <= maxFutureDate;
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be a future date within {_maxDaysInFuture} days from today.";
        }
    }
}
