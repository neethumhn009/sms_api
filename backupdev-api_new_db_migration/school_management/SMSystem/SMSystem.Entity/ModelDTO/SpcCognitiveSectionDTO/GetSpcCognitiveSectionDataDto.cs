using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO
{
    public class GetSpcCognitiveSectionDataDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = null!;
        public int TemplateId { get; set; }
        public string TemplateTitle { get; set; }
        public List<GetSpcCognitiveSectionItemsDataDto> Items { get; set; }
    }
}
