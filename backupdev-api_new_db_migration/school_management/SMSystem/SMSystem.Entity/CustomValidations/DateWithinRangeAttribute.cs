using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class DateWithinRangeAttribute : ValidationAttribute
    {
        private readonly int _maxDaysInPast;
        private readonly int _maxDaysInFuture;

        public DateWithinRangeAttribute(int maxDaysInPast, int maxDaysInFuture)
        {
            _maxDaysInPast = maxDaysInPast;
            _maxDaysInFuture = maxDaysInFuture;
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return true;

            if (value is DateOnly dateOnly)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var minPastDate = today.AddDays(-_maxDaysInPast);
                var maxFutureDate = today.AddDays(_maxDaysInFuture);

                return dateOnly >= minPastDate && dateOnly <= maxFutureDate;
            }

            if (value is DateTime dateTime)
            {
                var today = DateTime.Today;
                var minPastDate = today.AddDays(-_maxDaysInPast);
                var maxFutureDate = today.AddDays(_maxDaysInFuture);

                return dateTime.Date >= minPastDate && dateTime.Date <= maxFutureDate;
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be within the last {_maxDaysInPast} days and no more than {_maxDaysInFuture} days in the future.";
        }
    }
}
