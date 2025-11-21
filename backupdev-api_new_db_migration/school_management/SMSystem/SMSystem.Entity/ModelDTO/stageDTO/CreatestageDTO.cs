using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.stageDTO
{
    public class CreatestageDTO
    {
        [Required]
        public int schoolId { get; set; }
        [Required]
        [RegularExpression(@"^S\d{1,3}$", ErrorMessage = "StageId must start with 'S' followed by 1 to 3 digits like S1, S01, S123.")]
        public string stageId { get; set; }
        [Required]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Stage Name can only contain letters and spaces")]
        public string stageName { get; set; }
        public List<CreateAcademicClassDTO> stageclasses { get; set; }
    }

    public class CreateAcademicClassDTO
    {
        [Required]
        public int classId { get; set; }
    }
}

