using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.ApplicantDTO
{
    public class ApplicantGetDTO
    {
        // Basic Information
        public int ApplicantId { get; set; }
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Replace("  ", " ").Trim();
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? AlternateMobile { get; set; }
        public long? AadhaarCardNumber { get; set; }
        public string? BloodType { get; set; }

        // Academic Information
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public int? AcademicYearId { get; set; }
        public string? AcademicYearName { get; set; }
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public DateTime? AdmissionDate { get; set; }

        // Plus One / Higher Secondary Fields
        public int? StreamId { get; set; }
        public string? StreamName { get; set; }
        public string? TenthBoardName { get; set; }
        public decimal? TenthPercentage { get; set; }
        public string? TenthMarksheetPath { get; set; }
        public string? PreferredSubjects { get; set; }

        // Previous School Information
        public string? PreviousSchoolName { get; set; }
        public string? PreviousSchoolAddress { get; set; }
        public string? BoardPreviousSchool { get; set; }
        public string? LastClassAttended { get; set; }
        public string? ReasonForLeaving { get; set; }
        public string? TransferCertificateNumber { get; set; }
        public string? TransferCertificateDate { get; set; }

        // Address Information
        public string? Address { get; set; }
        public string? City { get; set; }
        public int? PinCode { get; set; }
        public string? PermanentAddressLine { get; set; }
        public string? PermanentCity { get; set; }
        public string? PermanentDistrict { get; set; }
        public string? Permanentstate { get; set; }
        public string? PermanentPincode { get; set; }
        public bool? IsSameAsPermanent { get; set; }
        public string? PresentAddressLine { get; set; }
        public string? PresentCity { get; set; }
        public string? PresentDistrict { get; set; }
        public string? Presentstate { get; set; }
        public string? PresentPincode { get; set; }

        // Parent Information - Father
        public string? FatherName { get; set; }
        public string? FatherMobileNumber { get; set; }
        public string? FatherEmailAddress { get; set; }
        public string? FatherQualification { get; set; }
        public string? FatherOccupation { get; set; }
        public string? FatherDesignation { get; set; }
        public string? FatherOrganization { get; set; }
        public decimal? FatherAnnualIncome { get; set; }
        public string? FatherAadhaar { get; set; }

        // Parent Information - Mother
        public string? MotherName { get; set; }
        public string? MotherMobileNumber { get; set; }
        public string? MotherEmailAddress { get; set; }
        public string? MotherQualification { get; set; }
        public string? MotherOccupation { get; set; }
        public string? MotherDesignation { get; set; }
        public string? MotherOrganization { get; set; }
        public decimal? MotherAnnualIncome { get; set; }
        public string? MotherAadhaar { get; set; }

        // Guardian / Local Guardian
        public string? LocalGuardian { get; set; }
        public string? GuardianFirstName { get; set; }
        public string? GuardianLastName { get; set; }
        public string? GuardianQualification { get; set; }
        public string? GuardianOccupation { get; set; }
        public string? GuardianMobileNumber { get; set; }
        public string? GuardianEmailAddress { get; set; }
        public string? GuardianAadhaarNumber { get; set; }

        // Religion & Caste
        public int? NationalityId { get; set; }
        public string? NationalityName { get; set; }
        public int? ReligionId { get; set; }
        public string? ReligionName { get; set; }
        public int? CasteId { get; set; }
        public string? CasteName { get; set; }
        public int? MotherTongueId { get; set; }
        public string? MotherTongueName { get; set; }

        // Special Categories
        public bool IsSpeciallyAbled { get; set; }
        public bool IsEWS { get; set; }
        public string? IsEWSfileName { get; set; }
        public bool IsSingleGirl { get; set; }

        // Transportation
        public bool IsBusFacilityEnabled { get; set; }
        public string? RequestedPickupPoint { get; set; }

        // Membership
        public bool IsMember { get; set; }
        public string? MemberId { get; set; }
        public DateOnly TransactionDate { get; set; }
        public string? TransactionNumber { get; set; }

        // Document Paths
        public string? PassportSizePhotoName { get; set; }
        public string? ImmunizationCard { get; set; }
        public string? TransferCerificate { get; set; }
        public string? BirthCertificate { get; set; }
        public string? Marklist { get; set; }

        // Application Status
        public ApplicationStatus ApplicationStatus { get; set; }
        public string ApplicationStatusText => ApplicationStatus.ToString();

        // Application Fee Payment
        public string? ApplicationFeePaymentId { get; set; }
        public string? ApplicationFeeOrderId { get; set; }
        public decimal? ApplicationFeeAmount { get; set; }
        public DateTime? ApplicationFeePaymentDate { get; set; }
        public string? ApplicationFeePaymentStatus { get; set; }
        public string? ApplicationFeePaymentMethod { get; set; }

        // Admission Fee Payment
        public string? AdmissionFeePaymentId { get; set; }
        public string? AdmissionFeeOrderId { get; set; }
        public decimal? AdmissionFeeAmount { get; set; }
        public DateTime? AdmissionFeePaymentDate { get; set; }
        public string? AdmissionFeePaymentStatus { get; set; }
        public string? AdmissionFeePaymentMethod { get; set; }

        // Audit Fields
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }

        // Sibling Information
        public List<int>? SiblingStudentIds { get; set; }
        public string? RejectionReason { get; set; }

        // Reverting
        public string? RevertingReason { get; set; }
        public DateTime? RevertedDate { get; set; }
        public bool IsReverted { get; set; }
        public ApplicationStatus? PreviousStatusBeforeRejection { get; set; }
    }
}
