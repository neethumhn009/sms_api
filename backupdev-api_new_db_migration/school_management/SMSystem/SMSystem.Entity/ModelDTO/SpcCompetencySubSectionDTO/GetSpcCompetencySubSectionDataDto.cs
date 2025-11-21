using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO
{
    public class GetSpcCompetencySubSectionDataDto
    {
        public int Id { get; set; }
        public string SubSectionName { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; }

        public List<GetSpcCompetencySectionItemsDataDto> Items { get; set; }

    }
}
