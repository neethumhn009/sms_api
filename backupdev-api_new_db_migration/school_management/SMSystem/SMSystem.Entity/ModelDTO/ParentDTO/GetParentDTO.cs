using SMSystem.Entity.Models.Shared;
using System.Text.Json.Serialization;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class GetParentDTO
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateOnly? DOB { get; set; }
        //public string? Occupation { get; set; }
        public string? Profession { get; set; }
        public string? Qualification { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RelationShip Relationship { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string Role { get; set; }
        public string? AlternatePhoneNumber { get; set; }
        public string? ProfileImageName { get; set; }
        public List<GetStudentWithClass>? Children { get; set; }
        //public DateTime CreatedDate { get; set; }
        public bool? isParentLoginRequired { get; set; }
    }
    
    public record class GetStudentWithClass(
        int StudentId,
        string Name,
    string Class,
    string Division
    );

}
