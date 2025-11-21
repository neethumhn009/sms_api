using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class BroadcastChatMessageDto
    {
        public string SenderId { get; set; } // ID of the user sending the message
        public string Message { get; set; } // Message content
        public List<string> RoleNames { get; set; } // e.g. ["Parent", "Admin"]
        public IFormFile? File { get; set; } // Optional file
        public List<string> RecipientUserIds { get; set; } = new();

    }

}
