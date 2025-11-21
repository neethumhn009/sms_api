using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveMeetingDTO
{
    public class CreateByClassLiveMeetingDTO
    {
        public bool IncludeTeachers { get; set; } 
        public bool IncludeParents { get; set; }  
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }


        [Required]
        [StringLength(50)]
        public string? CreatedBy { get; set; }

        [Required]
        public Status MeetingStatus { get; set; }

        public string? MeetingLink { get; set; }

       // public string TeacherId { get; set; }
       
      //  public string ParentId { get; set; }
      
        //public int? ClassId { get; set; } // nullable for staff and teachers
       
        //public int? DivisionId { get; set; } // nullable for staff and teachers
       
        public int? SchoolId { get; set; }
        public int AcademicYearId { get; set; }





        //public List<MeetingParticipants> MeetingParticipants { get; set; } = new List<MeetingParticipants>();

        // Validate that EndTime is greater than StartTime
        public ValidationResult ValidateTime()
        {
            if (EndTime <= StartTime)
            {
                return new ValidationResult("EndTime must be later than StartTime.");
            }
            return ValidationResult.Success;
        }
        public class LiveMeetingDto
        {
            public int MeetingId { get; set; }
            public string Title { get; set; }
            public DateTime Date { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
            public string Participants { get; set; } = string.Empty;
            public string meetinglink { get; set; }
            public string? ClassName { get; set; }
            public string? DivisionName { get; set; }
        }


    }
}

