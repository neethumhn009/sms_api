using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ApplicantDTO
{
    public class RevertRejectionDTO
    {
        [Required]
        public int ApplicantId { get; set; }
        
        [Required]
        [StringLength(1000, ErrorMessage = "Reverting reason cannot exceed 1000 characters.")]
        public string RevertingReason { get; set; } = null!;
        
        [Required]
        public ApplicationStatus RevertToStatus { get; set; } = ApplicationStatus.Applied;
    }

    public class RevertRejectionResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; }
        public ApplicationStatus PreviousStatus { get; set; }
        public ApplicationStatus NewStatus { get; set; }
        public string RevertingReason { get; set; }
        public DateTime RevertedDate { get; set; }
    }
}