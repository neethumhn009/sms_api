using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO
{
    public class GetSpcCompetencySectionItemsDataDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = null!;
        public int SubSectionId { get; set; }
        public string SubSectionName { get; set; } = null!;
    }
}
