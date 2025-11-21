using System;

namespace SMSystem.Entity.ModelDTO.AdminBroadcastMessageDTO
{
    public class AdminBroadcastMessageResponseDto
    {
        public int Id { get; set; }
        public required string Message { get; set; }
        public required string SentBy { get; set; }
        public required string Time { get; set; } // formatted like 7:16 AM
    }
}