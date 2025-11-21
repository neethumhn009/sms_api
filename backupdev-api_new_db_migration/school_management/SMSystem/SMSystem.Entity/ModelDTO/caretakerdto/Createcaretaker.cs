using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.caretakerdto
{
    public class Createcaretaker
    {
        [Required]
        [RegularExpression(@"^[A-Za-z\d]+$", ErrorMessage = "Caretaker ID must contain only letters and numbers.")]
        [StringLength(5, MinimumLength = 1, ErrorMessage = "Caretaker ID must be between 1 and 5 characters.")] 
        public string? caretakerId { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First Name must contain only letters")]
        [StringLength(20, ErrorMessage = "Name cannot exceed 20 characters.")]
        [DefaultValue("Anatt")]
        public string Name { get; set; }
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Middle Name must contain only letters")]
        [StringLength(15, ErrorMessage = "MiddelName cannot exceed 15 characters.")]
        [DefaultValue("Maria")]
        public string? MiddelName { get; set; }
        [Required(ErrorMessage = "Last Name is Required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last Name must contain only letters")]
        [StringLength(15, ErrorMessage = "LastName cannot exceed 15 characters.")]
        [DefaultValue("Joseph")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [NoFutureDate]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [MinimumAge(20)]
        public DateOnly? dob { get; set; }
        [SpaceValidation]
        [Address]
        [NumberOnly]
        [InsufficientInput]
        [DefaultValue("Apt. 202, Building 5")]
        [StringLength(50, ErrorMessage = "Address cannot exceed 50 characters.")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Enter valid Gender")]
        public Gender Gender { get; set; }
        [RegularExpression(@"^[A-Za-z0-9]{5,20}$", ErrorMessage = "Vote ID number must be 5-20 characters long and contain only letters and digits.")] 
        public string? VoteIdNumber { get; set; }

        [Required(ErrorMessage = "Phone number can't be null")]
        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [RegularExpression(@"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$",
          ErrorMessage = "Phone number is not valid. Expected formats: (123) 456-7890, 123-456-7890, or +1234567890.")]
        [DefaultValue("1234567890")]
        public string? Contact { get; set; }

        public IFormFile? VoterIdCard { get; set; }
        public IFormFile? ProfileImageFile { get; set; }

        public int? busId { get; set; }
        [Required]
        public int SchoolId { get; set; }
        [Required]
        public int academicyearId { get; set; }
        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public UserStatus Status { get; set; }
    }

}
