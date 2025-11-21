using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class UpdateStaffDTO
    {
        [Required(ErrorMessage = "School Id can't be null")]
        public int SchoolId { get; set; }
        [Required]
        [StringLength(255)]
        [Display(Name = "Full Name")]
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        [Required]
        [StringLength(255)]
        public string LastName { get; set; } = null!;
        [Required]
        [StringLength(255)]
        public string JobType { get; set; } = null!;
        [Required]
        public DateOnly? DOB { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Required]
        public Gender Gender { get; set; }

        [Required(ErrorMessage ="Dat of join can't be null")]
        public DateOnly? DateOfJoin { get; set; }

        [Required]
        public int designationId { get; set; }
        [Required]
        [Phone]
        public string? Mobile { get; set; }
        public IFormFile? ProfileImage { get; set; }
        public IFormFile? Resume { get; set; }

        public MaritalStatus MaritalStatus { get; set; }
        public string? AlternateMobile { get; set; }
        
        public string? Address { get; set; }
        
        public string? City { get; set; }
        
        public string? State { get; set; }
        
        public string? Zipcode { get; set; }
        [Required(ErrorMessage = "Highest Qualification is Required")]
        [RegularExpression(@"^[a-zA-Z\s.'-]+$", ErrorMessage = "Enter a Valid Qualification.")]
        [StringLength(50, ErrorMessage = "Highest Qualification cannot be long input")]
        [DefaultValue("Ph.D")]
        public string? HighestQualification { get; set; }


    }
}

