using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class UpdateParentDTO
    {


        [Required]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First Name must contain only letters")]
        [InsufficientInput]
        [StringLength(100, ErrorMessage = "First Name cannot be long input")]
        [DefaultValue("FirstName")]
        public required string FirstName { get; set; }

        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last Name must contain only letters")]
        [StringLength(100, ErrorMessage = "Middle Name cannot be long input")]
        public string? MiddleName { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last Name must contain only letters")]
       
        [StringLength(100, ErrorMessage = "Last Name cannot be long input")]
        [DefaultValue("LastName")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Phone number can't be null")]
        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public required string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public required string Email { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RelationShip Relationship { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [MinimumAge(18)]
        public DateOnly DOB { get; set; }

        [SpaceValidation]
        [Address]
        [NumberOnly]
        [InsufficientInput]
        [DefaultValue("Apt. 202, Building 5")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Qualification is Required")]
        [RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Qualification.")]
        [StringLength(50, ErrorMessage = "Qualification cannot be long input")]
        [DefaultValue("Ph.D")]
        public required string Qualification { get; set; }

        [Required(ErrorMessage = "Profession is Required")]
        [RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Profession.")]
        [StringLength(50, ErrorMessage = "Profession cannot be long input")]
        [DefaultValue("")]
        public required string Profession { get; set; }

        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? AlternatePhoneNumber { get; set; }

        [SpaceValidation]
        [NumberOnly]
        [DefaultValue("State")]
        public string? State { get; set; }

        [SpaceValidation]
        [NumberOnly]
        [DefaultValue("City")]
        public string? City { get; set; }

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Pin code format. It should be 6 digits, e.g., 123456.")]
        [DefaultValue(123456)]
        public string? PinCode { get; set; }

        public IFormFile? ProfileImage { get; set; }
        public bool? isParentLoginRequired { get; set; }
    }
}
