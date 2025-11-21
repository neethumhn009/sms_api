using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcCompetencyGrade
    {
        [Key]
        public int GradeId { get; set; }

        public int TemplateId { get; set; }

        public required string GradeName { get; set; }

        public bool IsDeleted { get; set; } = false;

        [ForeignKey(nameof(TemplateId))]
        public virtual SpcTemplate? SpcTemplate { get; set; }

        public virtual ICollection<SpcStudentProgressResultCompetencyEntry>? SpcStudentProgressResultCompetencyEntries { get; set; }

    }
}
