using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCompetencySection
    {
        [Key]
        public int SectionId { get; set; }

        public required string SectionName { get; set; }

        public int TemplateId { get; set; }

        public bool IsDeleted { get; set; } = false;

        [ForeignKey(nameof(TemplateId))]
        public virtual SpcTemplate? Template { get; set; }

        public virtual ICollection<SpcCompetencySubSection>? SubSections { get; set; }
  
    }
}
