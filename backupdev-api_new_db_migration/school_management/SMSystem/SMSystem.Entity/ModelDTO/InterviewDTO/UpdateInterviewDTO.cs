using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class UpdateInterviewDTO
    {
        public int InterviewId { get; set; }
        // public InterviewStatus InterviewStatus { get; set; } 
        public ApplicationStatus ApplicationStatus { get; set; }
        public int? Score { get; set; }
        [StringLength(1000, ErrorMessage = "Rejection reason cannot exceed 1000 characters.")]
        public string? RejectionReason { get; set; }

    }
}
