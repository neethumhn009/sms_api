using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using System.Text.Json.Serialization;

namespace SMSystem.Entity.Models
{
    public class Parent : Applicationuser
    {

        public string? Profession { get; set; }
        public string? Qualification { get; set; }

        public bool? isParentLoginRequired { get; set; }
       
        public string? relation { get; set; }
        //public string? DeviceId { get; set; }
        public GuardianType? GuardianType { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RelationShip Relationship { get; set; }
        public ParentPickup? ParentPickup { get; set; }
        // Aadhaar field with default value
        public string? AadhaarCard { get; set; } = "NA";
        public string? AnnualIncome { get; set; } = "NA";
        // Navigation Properties
        public ICollection<ParentStudent>? ParentStudents { get; set; }
        public ICollection<TeacherCommunication> TeacherCommunication { get; set; } = null!;
        public ICollection<ParentCommunication> ParentCommunication { get; set; } = null!;
        public ICollection<ParentSuggestion> ParentSuggestion { get; set; } = null!;
        public ICollection<LiveMeeting> LiveMeetings { get; set; } = null!;
        public virtual ICollection<ParentDevice>ParentDevices{ get; set; }
        public virtual ICollection<SpcStudentProgressResultPublication>? SpcStudentProgressResultPublications { get; set; }




    }
}
