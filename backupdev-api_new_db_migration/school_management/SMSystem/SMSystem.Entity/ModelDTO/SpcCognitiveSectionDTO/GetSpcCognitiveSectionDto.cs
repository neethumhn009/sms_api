using SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO
{
    public class GetSpcCognitiveSectionDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = null!;
        public int TemplateId { get; set; }
        public List<GetSpcCognitiveSectionItemsDto> Items { get; set; }
    }
}
