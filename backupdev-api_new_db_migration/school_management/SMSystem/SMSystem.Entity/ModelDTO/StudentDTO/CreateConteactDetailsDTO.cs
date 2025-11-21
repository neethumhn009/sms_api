using SMSystem.Entity.CustomValidations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class CreateConteactDetailsDTO
    {
        [SpaceValidation]
        [Address]
        [NumberOnly]
        [DefaultValue("Apt. 202, Building 5")]
        public string? Address { get; set; } = null!;

        [SpaceValidation]
        [NumberOnly]
        [DefaultValue("City")]
        public string? City { get; set; } = null!;

        [SpaceValidation]
        [NumberOnly]
        [DefaultValue("State")]
        [RegularExpression(@"^[a-zA-Z0-9\s().,-\/\[\]]+$", ErrorMessage = "Enter a valid State.")]
        public string? State { get; set; } = null!;

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Pin code format. It should be 6 digits, e.g., 123456.")]
        [DefaultValue(123456)]
        public int PinCode { get; set; }

        [LandMarkValidation]
        public string? Landmark { get; set; }

        //[RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
        //    ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        //[DefaultValue("+1234567890")]
        //public string? Mobile { get; set; }
        
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("+1234567890")]
        public string? AlternativeMobile { get; set; } = string.Empty;
    }
}
