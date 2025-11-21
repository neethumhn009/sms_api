using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class GetChatMessageCountRequestDto
    {
        public string ReceiverId { get; set; } = string.Empty;
        public List<string> SenderIds { get; set; } = new();
    }
}
