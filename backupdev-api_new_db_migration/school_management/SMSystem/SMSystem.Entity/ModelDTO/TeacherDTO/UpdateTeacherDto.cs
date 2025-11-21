using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;
namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class UpdateTeacherDto
    {
        [Required(ErrorMessage = "School Details must present")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        public int School_id { get; set; }

        [Required(ErrorMessage = "First Name is Required")]
        [NameValidation]
        [StringLength(150, ErrorMessage = "First Name cannot be long input")]

        [DefaultValue("Anatt")]
        public string FirstName { get; set; } = null!;


        [NameValidation]
        [StringLength(150, ErrorMessage = "Middle Name cannot be long input")]
        [DefaultValue("Maria")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        [NameValidation]
        [StringLength(150, ErrorMessage = "Last Name cannot be long input")]

        [DefaultValue("Joseph")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Enter Phone Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [MinimumAge(20)]
        [MaximumAge(75)]
        public DateOnly dob { get; set; }
        public int? academicstageid { get; set; }

        [Required(ErrorMessage = "Subject's can't be null")]
        public List<int> SubjectId { get; set; }
        public int? departmentid { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Enter valid Gender")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "Date Of Join is Required")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate]
        [JoinAfterDOB(18, ErrorMessage = "Date of Joining must be at least 18 years after Date of Birth.")]
        public DateOnly DateofJoin { get; set; }

        //[Required(ErrorMessage = "Profile Image is Required")]
        public IFormFile? ProfileImage { get; set; }

        //[Required(ErrorMessage = "Resume is Required")]
        public IFormFile? ResumeFile { get; set; }


        [Required(ErrorMessage = "Job Type is Required")]
        public JobType? JobType { get; set; } = null!;

        [SkillAndInteresetValidation]
        public List<string>? Skills { get; set; }

        [SkillAndInteresetValidation]
        public List<string>? Interests { get; set; }

        [Required(ErrorMessage = "Highest Qualification is Required")]
        [RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Qualification.")]
        [StringLength(50, ErrorMessage = "Highest Qualification cannot be long input")]
        [DefaultValue("Ph.D")]
        public string? HighestQualification { get; set; }

        public IFormFile? QualificationCertificates { get; set; }

        [Required(ErrorMessage = "Maritial Status is Required")]
        public MaritalStatus MaritalStatus { get; set; }

        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? AlternativeMobile { get; set; } = string.Empty;

        [SpaceValidation]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Position must contain only letters")]
        [DefaultValue("")]
        public string? Position { get; set; } = null!;

        [SpaceValidation]
        [Address]
        [NumberOnly]
        [DefaultValue("Apt. 202, Building 5")]
        public string? Address { get; set; } = string.Empty;


        [SpaceValidation]
        [NumberOnly]
        [DefaultValue("State")]
        public string? State { get; set; } = string.Empty;


        [SpaceValidation]
        [NumberOnly]
        [DefaultValue("City")]
        public string? City { get; set; } = string.Empty;

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Pin code format. It should be 6 digits, e.g., 123456.")]
        [DefaultValue(123456)]
        public string? PinCode { get; set; }
    }
}
