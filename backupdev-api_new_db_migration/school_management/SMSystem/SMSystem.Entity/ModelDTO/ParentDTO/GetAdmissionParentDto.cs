using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class GetAdmissionParentDto
    {
        public ParentDetails? PrimaryParent { get; set; }
        public ParentDetails? SecondaryParent { get; set; }
        public ParentDetails? Guardian { get; set; }
    }

    public class ParentDetails
    {

        public string? ParentId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Qualification { get; set; }
        public string? Profession { get; set; }
        public RelationShip? Relationship { get; set; }
        public bool? ParentLoginAccept { get; set; }
        public string? adharcard { get; set; }
        public string? annualincome { get; set; }
        // Guardian-only fields
        public GuardianType? GuardianType { get; set; }
        public string? Relation { get; set; }


    }
    public class UpdateParentRequestDto
    {
        public bool SendLoginCredentials { get; set; }   // Global flag
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public NotificationOption LoginCredentialsNotifyBy { get; set; }
        public bool Isparentstaff { get; set; }
        public UpdateParentstudentDTO? PrimaryParent { get; set; }
        public UpdateParentstudentDTO? SecondaryParent { get; set; }
        public UpdateGuardianDTO? Guardian { get; set; }
    }

    public class UpdateParentstudentDTO
    {
        public string ParentId { get; set; }  // existing parent ID
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        //[RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
   //ErrorMessage = "Phone number is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Qualification { get; set; }
        public string? Profession { get; set; }
        public RelationShip Relationship { get; set; }
        public bool isParentLoginRequired { get; set; }
        //[AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]
        public string? adharcard { get; set; }
        //[RegularExpression(@"^(\d+|[A-Za-z\s]+)$", ErrorMessage = "Annual income must be a number or words only")]
        //[StringLength(100, ErrorMessage = "Annual income cannot be too long")]
        public string? annualincome { get; set; }
    }
    public class UpdateGuardianDTO : UpdateParentstudentDTO
    {
        public GuardianType GuardianType { get; set; }
        public string Relation { get; set; } = null!; // Only for Guardian
    }

}
