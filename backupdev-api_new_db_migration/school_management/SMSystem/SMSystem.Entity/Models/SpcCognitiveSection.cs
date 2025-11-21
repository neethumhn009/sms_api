using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCognitiveSection
    {
        [Key]
        public int SectionId { get; set; }

        [Required]
        public string SectionName { get; set; } = null!;

        [ForeignKey("SpcTemplate")]
        public int TemplateId { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual SpcTemplate? SpcTemplate { get; set; }

        public virtual ICollection<SpcCognitiveSectionItem>? SectionItems { get; set; }


    }
}
