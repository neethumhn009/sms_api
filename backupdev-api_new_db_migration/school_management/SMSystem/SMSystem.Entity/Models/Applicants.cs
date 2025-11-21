using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SMSystem.Entity.Models
{
    public class Applicants : BaseTimeEntry
    {
        [Key]
        public int ApplicantId { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "First name cannot be longer than 255 characters.")]
        public string FirstName { get; set; } = null!;

        [StringLength(255, ErrorMessage = "Middle name cannot be longer than 255 characters.")]
        public string? MiddelName { get; set; } = "N/A";

        [Required]
        [StringLength(255, ErrorMessage = "Last name cannot be longer than 255 characters.")]
        public string LastName { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; } = "N/A";

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        public DateOnly DOB { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(10, ErrorMessage = "Gender cannot be longer than 10 characters.")]
        public Gender Gender { get; set; }

        //[Range(1, int.MaxValue, ErrorMessage = "Roll number must be a positive integer.")]
        //public int? RollNo { get; set; } = 0;

        //[Required(ErrorMessage = "Adminssion Date is required.")]
        [DataType(DataType.Date)]
        public DateTime? AdmissionDate { get; set; }

        [AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]

        public long? AadhaarCardNumber { get; set; } = 0;

        [StringLength(255, ErrorMessage = "Address cannot be longer than 255 characters.")]
        public string Address { get; set; } = "N/A";



        [Range(10000, 99999, ErrorMessage = "Pincode must be a 5-digit number.")]
        public int PinCode { get; set; } = 0;

        //[StringLength(255, ErrorMessage = "Landmark cannot be longer than 255 characters.")]
        //public string? Landmark { get; set; } = "N/A";

        [Phone(ErrorMessage = "Invalid mobile number")]
        public string? Mobile { get; set; }

        [Phone(ErrorMessage = "Invalid mobile number")]
        public string? AlternateMobile { get; set; } = "N/A";

        public string? PassportSizePhotoName { get; set; } = "N/A";

        public string? ImmunizationCard { get; set; } = "N/A";
        [NotMapped]
        public IFormFile? PassportSizePhoto { get; set; }
        public string BloodType { get; set; } = "N/A";

        public string? TransferCerificate { get; set; } = "N/A";
        public string? TransferCertificateNumber { get; set; } = "N/A";
        public string? TransferCertificateDate { get; set; } = "N/A";
        [StringLength(200)]
        public string PermanentAddressLine { get; set; } = "N/A";

        [Required]
        [StringLength(100)]
        public string PermanentCity { get; set; } = "N/A";

        [Required]
        [StringLength(100)]
        public string PermanentDistrict { get; set; } = "N/A";

        public string? Permanentstate { get; set; } = "N/A";

        [Required]
        [StringLength(10)]
        public string PermanentPincode { get; set; } = "N/A";

        // Address Details - Present
        public bool? IsSameAsPermanent { get; set; }

        [StringLength(200)]
        public string PresentAddressLine { get; set; } = "N/A";

        
        [StringLength(100)]
        public string PresentCity { get; set; } = "N/A";

        [StringLength(100)]
        public string PresentDistrict { get; set; } = "N/A";

        public string? Presentstate { get; set; } = "N/A";

        [StringLength(10)]
        public string PresentPincode { get; set; } = "N/A";

        // Father's Details
        [Required]
        [StringLength(100)]
        public string FatherName { get; set; } = "N/A";

        [StringLength(100)]
        public string FatherQualification { get; set; } = "N/A";

        [StringLength(100)]
        public string FatherOccupation { get; set; } = "N/A";

        [StringLength(200)]
        public string FatherDesignation { get; set; } = "N/A";

        [StringLength(200)]
        public string FatherOrganization { get; set; } = "N/A";

        public decimal? FatherAnnualIncome { get; set; }

        [Phone]
        [StringLength(15)]
        public string FatherMobileNumber { get; set; } = "N/A";

        [EmailAddress]
        [StringLength(100)]
        public string FatherEmailAddress { get; set; } = "N/A";

        public string FatherAadhaar { get; set; } = "N/A";

        // Mother's Details
        [Required]
        [StringLength(100)]
        public string MotherName { get; set; } = "N/A";

        [StringLength(100)]
        public string MotherQualification { get; set; } = "N/A";

        [StringLength(100)]
        public string MotherOccupation { get; set; } = "N/A";

        [StringLength(200)]
        public string MotherDesignation { get; set; } = "N/A";

        [StringLength(200)]
        public string MotherOrganization { get; set; } = "N/A";

        public decimal? MotherAnnualIncome { get; set; }

        [Phone]
        [StringLength(15)]
        public string MotherMobileNumber { get; set; } = "N/A";

        [EmailAddress]
        [StringLength(100)]
        public string MotherEmailAddress { get; set; } = "N/A";

        public string MotherAadhaar { get; set; } = "N/A";


        public bool IsBusFacilityEnabled { get; set; } = false;
        public string? RequestedPickupPoint { get; set; } = "N/A";
        public string? Marklist { get; set; } = "N/A";

        public string? BirthCertificate { get; set; } = "N/A";
        [ForeignKey("Religion")]
        public int? ReligionId { get; set; }
        public Religion Religion { get; set; }
       
        [ForeignKey("Caste")]
        public int? CasteId { get; set; }
        public Caste Caste { get; set; }
        public string? PreviousSchoolName { get; set; } = "N/A";
        public string? BoardPreviousSchool { get; set; } = "N/A";
        public string? PreviousSchoolAddress { get; set; } = "N/A";
        public string? ReasonForLeaving { get; set; } = "N/A";
        public string? LastClassAttended { get; set; } = "N/A";
        public bool IsSingleGirl { get; set; } = false;
        public bool IsSpeciallyAbled { get; set; } = false;
        public bool IsEWS { get; set; } = false;
        public string? IsEWSfileName { get; set; } = "N/A";
        
        public string? Category { get; set; } = "N/A";
        [ForeignKey("Nationality")]
        public int? NationalityId { get; set; }

        public Nationality? Nationality { get; set; }
        [ForeignKey("MotherTongue")]
        public int? MotherTongueId { get; set; }

        public MotherTongue? MotherTongue { get; set; }  
       
        [ForeignKey("Class")]
        public int? ClassId { get; set; }
        public Class? Class { get; set; }

        [ForeignKey("AcademicYear")]
        public int? AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public School? School { get; set; }
        public string? City { get; set; } = "N/A";
        public bool IsMember { get; set; } = false;
        public string? MemberId { get; set; } = "N/A";
        public DateOnly TransactionDate { get; set; }
        public string? TransactionNumber { get; set; } = "N/A";
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<ApplicantSiblings> ApplicantSiblings { get; set; }

        public ApplicationStatus ApplicationStatus { get; set; }
        // ===== APPLICATION FEE PAYMENT =====
        public string? ApplicationFeePaymentId { get; set; }
        public string? ApplicationFeeOrderId { get; set; }
        public decimal? ApplicationFeeAmount { get; set; }
        public DateTime? ApplicationFeePaymentDate { get; set; }
        public string? ApplicationFeePaymentStatus { get; set; } // "Pending", "Captured", "Failed"
        public string? ApplicationFeePaymentMethod { get; set; }

        // ===== ADMISSION FEE PAYMENT =====
        public string? AdmissionFeePaymentId { get; set; }
        public string? AdmissionFeeOrderId { get; set; }
        public decimal? AdmissionFeeAmount { get; set; }
        public DateTime? AdmissionFeePaymentDate { get; set; }
        public string? AdmissionFeePaymentStatus { get; set; } // "Pending", "Captured", "Failed"
        public string? AdmissionFeePaymentMethod { get; set; }

        // Plus One / Higher Secondary specific fields
        [ForeignKey("StreamSchool")]
        public int? StreamId { get; set; }  // Science/Commerce/Arts
        public StreamSchool? Stream { get; set; }

        public string? TenthBoardName { get; set; } = "N/A";  // CBSE, State Board, ICSE
        public decimal? TenthPercentage { get; set; }
        public string? TenthMarksheetPath { get; set; } = "N/A";

        public string? PreferredSubjects { get; set; } = "N/A";  // JSON or CSV: "Physics,Chemistry,Maths"
        public string? RejectionReason { get; set; }
        // NEW FIELDS FOR REVERTING
        public string? RevertingReason { get; set; }
        public DateTime? RevertedDate { get; set; }
        public bool IsReverted { get; set; } = false;
        public ApplicationStatus? PreviousStatusBeforeRejection { get; set; }

        // Guardian / Local Guardian (all optional)
        [MaxLength(50)]
        public string? LocalGuardian { get; set; } = "N/A"; // e.g., Father/Mother/Guardian

        [MaxLength(100)]
        public string? GuardianFirstName { get; set; } = "N/A";

        [MaxLength(100)]
        public string? GuardianLastName { get; set; } = "N/A";

        [MaxLength(100)]
        public string? GuardianQualification { get; set; } = "N/A";

        [MaxLength(100)]
        public string? GuardianOccupation { get; set; } = "N/A";

        [Phone]
        [MaxLength(20)]
        public string? GuardianMobileNumber { get; set; } = "N/A";

        [EmailAddress]
        [MaxLength(256)]
        public string? GuardianEmailAddress { get; set; } = "N/A";

        [MaxLength(20)]
        public string? GuardianAadhaarNumber { get; set; } = "N/A";
    }
}

