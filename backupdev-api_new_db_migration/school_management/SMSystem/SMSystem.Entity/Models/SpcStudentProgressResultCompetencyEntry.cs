using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcStudentProgressResultCompetencyEntry
    {
        [Key]
        public int Id { get; set; }

        public int ItemResultId { get; set; } 
        public int TermId { get; set; }
        public int GradeId { get; set; }

        [ForeignKey(nameof(ItemResultId))]
        public virtual SpcStudentProgressResultCompetencyItem? ItemResult { get; set; }

        [ForeignKey(nameof(TermId))]
        public virtual SpcCompetencyTerm? Term { get; set; }

        [ForeignKey(nameof(GradeId))]
        public virtual SpcCompetencyGrade? Grade { get; set; }
    }
}
