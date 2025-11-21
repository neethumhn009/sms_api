using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class PastDateWithinRangeAttribute : ValidationAttribute
    {
        private readonly int _maxDaysInPast;

        public PastDateWithinRangeAttribute(int maxDaysInPast)
        {
            _maxDaysInPast = maxDaysInPast;
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return true;

            if (value is DateOnly dateOnly)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var minPastDate = today.AddDays(-_maxDaysInPast);

                return dateOnly >= minPastDate && dateOnly <= today;
            }

            if (value is DateTime dateTime)
            {
                var today = DateTime.Today;
                var minPastDate = today.AddDays(-_maxDaysInPast);

                return dateTime.Date >= minPastDate && dateTime.Date <= today;
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be within the last {_maxDaysInPast} days and cannot be a future date.";
        }
    }
}
