using System.ComponentModel.DataAnnotations;


namespace SMSystem.Entity.ModelDTO.StaffDTO
{
    public class CreateStaffWorkexperienceDto
    {
        [Required]
        public List<StaffWorkexperienceDto> workexperiences { get; set; }
    }
}
