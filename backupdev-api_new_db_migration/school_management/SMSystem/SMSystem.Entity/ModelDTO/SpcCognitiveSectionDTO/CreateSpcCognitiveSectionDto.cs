using SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO
{
    public class CreateSpcCognitiveSectionDto
    {
        public string SectionName { get; set; } = null!;
        public int TemplateId { get; set; }
        public List<CreateSpcCognitiveSectionItemsDto> Items { get; set; } = new();


    }
}
