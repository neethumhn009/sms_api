using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.TransportationModels
{
    public class StudentRFID : BaseTimeEntry
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public required string StudentRFIDNumber { get; set; }
        public virtual Student? Student { get; set; }
        public virtual School? School { get; set; }

        public virtual ICollection<DeviceAssignedRFID> DeviceAssignedRFIDs { get; set; } = new List<DeviceAssignedRFID>();

    }
}
