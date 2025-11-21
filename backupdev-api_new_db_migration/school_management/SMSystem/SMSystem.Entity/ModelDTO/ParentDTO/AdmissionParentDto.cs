using System.Text.Json.Serialization;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.ParentDTO
{
    public class AdmissionParentDto
    {
        public bool SendLoginCredentials { get; set; }   // Global flag
        //[JsonConverter(typeof(JsonStringEnumConverter))]
        public NotificationOption LoginCredentialsNotifyBy { get; set; }
        public bool Isparentstaff { get; set; }
        public CreateParentDTO? PrimaryParent { get; set; }
        public CreateParentDTO? SecondaryParent { get; set; }
        public CreateGuardianDTO? Guardian { get; set; }

    }
}
