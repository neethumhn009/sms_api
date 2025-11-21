using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AttendanceDeviceDTO
{
    public class AttendanceDeviceCreateRequest
    {
        [Required]
        public required string Location { get; set; }
        [Required]
        public required string DeviceId { get; set; }
        [Required]
        public int SchoolId { get; set; }
    }
}