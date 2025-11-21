using SMSystem.Entity.ModelDTO.LiveMeetingDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{

    public enum Status
    {
        Scheduled = 0,
        Completed = 1,
        Canceled = 2
    }

    public class LiveMeeting
    {
        [Key]
        public int MeetingId { get; set; }
        public bool IncludeTeachers { get; set; }
        public bool IncludeParents { get; set; }

        [Required]
    
        public string? Title { get; set; }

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
        [Required]
        [StringLength(50)]
        public string? MeetingLink { get; set; }

        public string? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public string? ParentId { get; set; }
        public Parent? Parent { get; set; }

        public int? ClassId { get; set; } // No longer [NotMapped]
        public Class Class { get; set; } = null;// Establish relationship with Class
        [NotMapped]
        public string? ClassName { get; set; }
        [NotMapped]
        public string? DivisionName { get; set; }

        public int? DivisionId { get; set; } // No longer [NotMapped]
        public Division Division { get; set; } = null; // Establish relationship with Division

        public int? SchoolId { get; set; }

        [ForeignKey("AcademicYear")]
        public int AcademicYearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        public School? School { get; set; }

        public List<MeetingParticipants> MeetingParticipants { get; set; } = new List<MeetingParticipants>();

        // Validate that EndTime is greater than StartTime
        public ValidationResult ValidateTime()
        {
            if (EndTime <= StartTime)
            {
                return new ValidationResult("EndTime must be later than StartTime.");
            }
            return ValidationResult.Success;
        }
    }
}