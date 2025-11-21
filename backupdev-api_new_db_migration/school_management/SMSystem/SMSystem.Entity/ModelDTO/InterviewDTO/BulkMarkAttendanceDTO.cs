using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    // For bulk attendance marking
    public class BulkMarkAttendanceDTO
    {
        [Required]
        public List<MarkInterviewAttendanceDTO> Attendances { get; set; }
    }
}
