using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SchoolDTO
{
    public class CreateSchoolDto
    {

        [Required(ErrorMessage = "School Name is required")]
        [StringLength(255, ErrorMessage = "School Name can't exceed 255 characters")]
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z ]+$",
        ErrorMessage = "School Name must contain only letters and spaces.")]
        public string? SchoolName { get; set; }
        [Required(ErrorMessage = "Email can't be null")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]

        public string? Email { get; set; }
        [Required(ErrorMessage = "Phone Number can't be null")]
        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("+1234567890")]
        public string? PhoneNumber { get; set; }


        //[Required(ErrorMessage = "Enter a valid Admission Prefix")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Admission Prefix must contain only alphabets")]
        public string? AdmissionNumberPrefix { get; set; }

        //[Required(ErrorMessage = "Enter a valid Admission Starting Number")]
        public long AdmissionStartingNumber { get; set; }

        [Required(ErrorMessage = "Enter a valid Geo method")]
        public string? GeoMethod { get; set; }

        [Required(ErrorMessage = "Enter a valid Latitude")]
        [Precision(9, 6)]
        public decimal? Latitude { get; set; }

        [Required(ErrorMessage = "Enter a valid Longitude")]
        [Precision(9, 6)]
        public decimal? Longitude { get; set; }
        [Required(ErrorMessage = "Enter a country")]
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z ]+$",
    ErrorMessage = "Country must contain only letters and spaces.")]
        public string? country { get; set; }
        [Required(ErrorMessage = "Enter a city")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "City must contain only letters and spaces.")]
        public string? City { get; set; }
        [Required(ErrorMessage = "Enter a state")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "State must contain only letters and spaces.")]
        public string? State { get; set; }
        [Required(ErrorMessage = "Enter a valid address")]
        [StringLength(500, ErrorMessage = "Address can't exceed 500 characters")]
        [RegularExpression(@"^[A-Za-z][A-Za-z0-9\s,.\-\/]*$",
     ErrorMessage = "Address must start with a letter and may include letters, numbers, spaces, commas, dots, hyphens, and slashes.")]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Enter a valid pincode")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid Pin code format. It should be 6 digits, e.g., 123456.")]
        public string? PinCode { get; set; }
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Weekends must contain only letters and spaces.")]
        public string? Weekends { get; set; }
        //public bool OffLinePayments { get; set; }
        //public bool OnlineExam { get; set; }
        //public bool FeeCarryForward { get; set; }
        //[NotMapped]
        public IFormFile? LogoFile { get; set; }
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Student Prefix must contain only alphabets")]
        public string? StudentPrefix { get; set; }
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Teacher Prefix must contain only alphabets")]
        public string? TeacherPrefix { get; set; }
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Staff Prefix must contain only alphabets")]
        public string? StaffPrefix { get; set; }
        [Range(1, 10, ErrorMessage = "Number of digits must be between 1 and 10")]
        public int NumberOfDigit { get; set; }
        [RegularExpression(@"^\d+$", ErrorMessage = "Student starting number must contain only digits")]
        public string? StudentStartingNumber { get; set; }
        [RegularExpression(@"^\d+$", ErrorMessage = "Teacher starting number must contain only digits")]
        public string? TeacherStartingNumber { get; set; }
        [RegularExpression(@"^\d+$", ErrorMessage = "Staff starting number must contain only digits")]
        public string? StaffStartingNumber { get; set; }
        [Required(ErrorMessage = "Schooltype is required.")]
        [EnumDataType(typeof(schooltype), ErrorMessage = "Enter valid Schooltype")]
        public schooltype? schooltype { get; set; }
        [Required(ErrorMessage = "  lowestgradeoffered is required.")]
        [EnumDataType(typeof(lowestgradeoffered), ErrorMessage = "Enter valid lowestgradeoffered")]
        public lowestgradeoffered? lowestgradeoffered { get; set; }
        [Required(ErrorMessage = "  highesttgradeoffered is required.")]
        [EnumDataType(typeof(highestgradeoffered), ErrorMessage = "Enter valid highestgradeoffered")]
        public highestgradeoffered? highestgradeoffered { get; set; }
        [Required(ErrorMessage = "  curriculum is required.")]
        [EnumDataType(typeof(curriculum), ErrorMessage = "Enter valid curriculum")]
        public curriculum? curriculum { get; set; }
        [Required(ErrorMessage = "Enter the PrincipalName")]
        [StringLength(50, ErrorMessage = "Principal Name cannot be long characters.")]
        // [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First Name can only contain letters and spaces.")]
        [NameValidation]
        [DefaultValue("Anatt")]
        public string? principalname { get; set; }
        [Required(ErrorMessage = "PrincipalLast Name is Required")]
        // [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last Name must contain only letters")]
        [StringLength(50, ErrorMessage = "Last Name cannot be long characters.")]
        [NameValidation]
        [DefaultValue("Joseph")]
        public string? principallastname { get; set; }
        [Required(ErrorMessage = "Enter the PrincipalEmail")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
    ErrorMessage = "Please enter a valid PrincipalEmail.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]


        public string? principalEmail { get; set; }
        [Required(ErrorMessage = "Enter the Principalphone")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
            ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("+1234567890")]
        public string? principalphone { get; set; }
        [RegularExpression(@"^(https?:\/\/)?(www\.)?[a-zA-Z0-9-]+\.[a-zA-Z]{2,}(\.[a-zA-Z]{2,})?([\/\w\.-]*)*\/?$",
    ErrorMessage = "Please enter a valid website URL (e.g., www.school.com or https://school.com)")]
        public string? schoolwebsite { get; set; }

        [ValidYear(ErrorMessage = "School Founded year must be a valid year")]
        public string? schoolfound { get; set; }
        [Required(ErrorMessage = "Enter studentcapacity")]
        [RegularExpression("^(?:[1-9][0-9]{0,4}|100000)$", ErrorMessage = "studentcapacity must be a number between 1 and 100000")]

        public string? studentcapacity { get; set; }
        [Required(ErrorMessage = "Enter Numberofteachers")]
        [RegularExpression("^(?:[1-9][0-9]{0,4}|100000)$", ErrorMessage = "NumberofTeachers must be a number between 1 and 100000")]
        public string? Numberofteachers { get; set; }
        [Required(ErrorMessage = "Enter CurrentEnrollment")]
        public string? currentenrollment { get; set; }


    }
    public class ValidYearAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success!;

            if (int.TryParse(value.ToString(), out int year))
            {
                int currentYear = DateTime.Now.Year;

                if (year >= 1800 && year <= currentYear)
                    return ValidationResult.Success!;
            }

            return new ValidationResult(ErrorMessage ?? "Invalid year.");
        }
    }

}
