using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveClassTeacherDTO
{
    public class LiveClassDetailsDTO
    {
        public int LiveClassTeacherId { get; set; }
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string SubjectName { get; set; }
        public DateOnly? MeetingDate { get; set; }
        public TimeOnly? MeetTime { get; set; }
        public string? MeetingTitle { get; set; }
        public string? MeetingLink { get; set; }
        public string? MeetingPlatform { get; set; }
        public string? Duration { get; set; }
        public LiveClassStatus Status { get; set; }
    }

    public class StudentLiveClassDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public List<LiveClassDetailsDTO> Meetings { get; set; }
    }
}

