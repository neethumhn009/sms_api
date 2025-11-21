using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    [Table("AttendanceDevices", Schema = "dbo")]
    public class AttendanceDevice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public required string Location { get; set; }

        [Required]
        [StringLength(100)]
        public required string DeviceId { get; set; }

        public bool Status { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        [ForeignKey("School")]
        public int SchoolId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? LastModifiedDate { get; set; }

        // Navigation properties
        public virtual School? School { get; set; }
    }
}
