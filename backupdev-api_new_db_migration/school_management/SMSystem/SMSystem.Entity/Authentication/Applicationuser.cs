using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Security
{
    public class Applicationuser : IdentityUser
    {
        public string? FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string? LastName { get; set; } = null!;
        public Gender? Gender { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? Mobile { get; set; }
        public string? AlternatePhoneNumber { get; set; }
        public string? ProfileImageName { get; set; }
        public string? BloodGroup { get; set; }
        public string? PersonalEmail { get; set; }
        public string? PermanentAddress { get; set; }
    
        public string? HouseType { get; set; }
        public DateOnly? StayingAtCurrentResidenceSince { get; set; }
        public DateOnly? LivingInCurrentCitySince { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        public JobType? JobType { get; set; }
        public string? ResumeFileName { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        [NotMapped]
        public IFormFile? ProfileImageFile { get; set; }
        [NotMapped]
        public IFormFile? ResumeFile { get; set; }
        public int SchoolId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime lastUpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool? IsFirstLogin { get; set; } = true;
        public UserStatus Status { get; set; } = UserStatus.Onboarding;
        // [ForeignKey("WorkLocation")]
        public string? WorkLocation { get; set; }
        public JobType? EmployeeType { get; set; }
        public CompanyType? CompanyType { get; set; }
        public string? ProbationPeriod { get; set; }
        public string? JobTitle { get; set; }
        public int? Workexperience { get; set; } = 0;
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; } = null;
        [ForeignKey("Designation")]
        public int? DesignationId { get; set; } = null;
        [ForeignKey("VehicleManagement")]
        public int? busId { get; set; }
        public string? StaffPrefix { get; set; }
        public string? StaffId { get; set; }
        public string? LicenseNumber { get; set; }
        public DateOnly? LicenseExpireDate { get; set; }



        //Navigation Property
        public virtual Department? Department { get; set; }
        public virtual Designation? Designation { get; set; }
        // public virtual WorkLocation? WorkLocation { get; set; }
        public VehicleManagement? VehicleManagement { get; set; }

        public virtual School School { get; set; }
        public ICollection<ExamTimeTable> ExamTimeTable { get; set; }

        public ICollection<TeacherSuggestion> SuggestionsFromTeacher { get; set; }
        public ICollection<ChatMessage> SenderMessages { get; set; }
        public ICollection<ChatMessage> ReceiverMessages { get; set; }
        public virtual ICollection<ParentSuggestion> ParentSuggestion { get; set; }
        public virtual ICollection<VerificationStatus> VerificationStatuses { get; set; }
        public ICollection<BusRoutes> BusRoutes { get; set; } = null!;
        public ICollection<AssignFleet> DriverAssignFleets { get; set; }
        public ICollection<AssignFleet> CaretakerAssignFleets { get; set; }
        public virtual ICollection<Busdelay> Busdelay { get; set; }
        public virtual ICollection<AssignTeacher> AssignTeachers { get; set; }
        public ICollection<TeacherSubject> TeacherSubject { get; set; }
        public virtual ICollection<TeacherClass>? TeacherClass { get; set; }
        public virtual ICollection<TeacherAllocation> TeacherAllocations { get; set; }
        public virtual ICollection<Adminnotification> Adminnotifications { get; set; }
        public virtual ICollection<Homework> Homework { get; set; }

        // public virtual ICollection<ReportingManager> ReportingManagers { get; set; }
        public virtual ICollection<SpcStudentProgressResultCognitive>? SpcStudentProgressResultCognitives { get; set; }
        public virtual ICollection<SpcStudentProgressResultRemark>? SpcStudentProgressResultRemarks { get; set; }
        public virtual ICollection<SpcStudentProgressResultCompetency>? SpcStudentProgressResultCompetencies { get; set; }
        public virtual ICollection<Superadminnotification> Superadminnotifications { get; set; }
        public virtual ICollection<Hrmsadminnotification> Hrmsadminnotifications { get; set; }


    }
}
