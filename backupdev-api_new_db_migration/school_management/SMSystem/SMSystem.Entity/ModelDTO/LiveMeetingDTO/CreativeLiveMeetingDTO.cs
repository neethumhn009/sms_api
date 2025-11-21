using SMSystem.Entity.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveMeetingDTO
{
    public class CreateLiveMeetingDTO
    {
        public bool IncludeTeachers { get; set; }
        public bool IncludeParents { get; set; }
        [MaxLength(500, ErrorMessage = "Title cannot exceed 500 characters.")]
        public string? Title { get; set; }
        public DateTime Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string? CreatedBy { get; set; }
        public Status MeetingStatus { get; set; }
        public string? MeetingLink { get; set; }
        public int ClassId { get; set; }

        public int DivisionId { get; set; }
        public int AcademicYearId { get; set; }

        public int SchoolId { get; set; }

        // public List<CreateMeetingParticipantsDTO> Participants { get; set; } = new List<CreateMeetingParticipantsDTO>();

    }
}

