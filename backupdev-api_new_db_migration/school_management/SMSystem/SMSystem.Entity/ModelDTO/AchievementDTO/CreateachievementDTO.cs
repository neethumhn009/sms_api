using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using System.ComponentModel;

namespace SMSystem.Entity.ModelDTO.AchievementDTO
{
    public class CreateachievementDTO {
        [Required]
        public int schoolId { get; set; }
        [Required]
        public int academicyearId { get; set; }
        [Required(ErrorMessage = "StudentId required")]
        public int studentId { get; set; }
        [Required(ErrorMessage = "Achievement name required")]
        [StringLength(50, ErrorMessage = "Meeting Title must be at most 50 characters long.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z0-9\s!@#$%^&*()_+\-=\[\]{};':"",.<>?/]+$",
    ErrorMessage = "Achievement Name must contain at least one letter and can include numbers and special characters, but cannot be only numbers or only special characters.")]
        [DefaultValue("Name of Achievement")]
        
        public string achievementName { get; set; }


        [Required(ErrorMessage = "Achievement details required")]
        [StringLength(250, ErrorMessage = "Description must be at most 250 characters long.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z0-9\s!@#$%^&*()_+\-=\[\]{};':"",.<>?/]+$",
        ErrorMessage = "Description must contain letters and can include numbers, spaces, and basic punctuation but cannot be only numbers or special characters.")]
        [DefaultValue("Achievement of a event..")]
        public string achievementdetails { get; set; }

        [Required(ErrorMessage = "Achievement date required")]
        [NoFutureDate(ErrorMessage = "Achievement Date cannot be in the future.")]
        public DateOnly achievementdate { get; set; }

        public IFormFile? acheivementcertificates { get; set; }





    }
}
