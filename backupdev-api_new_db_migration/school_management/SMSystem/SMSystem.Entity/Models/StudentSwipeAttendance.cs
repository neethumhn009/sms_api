using System.ComponentModel.DataAnnotations.Schema;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    [Table("StudentSwipeAttendance")]
    public class StudentSwipeAttendance
    {
        public int Id { get; set; }
        [ForeignKey("Student")]
        public int StudentId { get; set; }

        public DateTime Date { get; set; } // attendance date
        public DateTime SwipeTime { get; set; } // time of swipe
        public SwipeType SwipeType { get; set; } // "In" or "Out"
        public AttendanceStatus Status { get; set; } // attendance status (e.g., Present, Absent, Late)
        public AtteandanceType AtteandanceType { get; set; }
        public string? Reason { get; set; } // reason for absence or late
        public bool IsDeleted { get; set; } = false;
        public virtual Student? Student { get; set; }
    }

    public enum AtteandanceType
    {
        Automated,
        Manual
    }
}