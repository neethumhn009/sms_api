using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySectionItemDTO
{
    public class GetSpcCompetencySectionItemDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = null!;
        public int SubSectionId { get; set; }
    }
}
