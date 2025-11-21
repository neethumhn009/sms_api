using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class CreateInterviewDTO
    {
        public int ApplicationId { get; set; }
        public DateTime InterviewDateTime { get; set; }
        public string Panel { get; set; }
    }
}
