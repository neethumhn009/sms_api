using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO
{
    public class CreateSpcCompetencySectionDto
    {
        public required string SectionName { get; set; }
        public int TemplateId { get; set; }

        public List<CreateSpcCompetencySubSectionDto> SubSections { get; set; } = new();


    }
}
