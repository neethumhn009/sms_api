using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class TeacherSubject : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        public string TeacherId { get; set; }
        public Applicationuser Teacher { get; set; }
        public int subjectId { get; set; }
        public Subject Subject { get; set; }
        
        [ForeignKey("AcademicsStage")]
        public int? AcademicStageId { get; set; }
        public virtual AcademicsStage AcademicStage { get; set; }
    }
}
