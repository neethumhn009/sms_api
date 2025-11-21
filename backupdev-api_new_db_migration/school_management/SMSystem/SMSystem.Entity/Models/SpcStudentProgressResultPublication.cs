using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SpcStudentProgressResultPublication
    {
        [Key]
        public int Id { get; set; }
        public string ParentId { get; set; }
        public int StudentId { get; set; }
        public int? CognitiveResultId { get; set; }
        public int? AcademicYearId { get; set; }
        public int? CompetencyResultId { get; set; }
        public int? RemarkResultId { get; set; }
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(ParentId))]
        public virtual Parent? Parent { get; set; }
        public virtual Student? Student { get; set; }
        public virtual AcademicYear AcademicYear { get; set; }

        [ForeignKey(nameof(CognitiveResultId))]
        public virtual SpcStudentProgressResultCognitive? CognitiveResult { get; set; }
        [ForeignKey(nameof(CompetencyResultId))]
        public virtual SpcStudentProgressResultCompetency? CompetencyResult { get; set; }
        [ForeignKey(nameof(RemarkResultId))]
        public virtual SpcStudentProgressResultRemark? RemarkResult { get; set; }
    }
}
