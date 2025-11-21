using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO
{
    public class CreateSpcCognitiveSectionItemDto
    {
        public string ItemName { get; set; } = null!;
        public int SectionId { get; set; }
    }
}
