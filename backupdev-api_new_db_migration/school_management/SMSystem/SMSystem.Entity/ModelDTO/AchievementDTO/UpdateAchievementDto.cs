using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AchievementDTO;

public class UpdateAchievementDto
{
    [Required]
    public int schoolId { get; set; }
    [Required]
    public int academicyearId { get; set; }
    [Required]
    public int studentId { get; set; }

    [Required(ErrorMessage = "Achievement name required")]
    public string achievementName { get; set; }

    [Required(ErrorMessage = "Achievement details required")]
    public string achievementdetails { get; set; }

    [Required(ErrorMessage = "Achievement date required")]
    public DateOnly achievementdate { get; set; }

}
