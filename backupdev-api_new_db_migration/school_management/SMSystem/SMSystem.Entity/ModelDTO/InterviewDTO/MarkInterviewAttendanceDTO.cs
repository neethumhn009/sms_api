using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class MarkInterviewAttendanceDTO
    {
        [Required]
        public int InterviewId { get; set; }

        [Required]
        public bool IsPresent { get; set; }
    }
}
