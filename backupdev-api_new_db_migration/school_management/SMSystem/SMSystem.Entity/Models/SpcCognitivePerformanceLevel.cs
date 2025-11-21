using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCognitivePerformanceLevel
    {
        [Key]
        public int LevelId { get; set; }

        [ForeignKey("SpcTemplate")]
        public int TemplateId { get; set; }

        public string? LevelName { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual SpcTemplate? SpcTemplate { get; set; }

        public virtual ICollection<SpcStudentProgressResultCognitiveEntry>? SpcStudentProgressResultCognitiveEntries { get; set; }

    }
}
