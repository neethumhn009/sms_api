using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.stageDTO
{
   public class UpdateStageDTO
    {
        [RegularExpression(@"^S\d{1,3}$", ErrorMessage = "StageId must start with 'S' followed by 1 to 3 digits like S1, S01, S123.")]
        public string stageId { get; set; }

        [Required(ErrorMessage = "Stage Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Stage Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Stage Name can only contain letters and spaces")]
        public string stagename { get; set; }
        
        public List<ClassIdDTO> stageclasses { get; set; }
    }
    public class ClassIdDTO
    {
        public int classId { get; set; }
    }

}
