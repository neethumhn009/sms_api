using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ApplicantDTO
{
    public class UpdateApplicantStatusDTO
    {
        [Required]
        public int ApplicantId { get; set; }
        
        [Required]
        public ApplicationStatus ApplicationStatus { get; set; }
        
        //  Rejection reason - required only when status is Rejected
        [StringLength(1000, ErrorMessage = "Rejection reason cannot exceed 1000 characters.")]
        public string? RejectionReason { get; set; }
    }
}
