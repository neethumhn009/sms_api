using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencyGradeDTO
{
    public class GetSpcCompetencyGradeDataDto
    {
        public int GradeId { get; set; }
        public string? GradeName { get; set; }
        public int TemplateId { get; set; }
        public string TemplateTitle { get; set; } = string.Empty;
    }
}
