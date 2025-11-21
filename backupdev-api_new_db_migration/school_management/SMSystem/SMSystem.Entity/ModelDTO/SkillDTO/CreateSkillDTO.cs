using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SkillDTO
{
    public class CreateSkillDTO
    {
        [Required(ErrorMessage ="School Id can't be null")]
        public int schoolId { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "Skill cannot have 255 charecters")]
        public string Name { get; set; }
    }
}
