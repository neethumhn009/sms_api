using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class GetChatMessageCountResponseDto
    {
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public int MessageCount { get; set; }
    }
    public class UserChatSummaryDTO
    {
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public string? LastMessage { get; set; }
        public DateTime? LastMessageTimestamp { get; set; }
        public int UnreadCount { get; set; }
    }

}
