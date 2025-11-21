using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class RfidDigitLengthAttribute: ValidationAttribute
    {
        private readonly int _minDigits;
        private readonly int _maxDigits;

        public RfidDigitLengthAttribute(int minDigits, int maxDigits)
        {
            _minDigits = minDigits;
            _maxDigits = maxDigits;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(typeof(long) != value?.GetType())
            {
                return new ValidationResult(ErrorMessage ?? "Invalid RFID value type");
            }
            if (value == null)
                return ValidationResult.Success;

            var digitCount = value.ToString()!.Length;

            if (digitCount < _minDigits || digitCount > _maxDigits)
            {
                return new ValidationResult(ErrorMessage ?? $"RFID must have between {_minDigits} and {_maxDigits} digits");
            }

            return ValidationResult.Success;
        }
    }
}