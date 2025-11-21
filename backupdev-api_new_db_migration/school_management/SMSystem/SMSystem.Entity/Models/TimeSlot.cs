using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class TimeSlot
    {
        [Key]
        public int TimeSlotId { get; set; }
        public string? PeriodName { get; set; }

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        [ForeignKey("AcademicYear")]
        public int AcademicyearId { get; set; }
        public string? Description { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }
        public virtual Class? Class { get; set; }
        
        public virtual School? School { get; set; }
        public virtual AcademicYear? academicyear { get; set; }
        public virtual ICollection<TimeSlotClass> TimeSlotClasses { get; set; } = new List<TimeSlotClass>();

    }
}
