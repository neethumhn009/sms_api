using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO
{
    public class GetSpcCognitiveSectionItemsDataDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = null!;
        public int SectionId { get; set; }
        public string SectionName { get; set; } = null!;
    }
}
