using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCompetencySubSection
    {
        [Key]
        public int SubSectionId { get; set; }

        [Required]
        public string SubSectionName { get; set; } = null!;

        public int SectionId { get; set; }

        public bool IsDeleted { get; set; } = false;

        [ForeignKey(nameof(SectionId))]
        public virtual SpcCompetencySection? Section { get; set; }

        public virtual ICollection<SpcCompetencySectionItem>? SubSectionItems { get; set; }

    }
}
