using System;
using SMSystem.Entity.ModelDTO.AdminBroadcastMessageDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IAdminBroadcastMessageRepository
    {
        Task<string> AddMessageAsync(AdminBroadcastMessage message, CancellationToken cancellationToken);
        Task<IEnumerable<AdminBroadcastMessageResponseDto>> GetMessagesForRoleAsync(string roleId, string schoolId, CancellationToken cancellationToken);

    }
}