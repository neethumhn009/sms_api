using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveMeetingDTO
{
    public class CreateMeetingParticipantsDTO
    {

        public string? UserId { get; set; }
        public List<string> StaffIds { get; set; } = new List<string>();
        public List<string> TeacherIds { get; set; } = new List<string>();
        public List<string> ParentIds { get; set; } = new List<string>();
        public int ParticipantCount => TeacherIds.Count + ParentIds.Count;
      

        //public int? DivisionId { get; set; }
        //public string UserId { get; set; }  
    }
}


