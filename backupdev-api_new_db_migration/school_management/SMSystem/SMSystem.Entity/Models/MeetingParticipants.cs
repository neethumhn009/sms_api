using Microsoft.Build.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class MeetingParticipants
    {
        [Key]
        public int Id { get; set; }
        public int MeetingId { get; set; }
        public string UserId { get; set; }
       
        public List<string> StaffIds { get; set; } = new List<string>();
        public List<string> TeacherIds { get; set; } = new List<string>();
        
        public List<string> ParentIds { get; set; } = new List<string>();
      
        public LiveMeeting LiveMeetings { get; set; } = null!;
        public int ParticipantCount => TeacherIds.Count + ParentIds.Count;

    }

}
