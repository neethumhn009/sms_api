using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class CreateParentDTO
    {

        //[Required]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "First Name must contain only letters and spaces")]
        [StringLength(100, ErrorMessage = "First Name cannot be long input")]
        [DefaultValue("FirstName")]
        public  string? FirstName { get; set; }
        //[Required]
        //[RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "First Name must contain only letters and spaces")]
        //[StringLength(100, ErrorMessage = "Last Name cannot be long input")]
        //[DefaultValue("LastName")]
        public  string? LastName { get; set; }

        //[Required(ErrorMessage = "Phone number can't be null")]
    //    [Phone(ErrorMessage = "Enter a valid Phone Number")]
    //    [RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
    //ErrorMessage = "Phone number is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
       
    //    [DefaultValue("1234567890")]
        public  string? PhoneNumber { get; set; }

        //[Required(ErrorMessage = "Email is Required")]
        //[EmailAddress(ErrorMessage = "Invalid email format")]
        //[RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public  string? Email { get; set; }

        //[Required]
        public string? Password { get; set; }

        //[Required(ErrorMessage = "Qualification is Required")]
        //[RegularExpression(@"^[\p{L}\p{M}\d\s.'-]+$", ErrorMessage = "Enter a valid qualification.")]
        //[StringLength(50, ErrorMessage = "Qualification cannot be long input")]
        //[DefaultValue("Ph.D")]
        public  string? Qualification { get; set; }

        //[Required(ErrorMessage = "Profession is Required")]
        //[RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Profession.")]
        //[StringLength(50, ErrorMessage = "Profession cannot be long input")]
        //[DefaultValue("")]
        public  string? Profession { get; set; }

        //[Required]
        //[JsonConverter(typeof(JsonStringEnumConverter))]
        public RelationShip Relationship { get; set; }

        //public IFormFile? ProfileImage { get; set; }
        //[Required]
        //public int StudentId { get; set; }

        //[Required]
        public bool isParentAlreadyExists { get; set; }

        //[Required]
        public bool? isParentLoginRequired { get; set; }

        //[AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]
        public string? adharcard { get; set; }
        //[RegularExpression(@"^(\d+|[A-Za-z\s]+)$", ErrorMessage = "Annual income must be a number or words only")]
        //[StringLength(100, ErrorMessage = "Annual income cannot be too long")]
        public string? annualincome { get; set; }
    }
    public class CreateGuardianDTO : CreateParentDTO
    {
        public GuardianType? GuardianType { get; set; }
        public string? Relation { get; set; } = null!; // 👈 Only for Guardian
    }
}
