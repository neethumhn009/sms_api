using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.ChatMessageDto;

namespace SMSystem.Services.Interfaces
{
    public interface IDriverChatMessageRepository
    {
        Task<SentChatMessageResponseDto> SentChatMessageAsync(SentChatMessageRequestDto sentChatMessageRequestDto);
    }
}
