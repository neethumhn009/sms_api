using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;


namespace SMSystem.Entity.ModelDTO.DriverManagementDTO
{
    public class CreateDriverManagementDTO
    {

        [Required(ErrorMessage = "School Details can't be nll ")]
        public required int SchoolId { get; set; }

        [Required(ErrorMessage = "Driver Code can't be null")]
        public string DriverCode { get; set; }

        [Required(ErrorMessage = "First Name is Required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First Name must contain only letters")]
        [DefaultValue("Anatt")]
        public string FirstName { get; set; } = null!;
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Middel Name must contain only letters")]
        [DefaultValue("Maria")]
        public string? MiddelName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Las Name must contain only letters")]
        [DefaultValue("Joseph")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Enter valid Gender")]
        public Gender Gender { get; set; }
        public int? busId { get; set; }

        [Required(ErrorMessage = "License Number required")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "License Number must be between 5 and 20 characters.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*[0-9])[a-zA-Z0-9]{5,20}$", ErrorMessage = "License Number must be between 5 and 20 characters, contain both letters and numbers, and can only include these characters.")]
        [DefaultValue("1000")]
        public required string LicenseNumber { get; set; }

        [Required(ErrorMessage = "License Expire Date is required.")]
        [NoPastDate(ErrorMessage = "License Expire Date cannot be in the past.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public required DateOnly LicenseExpireDate { get; set; }



        [Range(0, 50.99, ErrorMessage = "Experience must be between 0.00 and 50.99 years.")]
        [DefaultValue(0.0)]
        public decimal? Experience { get; set; }



        [Required(ErrorMessage = "Mobile Number required")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? Mobile { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [NoFutureDate]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [MinimumAge(20)]
        public DateOnly DateOfBirth { get; set; }

        public IFormFile? ProfileImageFile { get; set; }

        public IFormFile? licenseDocuments { get; set; }
        public IFormFile? IdCard { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public UserStatus Status { get; set; }
        //Contact Details


        //[SpaceValidation]
        //[Address]
        //[NumberOnly]
        //[InsufficientInput]
        [DefaultValue("Apt. 202, Building 5")]
        public string? Address { get; set; } = string.Empty;




    }
    public class BusDelayRequest
    {
        public string DriverId { get; set; }
        public int BusId { get; set; }
        public string Reason { get; set; }
        public string? AdditionalReason { get; set; }
    }
}
