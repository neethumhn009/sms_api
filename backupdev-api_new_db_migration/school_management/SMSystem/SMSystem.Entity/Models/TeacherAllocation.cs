using System.ComponentModel;
using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    [Table("TeacherAllocations")]
    public class TeacherAllocation
    {
        [Key]
        public int AllocationId { get; set; }

        [ForeignKey("Teacher")]
        public required string TeacherId { get; set; }
        public virtual Applicationuser? Teacher { get; set; }

        [ForeignKey("Class")]
        public required int ClassId { get; set; }
        public virtual Class? Class { get; set; }


        [ForeignKey("Division")]
        public required int DivisionId { get; set; }
        public virtual Division? Division { get; set; }


        [ForeignKey("Subject")]
        public required int SubjectId { get; set; }
        public virtual Subject? Subject { get; set; }
        public string? LecturesPerWeek { get; set; }
        public string? LecturesAssigned { get; set; }


        [ForeignKey("School")]
        public required int SchoolId { get; set; }
        public virtual School? School { get; set; }

        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }

        public int? AcademicStageId { get; set; }
        public virtual AcademicsStage? AcademicStage { get; set; }

        [DefaultValue(null)]
        public int? RequiredPeriodsPerWeek { get; set; }

        [DefaultValue(true)]
        public bool IsActive { get; set; }

        [DefaultValue(false)]
        public bool IsUnpaid { get; set; }
    }
}
