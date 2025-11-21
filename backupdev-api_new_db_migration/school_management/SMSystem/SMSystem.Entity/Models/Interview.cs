using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Interview
    {
        public int InterviewId { get; set; }
        public int ApplicantId { get; set; } // FK to Applicants
        public DateTime InterviewDateTime { get; set; }
        public string Panel { get; set; }
        public int? Score { get; set; }
        public InterviewStatus InterviewStatus { get; set; } // e.g., "Scheduled", "Completed"
        public Applicants Applicant { get; set; }
        public bool IsPresent { get; set; } = false; // Default to false (absent)

    }
}
