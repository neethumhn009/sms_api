using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO
{
    public class GetSpcCompetencySectionDataDto
    {
        public int SectionId { get; set; }
        public string? SectionName { get; set; }
        public int TemplateId { get; set; }
        public string TemplateTitle { get; set; } = string.Empty;

        public List<GetSpcCompetencySubSectionDataDto> SubSections { get; set; }


    }
}
