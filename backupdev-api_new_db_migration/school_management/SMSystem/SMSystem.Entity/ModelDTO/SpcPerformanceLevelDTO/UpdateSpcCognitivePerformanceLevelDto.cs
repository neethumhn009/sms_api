using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcPerformanceLevelDTO
{
    public class UpdateSpcCognitivePerformanceLevelDto
    {
        public int Id { get; set; }
        
        [Required]
        [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{M},\s]+$",
            ErrorMessage = "LevelName name can only contain letters, commas, and spaces, and must include at least one letter.")]
        public string LevelName { get; set; } = string.Empty;

        public int TemplateId { get; set; }
    }
}
