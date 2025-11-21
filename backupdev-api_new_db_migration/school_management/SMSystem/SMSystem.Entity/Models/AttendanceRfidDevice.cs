using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class AttendanceRfidDevice : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }
        public required string Location { get; set; }
        public required string DeviceId { get; set; }
        public bool Status { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public School? School { get; set; }

    }
}