using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO
{
    public class CreateSpcCompetencySubSectionDto
    {
        public required string SubSectionName { get; set; }

        public List<CreateSpcCompetencySectionItemsDto> Items { get; set; } = new();

    }
}
