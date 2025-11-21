using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using SMSystem.Entity.CustomValidations;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class CreateStaffDTO
    {
        [Required(ErrorMessage = "School Id can't be null")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First Name must contain only letters")]
        [StringLength(40, ErrorMessage = "Name cannot exceed 40 characters.")]
        [DefaultValue("Anatt")]
        public string FirstName { get; set; } = null!;

        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Middle Name must contain only letters")]
        [StringLength(15, ErrorMessage = "MiddelName cannot exceed 15 characters.")]
        [DefaultValue("Maria")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last Name must contain only letters")]
        [StringLength(15, ErrorMessage = "LastName cannot exceed 15 characters.")]
        [DefaultValue("Joseph")]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string JobType { get; set; } = null!;


        [Required(ErrorMessage = "Date of Birth is required.")]
        [NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [MinimumAge(20)]
       
        [MaximumAge(75)]
        public DateOnly? DOB { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public string Email { get; set; } = string.Empty;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Required]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Date of join can't be null")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate]
        [DateOfJoinAfterDOB(18, ErrorMessage = "Date of Joining must be at least 18 years after Date of Birth.")]
        public DateOnly DateOfJoin { get; set; }

        [Required(ErrorMessage = "Phone number can't be null")]
        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]

        public string? Mobile { get; set; }

        public IFormFile? ProfileImage { get; set; }
        [Required]
        public IFormFile Resume { get; set; }
        public MaritalStatus MaritalStatus { get; set; }



        [Required]
        public int designationId { get; set; }
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
           ErrorMessage = "AlternateMobile is not invalid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]

        public string? AlternateMobile { get; set; }
        
        public string? Address { get; set; } = string.Empty;
        
        public string? City { get; set; } = string.Empty;
       
        public string? State { get; set; } = string.Empty;
        
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Pin code format. It should be 6 digits, e.g., 123456.")]
        [DefaultValue(123456)]
        public string? Zipcode { get; set; }

        [Required(ErrorMessage = "Highest Qualification is Required")]
        [RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Qualification.")]
        [StringLength(50, ErrorMessage = "Highest Qualification cannot be long input")]
        [DefaultValue("Ph.D")]
        public string? HighestQualification { get; set; }


    }
}

