using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO
{
    public class UpdateSpcCompetencySectionDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = null!;
        public int TemplateId { get; set; }

        public List<UpdateSpcCompetencySubSectionDto> SubSections { get; set; } = new();

    }
}
