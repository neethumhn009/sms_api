using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcStudentProgressResultCompetencyItem
    {
        [Key]
        public int Id { get; set; }

        public int ResultId { get; set; }
        public int ItemId { get; set; }

        [ForeignKey(nameof(ResultId))]
        public virtual SpcStudentProgressResultCompetency? Result { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual SpcCompetencySectionItem? Item { get; set; }

        public virtual ICollection<SpcStudentProgressResultCompetencyEntry>? Entries { get; set; }
    }
}
