using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO
{
    public class UpdateSpcCompetencySectionItemsDto
    {
        public int? ItemId { get; set; } // null for new items
        public string ItemName { get; set; } = null!;
    }
}
