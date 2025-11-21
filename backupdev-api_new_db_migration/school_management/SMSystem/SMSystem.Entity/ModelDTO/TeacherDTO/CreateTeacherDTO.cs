using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class CreateTeacherDTO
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

        [Required(ErrorMessage = "Phone number can't be null")]
        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
    ErrorMessage = "Phone number is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
        [DefaultValue("1234567890")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [MinimumAge(20)]
        [MaximumAge(75)]
        public DateOnly dob { get; set; }
           public int? AcademicstageId { get; set; }
        [NoFutureDate]
        [Required(ErrorMessage = "Subject's can't be null")]
        [SubjectValidation(ErrorMessage = "Enter a valid option")]
        public List<int> SubjectId { get; set; }
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "Password can't be null")]
        [SpaceValidation]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "password required minimum 8 characters")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Enter valid Gender")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "Date Of Join is Required")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [NoFutureDate]
        [DateOfJoinAfterDOB(18, ErrorMessage = "Date of Joining must be at least 18 years after Date of Birth.")]
        public DateOnly DateofJoin { get; set; }

        [Required(ErrorMessage = "Profile Image is Required")]
        public IFormFile ProfileImage { get; set; } = null!;

        [Required(ErrorMessage = "Job Type is Required")]
        public JobType? JobType { get; set; }

        [Required(ErrorMessage = "Resume is Required")]
        public IFormFile ResumeFile { get; set; } = null!;

        [Required(ErrorMessage = "Highest Qualification is Required")]
        [RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Qualification.")]
        [StringLength(50, ErrorMessage = "Highest Qualification cannot be long input")]
        [DefaultValue("Ph.D")]
        public string? HighestQualification { get; set; }

        [Required(ErrorMessage = "Qulification  Certificate required")]
        public IFormFile QualificationCertificates { get; set; }

        [Required(ErrorMessage = "Maritial Status is Required")]
        public MaritalStatus MaritalStatus { get; set; }

        //[Required]
        [SkillAndInteresetValidation]
        public List<string>? Skills { get; set; }

        //[Required]
        [SkillAndInteresetValidation]
        public List<string>? Interests { get; set; }

        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? AlternativeMobile { get; set; } = string.Empty;

        [SpaceValidation]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Position must contain only letters")]
        [DefaultValue("")]
        [InsufficientInput]
        public string? Position { get; set; } = null!;

        [SpaceValidation]
        [Address]
        [NumberOnly]
        [InsufficientInput]
        [DefaultValue("Apt. 202, Building 5")]
        public string? Address { get; set; } = string.Empty;

        [SpaceValidation]
        [NumberOnly]
        [InsufficientInput]
        [DefaultValue("State")]
        public string? State { get; set; } = string.Empty;

        [SpaceValidation]
        [NumberOnly]
        [InsufficientInput]
        [DefaultValue("City")]
        public string? City { get; set; } = string.Empty;

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Pin code format. It should be 6 digits, e.g., 123456.")]
        [DefaultValue(123456)]
        public string? PinCode { get; set; }

    }
    public class GenerateRollNumbersRequest
    {
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYearId { get; set; }

        public string SortOption { get; set; } = "alphabetical";
    }
    public class TeacherImportDTO
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Gender { get; set; }
        public DateOnly? DOB { get; set; }
        public DateOnly? Dateofjoin { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
        public string JobType { get; set; }
        public string Position { get; set; }
        public string Qualification { get; set; }
        public string MaritalStatus { get; set; }
        public string ProfileImage { get; set; }
        public string Resume { get; set; }
        public string QualificationCertificate { get; set; }
        public string Subject { get; set; }

        public List<WorkExperienceDTO> WorkExperiences { get; set; } = new();
        public List<string> Skills { get; set; } = new();
        public List<string> Interests { get; set; } = new();
    }

    public class WorkExperienceDTO
    {
        public string Institute { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Certificate { get; set; }
    }
    public class departmentTeacherDTO
    {
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }  // assuming Teacher has Name
        public string Email { get; set; }        // add whatever fields you need
    }


}