using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class LiveClassTeacher
    {
        [Key] 
        public int LiveClassTeacherId { get; set; }
        public int? schoolId { get; set; }
        public int? academicyearId { get; set; }

        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public string TeacherId { get; set; }
        public DateOnly? MeetingDate { get; set; }
      
        public TimeOnly? MeetTime { get; set; }
        public string? MeetingTitle { get; set; }
        public string? MeetingPassword {  get; set; }  
        public string? MeetingPlatform { get; set; }
        public int? SubjectId { get; set; }

            
        public string MeetingLink { get; set; }
        public string Description { get; set; }
        public LiveClassStatus LiveClassStatus { get; set; }
        public Class Class { get; set; }
        public Division Division { get; set; }
        public Teacher Teacher { get; set; }
        public Subject Subject { get; set; }
        public School school { get; set; }  
        public AcademicYear academicYear { get; set; }
        public ICollection<LiveClassparticipants> LiveClassparticipants { get; set; }

    }
}
