using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.CustomValidations
{
    public class AddressAttribute : ValidationAttribute
    {
        // Ensures at least one letter is present in the address
        private static readonly Regex AddressRegex = new(@"^(?=.*[a-zA-Z])[a-zA-Z0-9\s,.\-()#':/]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public override bool IsValid(object value)
        {
            if (value is not string address || string.IsNullOrWhiteSpace(address))
            {
                return true; // Allow empty values if optional
            }

            return AddressRegex.IsMatch(address);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"Enter a valid address";
        }
    }
    
}
