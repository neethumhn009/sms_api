using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class RescheduleInterviewDTO
    {
        [Required(ErrorMessage = "Interview ID is required")]
        public int InterviewId { get; set; }

        [Required(ErrorMessage = "New interview date and time is required")]
        public DateTime NewInterviewDateTime { get; set; }

        public string? NewPanel { get; set; }
    }
}
