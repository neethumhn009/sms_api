using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.MedicalHistoryDTO
{
    public class UpdateMedicalHistory
    {
        [Required(ErrorMessage = "Condition Name can't be null")]
        public required string ConditionName { get; set; }

        [Required(ErrorMessage = "Medical Report field can't be null")]
        public required string MedicalReport { get; set; }
        public bool is_personal_recommendation_need { get; set; }
        public MedicalStatus CurrentStatus { get; set; }
    }
}
