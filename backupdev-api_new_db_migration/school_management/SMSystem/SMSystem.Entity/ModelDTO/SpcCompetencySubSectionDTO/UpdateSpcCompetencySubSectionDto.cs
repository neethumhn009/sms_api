using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySubSectionDTO
{
    public class UpdateSpcCompetencySubSectionDto
    {
        public int? Id { get; set; }
        public string SubSectionName { get; set; }
        public List<UpdateSpcCompetencySectionItemsDto> Items { get; set; } = new();

    }
}
