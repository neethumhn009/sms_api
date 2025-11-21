using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AdminBroadcastMessageDTO
{
    public class AdminBroadcastMessageRequestDto
    {
        [Required]
        public required string Message { get; set; }

        [Required]
        public required string SentBy { get; set; } // Admin userId or system

        [Required]
        public required string ReceiverRoleId { get; set; } // e.g., "Teacher"

        [Required]
        public required string SchoolId { get; set; }
    }
}