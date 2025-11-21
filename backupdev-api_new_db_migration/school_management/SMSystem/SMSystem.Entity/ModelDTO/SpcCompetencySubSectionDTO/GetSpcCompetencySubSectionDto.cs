using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO
{
    public class GetSpcCompetencySubSectionDto
    {
        public int Id { get; set; }
        public string SubSectionName { get; set; }
        public int SectionId { get; set; }

        public List<GetSpcCompetencySectionItemsDto> Items { get; set; }

    }
}
