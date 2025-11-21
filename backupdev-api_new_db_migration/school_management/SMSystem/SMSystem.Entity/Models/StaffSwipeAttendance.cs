using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    [Table("StaffSwipeAttendance", Schema ="HRMS")]
    public class StaffSwipeAttendance:BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Applicationuser")]
        public required string UserId { get; set; }
        public DateTime Date { get; set; } // attendance date
        public DateTime SwipeTime { get; set; } // time of swipe
        public SwipeType SwipeType { get; set; } // "In" or "Out"
        public required AttendanceStatus Status { get; set; } // attendance status (e.g., Present, Absent, Late)
        public AtteandanceType AtteandanceType { get; set; }
        public string? Reason { get; set; } // reason for absence or late
        public bool IsDeleted { get; set; } = false;

        public virtual Applicationuser? Applicationuser { get; set; }
    }
}