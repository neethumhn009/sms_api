using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCompetencySectionItem
    {
        [Key]
        public int ItemId { get; set; }

        [Required]
        public string ItemName { get; set; } = null!;

        public int SubSectionId { get; set; }

        public bool IsDeleted { get; set; } = false;

        [ForeignKey(nameof(SubSectionId))]
        public virtual SpcCompetencySubSection? SubSection { get; set; }

        public virtual ICollection<SpcStudentProgressResultCompetencyItem>? SpcStudentProgressResultCompetencyItems { get; set; }




    }
}
