using System;

namespace SMSystem.Entity.ModelDTO.ParentStudentDTO
{
    public class ParentDetailsResponse
    {
        public List<ParentInfoDto> ParentsInformation { get; set; } = new();
        public ContactDetailsDto ContactDetails { get; set; } = new();
        public List<EmergencyContactDto> EmergencyContact { get; set; } = new();
    }
}