using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class Staff 
    {
        [Key]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? ExperienceCertificates { get; set; } = string.Empty;
        public string? QualificationCertificates { get; set; } = string.Empty;
        public string? HighestQualification { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public Gender? Gender { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? AlternatePhoneNumber { get; set; }
        public string? ProfileImageName { get; set; }
        public string? JobType { get; set; }
        public string? ResumeFileName { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public int SchoolId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime lastUpdatedDate { get; set; }
        //Relationship
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Designation ID must be a positive integer.")]
        public int StaffDesignationId { get; set; }
        [NotMapped]
        public IFormFile? ProfileImageFile { get; set; }
        [NotMapped]
        public IFormFile? ResumeFile { get; set; }
        public string? PreviousWorkAddress { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        // Navigation property
        public Designation StaffDesignation { get; set; } = null!;
        public ICollection<BorrowerTransactions> BorrowerTransactions { get; set; }=null!;
        public ICollection<StaffCertificate> StaffExperienceCertificates { get; set; }
        public ICollection<StaffWorkexperience> StaffWorkexperiences { get; set; }
        public ICollection<Staffworkhistory> Staffworkhistories { get; set; }
        public virtual ICollection<attendancesstaff> attendancesstaff { get; set; }

        public School School { get; set; }
    }
}
