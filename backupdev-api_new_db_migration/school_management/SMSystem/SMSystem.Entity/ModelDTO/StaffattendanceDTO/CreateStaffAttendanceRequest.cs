using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StaffAttendanceDTO
{
    public class CreateStaffAttendanceRequest
    {
        [Required]
        public required string UserId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public DateTime SwipeTime { get; set; }
        
        public SwipeType SwipeType { get; set; }
        
        public AttendanceStatus Status { get; set; }
        
        public AtteandanceType AtteandanceType { get; set; }
        
        public string? Reason { get; set; }
    }
}
