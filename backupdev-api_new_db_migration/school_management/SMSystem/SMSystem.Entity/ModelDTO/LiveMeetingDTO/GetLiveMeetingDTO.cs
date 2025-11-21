using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveMeetingDTO
{
    public class GetLiveMeetingDTO
    {
        public int MeetingId { get; set; }
        public bool IncludeTeachers { get; set; } // new property for Teacher checkbox
        public bool IncludeParents { get; set; }  // new property for Parent checkbox
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; }

        public string Title { get; set; }
        public DateTime Date { get; set; } 
        public TimeOnly StartTime { get; set; }    
        public TimeOnly EndTime { get; set; }

        public string? CreatedBy { get; set; }
        public string MeetingLink { get; set; }
        public Status MeetingStatus { get; set; }
        public int? SchoolId { get; set; }
        public int AcademicYearId { get; set; }


        public List<GetMeetingParticipantsDTO> Participants { get; set; } = new List<GetMeetingParticipantsDTO>();
    }

  
}