using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class GetChatMessageThreadsResponseDto
    {
        public string ConversationPartnerId { get; set; }
        public string CoversationPartnerName { get; set; }
        public string? ConversationPartnerImage {  get; set; }
        public string? LastMessage { get; set; }
        public string? LastAttachmentUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public string TimeStamp { get; set; }
        public string ConversationPartnerRole { get; set; }
        public string LastMessageSenderId { get; set; }
        public int UnreadCount { get; set; }
        public int? Relationship { get; set; }

    }
    public class GroupedChatThreadDto
    {
        public string Role { get; set; }
        public List<GetChatMessageThreadsResponseDto> Threads { get; set; }
    }

    public class MarkMessagesAsReadDto
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
    }
    public class ChatMessageResponseDTO
    {
        public string senderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        public string? LastMessage { get; set; }
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
    }

}
