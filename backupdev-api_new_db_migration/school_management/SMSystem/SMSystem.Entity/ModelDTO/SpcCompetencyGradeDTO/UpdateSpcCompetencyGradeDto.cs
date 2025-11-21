using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencyGradeDTO
{
    public class UpdateSpcCompetencyGradeDto
    {
        public int Id { get; set; }
       
        [MinLength(1, ErrorMessage = "At least one grade must be provided.")]
        [StringLength(25, ErrorMessage = "GradeName cannot exceed 25 characters.")]
        [RegularExpression(
       @"^(?i:(?:A\+|A|B\+|B|C\+|C|D\+|D||E||F|[ABC][1-9])(?:\s*,\s*(?:A\+|A|B\+|B|C\+|C|D\+|D||E||F|[ABC][1-9]))*)$",
       ErrorMessage = "GradeName must be a comma-separated list like A+,A,..or A1,B1,..")]
        public required string GradeName { get; set; }
        public int TemplateId { get; set; }
    }
}
