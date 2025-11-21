using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencyTermDTO
{
    public class GetSpcCompetencyTermDataDto
    {
        public int TermId { get; set; }
        public string? TermName { get; set; }
        public int TemplateId { get; set; }
        public string TemplateTitle { get; set; } = string.Empty;
    }
}
