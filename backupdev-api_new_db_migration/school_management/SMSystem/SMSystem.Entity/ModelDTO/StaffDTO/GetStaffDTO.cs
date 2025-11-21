using SMSystem.Entity.ModelDTO.DesignationDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class GetStaffDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public string? JobType { get; set; } = null!;
        public DateOnly? DOB { get; set; }
        public Gender? Gender { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? Zipcode { get; set; }
        public string? Mobile { get; set; }
        public string? AlternativeMobile { get; set; } = string.Empty;
        public string ProfileImage { get; set; }
        public string? Resume { get; set; } = string.Empty;
        public List<GetStaffWorkExperienceDTO?> ExperienceCertificates { get; set; }
        public string? HighestQualification { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        //public int designationId { get; set; }
        public GetdesignationDTO Designation { get; set; }
        public List<AttendanceDTO> AttendanceDetails { get; set; }


    }
    public class AttendanceDTO
    {
        public DateOnly AttendanceDate { get; set; }
        public string AttendanceStatus { get; set; } = string.Empty;
    }
    public class StaffExportDto
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string HighestQualification { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public DateOnly? DOB { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string AlternatePhoneNumber { get; set; }
        public string JobType { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public string PreviousWorkAddress { get; set; }
        public string MaritalStatus { get; set; }
        public string DesignationName { get; set; }
        public string ResumeFile { get; set; }
        public string ProfileImage { get; set; }
       
        public List<WorkExperienceDto> WorkExperiences { get; set; }
        public List<string> CertificatePaths { get; set; } = new();
    }
    public class WorkExperienceDto
    {
        public string Organization { get; set; }
        public string Designation { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
       
    }
    public class StaffImportDTO
    {
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
       // "Clerk", etc.
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? AlternatePhoneNumber { get; set; }
        public string? JobType { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public string DesignationName { get; set; }
        public string? ResumeFile { get; set; }
        public string? ProfileImageName { get; set; }
        public string? MaritalStatus { get; set; }
        public string? HighestQualification { get; set; }

        // Work experience (optional)
        public List<WorkExperienceDTO> WorkExperiences { get; set; } = new();
    }

    public class WorkExperienceDTO
    {
        public string Institute { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? ExperienceDocumentString { get; set; }
        public string? ExperienceFilePath { get; set; }
        public string? FileFormat { get; set; }
    }


}
