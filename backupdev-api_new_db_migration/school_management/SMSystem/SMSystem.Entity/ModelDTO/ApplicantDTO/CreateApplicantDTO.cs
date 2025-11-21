using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ApplicantDTO
{
    public class CreateApplicantDTO
    {
        [Required]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "First Name is Required")]
        [StringLength(255)]
        public string FirstName { get; set; } = null!;

        [StringLength(255)]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        [StringLength(255)]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Date of birth is required.")]
        public DateOnly DOB { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        //public int? RollNo { get; set; }

        public DateTime? AdmissionDate { get; set; }

        [AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]
        public long? AadhaarCardNumber { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        public int? PinCode { get; set; }

        [Phone]
        public string? Mobile { get; set; }

        public string? AlternateMobile { get; set; }

        public string? BloodType { get; set; }

        // Files (FromForm)
        public IFormFile? ImmunizationCard { get; set; }
        public IFormFile? PassportSizePhoto { get; set; }
        public IFormFile? TransferCertificate { get; set; }
        public IFormFile? BirthCertificate { get; set; }
        public IFormFile? Marklist { get; set; }
        public IFormFile? MotherAadhaar { get; set; }
        public IFormFile? FatherAadhaar { get; set; }
        public string? TransferCertificateNumber { get; set; } = "N/A";
        public string? TransferCertificateDate { get; set; } = "N/A";
        public string? PermanentAddressLine { get; set; } = "N/A";
        public string? PermanentCity { get; set; } = "N/A";
        public string? PermanentDistrict { get; set; } = "N/A";
        public string? Permanentstate { get; set; } = "N/A";
        public string? PermanentPincode { get; set; } = "N/A";

        public bool? IsSameAsPermanent { get; set; }
        public string? PresentAddressLine { get; set; } = "N/A";
        public string? PresentCity { get; set; } = "N/A";
        public string? PresentDistrict { get; set; } = "N/A";

        public string? PresentState { get; set; } = "N/A";
        public string? PresentPincode { get; set; } = "N/A";

        // Parents
        public string? FatherName { get; set; } = "N/A";
        public string? FatherQualification { get; set; } = "N/A";
        public string? FatherOccupation { get; set; } = "N/A";
        public string? FatherDesignation { get; set; } = "N/A";
        public string? FatherOrganization { get; set; } = "N/A";
        public decimal? FatherAnnualIncome { get; set; }
        public string? FatherMobileNumber { get; set; } = "N/A";
        public string? FatherEmailAddress { get; set; } = "N/A";
        public string? MotherName { get; set; } = "N/A";
        public string? FatherAadhaarNumber { get; set; }
        public string? MotherAadhaarNumber { get; set; }
        public string? MotherQualification { get; set; } = "N/A";
        public string? MotherOccupation { get; set; } = "N/A";
        public string? MotherDesignation { get; set; } = "N/A";
        public string? MotherOrganization { get; set; } = "N/A";

        public decimal? MotherAnnualIncome { get; set; }
        public string? MotherEmailAddress { get; set; } = "N/A";
        // Guardian / Local Guardian 
        public string? LocalGuardian { get; set; } = "N/A";              // e.g., Father/Mother/Guardian
        public string? GuardianFirstName { get; set; } = "N/A";
        public string? GuardianLastName { get; set; } = "N/A";
        public string? GuardianQualification { get; set; } = "N/A";
        public string? GuardianOccupation { get; set; } = "N/A";
        [Phone]
        public string? GuardianMobileNumber { get; set; } = "N/A";
        [EmailAddress]
        public string? GuardianEmailAddress { get; set; } = "N/A";
        public string? GuardianAadhaarNumber { get; set; } = "N/A";
        public bool IsBusFacilityEnabled { get; set; } = false;
        public string? RequestedPickupPoint { get; set; } = "N/A";
        public int? ReligionId { get; set; }
        public int? CasteId { get; set; }
        public string? PreviousSchoolName { get; set; } = "N/A";
        public string? BoardPreviousSchool { get; set; } = "N/A";
        public string? PreviousSchoolAddress { get; set; } = "N/A";
        public string? ReasonForLeaving { get; set; } = "N/A";
        public string? LastClassAttended { get; set; } = "N/A";
        public string? TransportMode { get; set; } = "N/A";
        public bool IsSingleGirl { get; set; } = false;
        public bool IsSpeciallyAbled { get; set; } = false;
        public bool IsEWS { get; set; } = false;
        public string? IsEWSfileName { get; set; } = "N/A";
        public int? NationalityId { get; set; }
        public int? MotherTongueId { get; set; }
        public string? City { get; set; } = "N/A";
        public bool IsMember { get; set; } = false;
        public string? MemberId { get; set; } = "N/A";
        public DateOnly TransactionDate { get; set; }
        public string? TransactionNumber { get; set; } = "N/A";
        // Class and other FKs
        public int? ClassId { get; set; }
        public int? AcademicYearId { get; set; }

        // Sibling StudentIds provided by user (can be empty)
        public List<int>? SiblingStudentIds { get; set; } = new List<int>();
        public int? StreamId { get; set; }  // Optional: only for Class 11/12
        [StringLength(100)]
        public string? TenthBoardName { get; set; }
        [Range(0, 100, ErrorMessage = "10th percentage must be between 0 and 100")]
        public decimal? TenthPercentage { get; set; }
        public IFormFile? TenthMarksheet { get; set; }
        [StringLength(500)]
        public string? PreferredSubjects { get; set; }  // CSV: "Physics,Chemistry,Maths"

    }
}
