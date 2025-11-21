using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCognitiveSectionItem
    {
        [Key]
        public int ItemId { get; set; }

        [Required]
        public string ItemName { get; set; } = null!;


        [ForeignKey("SpcCognitiveSection")]
        public int SectionId { get; set; }


        public bool IsDeleted { get; set; } = false;

        public virtual SpcCognitiveSection? SpcCognitiveSection { get; set; }

        public virtual ICollection<SpcStudentProgressResultCognitiveEntry>? SpcStudentProgressResultCognitiveEntries { get; set; }

    }
}
