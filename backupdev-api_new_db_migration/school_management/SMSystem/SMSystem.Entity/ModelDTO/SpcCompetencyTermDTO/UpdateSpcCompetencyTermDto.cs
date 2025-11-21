using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencyTermDTO
{
    public class UpdateSpcCompetencyTermDto
    {

        public int Id { get; set; }

        public int TemplateId { get; set; }
        [Required(ErrorMessage = "Term name is required")]
        [StringLength(60, MinimumLength = 1, ErrorMessage = "Term must be between 1 and 60 characters")]
        public string TermName { get; set; } = null!;

    }
}
