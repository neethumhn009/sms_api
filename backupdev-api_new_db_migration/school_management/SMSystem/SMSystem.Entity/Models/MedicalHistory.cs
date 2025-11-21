using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class MedicalHistory : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        public required string ConditionName { get; set; }
        //public required DateTime LastDiagnosisDate { get; set; }
        public required string MedicalReport  { get; set; }
        //public string? Notes { get; set; }

        public bool is_personal_recommendation_need { get; set; } = false;
        public MedicalStatus CurrentStatus { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }
    }
}
