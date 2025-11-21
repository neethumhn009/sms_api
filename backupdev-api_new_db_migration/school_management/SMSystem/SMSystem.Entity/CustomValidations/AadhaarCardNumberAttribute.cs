using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.CustomValidations
{
    public class AadhaarCardNumberAttribute : ValidationAttribute
    {
        private static readonly Regex AadhaarRegex = new Regex(@"^(?!([0-9])\1{11})\d{12}$");

        public override bool IsValid(object value)
        {
            // Allow null values if the field is not required
            if (value == null)
            {
                return true;
            }

            // Convert to string and apply regex check
            var aadhaarString = value.ToString();

            // Check if the value matches the Aadhaar format (12 digits, not all identical)
            return AadhaarRegex.IsMatch(aadhaarString);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be a valid 12-digit Number .";
        }
    }
}
