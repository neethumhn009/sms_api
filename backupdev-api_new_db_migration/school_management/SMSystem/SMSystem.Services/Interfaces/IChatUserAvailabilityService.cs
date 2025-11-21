using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.ChatUserAvailabilityDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IChatUserAvailabilityService
    {
        Task<ChatUserAvailabilityResponseDto> AddAvailabilityAsync(ChatUserAvailabilityCreateDto dto);
        Task<List<ChatUserAvailabilityResponseDto>> GetAvailabilityByUserAsync(string userId);
        Task<ChatUserAvailabilityResponseDto> UpdateAvailabilityAsync(ChatUserAvailabilityUpdateDto dto);

    }
}
