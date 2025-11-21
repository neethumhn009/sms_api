using System.Text.Json.Serialization;
using SMSystem.Entity.Models.Shared;
using Newtonsoft.Json;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class UserResponse
    {
        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Guid? Id { get; set; }

        public string? FirstName { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? MiddleName { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? LastName { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Gender { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTime? DOB { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        // public string? Address { get; set; }

        // // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        // public string? City { get; set; }

        // // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        // public string? State { get; set; }

        // // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        // public string? PinCode { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? PhoneNumber { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? AlternatePhoneNumber { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ProfileImageName { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? BloodGroup { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        // public string? PersonalEmail { get; set; } //Todo remove this after testing
        public string? Address { get; set; }
        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? PermanentAddress { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? HouseType { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTime? StayingAtCurrentResidenceSince { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTime? LivingInCurrentCitySince { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? JobType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ResumeFileName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTime? DateOfJoin { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? SchoolId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Discriminator { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Profession { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Qualification { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsParentLoginRequired { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Relationship { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Guid? ParentPickupId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<string>? Roles { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ExperienceCertificates { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? TeacherCodePrefix { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? TeacherCodeNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? PreviousWorkAddress { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? HighestQualification { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? QualificationCertificates { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public MaritalStatus? MaritalStatus { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Guid? AcademicYearId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Email { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? GuardianType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Relation { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public UserStatus? Status { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Workexperience { get; set; }

        public string? ManagerId { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Manager { get; set; }

        // public int? WorkLocationId { get; set; }
        public string? WorkLocation { get; set; }
        public JobType? EmployeeType { get; set; }
        public CompanyType? CompanyType { get; set; }
        public string? ProbationPeriod { get; set; }
        public string? JobTitle { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        // [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? EmployeeId { get; set; }
        public string? LicenseNumber { get; set; }
        public DateOnly? LicenseExpireDate { get; set; }
    }
}