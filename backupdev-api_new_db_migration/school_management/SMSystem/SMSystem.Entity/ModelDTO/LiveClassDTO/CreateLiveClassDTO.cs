using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveClassDTO
{
    public class CreateLiveClassDTO
    {
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly MeetingTime { get; set; }
        public string MeetingLink { get; set; }
        public string Description { get; set; }
    }
}
