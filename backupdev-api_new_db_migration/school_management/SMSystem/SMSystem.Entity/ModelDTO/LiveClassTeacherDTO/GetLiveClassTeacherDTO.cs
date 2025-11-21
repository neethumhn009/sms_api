using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveClassTeacherDTO
{
    public class GetLiveClassTeacherDTO
    {
        public int LiveClassTeacherId { get; set; }
        public int schoolId { get; set; }
        public int academicyearId { get; set; }
        public string? MeetingTitle { get; set; }
        public string? MeetingPassword { get; set; }
        public string TeacherId { get; set; }
        public string MeetingPlatform { get; set; }
        //public int SubjectId { get; set; }
        //public string? duration { get; set; }
        public DateOnly MeetingDate { get; set; }
        public TimeOnly? MeetingsTime { get; set; }
        public string MeetingLink { get; set; }
        public string Description { get; set; }
        
        public int ClassId { get; set; }
        public string? className { get; set; }
        public int divisionId { get; set; }
        public string? divisionName { get; set; }
        //public List<participantsInfodto> Participants { get; set; }
    }
    public class participantsInfodto
    {
        public int liveclassparticipantId { get; set; }
        public int studentid { get; set; }
        public string studentName { get; set; }
    }
}
