using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveClassTeacherDTO
{
    public class teachermeet
    {
        public int LiveClassTeacherId { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string MeetingTitle { get; set; }
        public string MeetingPassword { get; set; }
        public string MeetingPlatform { get; set; }
        public int SubjectId { get; set; }
        public string Duration { get; set; }
        public DateOnly? MeetingDate { get; set; }
        public TimeOnly? MeetingsTime { get; set; }
        public string MeetingLink { get; set; }
        public string Description { get; set; }
        public List<LiveClassParticipantDTO> Participants { get; set; }
    }
    public class LiveClassParticipantDTO
    {
        public int LiveClassParticipantId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
    }

}
