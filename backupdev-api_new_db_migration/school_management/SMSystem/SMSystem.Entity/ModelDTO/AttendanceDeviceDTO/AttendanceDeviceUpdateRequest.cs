using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AttendanceDeviceDTO
{
    public class AttendanceDeviceUpdateRequest
    {

        [Required]
        public int Id { get; set; }
        [Required]
        public required string Location { get; set; }
        [Required]
        public required string DeviceId { get; set; }
    }
}