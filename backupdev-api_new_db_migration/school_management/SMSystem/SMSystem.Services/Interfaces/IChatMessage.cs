using Azure.Core;
using SMSystem.Entity.ModelDTO.ChatMessageDto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;

namespace SMSystem.Services.Interfaces
{
    public interface IChatMessage
    {
        Task<SentChatMessageResponseDto> SentChatMessageAsync(SentChatMessageRequestDto sentChatMessageRequestDto);
        Task<List<GroupedChatThreadDto>> GetChatMessageThreadsAsync(string userId, string requestScheme, string requestHost);
        Task<List<GetMessagesByThreadResponseDto>> GetMessagesByThreadAsync(string user1Id, string user2Id, string requestScheme, string requestHost);
        Task<List<ChatMessage>> MarkMessagesAsReadAsync(string senderId, string receiverId);
        Task<int> GetUnreadMessageCountAsync(string userId);
        Task<List<ChatMessage>> SendBroadcastMessageAsync(BroadcastChatMessageDto dto);
        Task<bool> IsUserAvailableAsync(string userId, DateTime utcNow);
        Task<List<Applicationuser>> GetUsersByRolesAsync(List<string> roleNames);
        Task<List<ChatMessageResponseDTO>> GetTeacherChatSummaryAsync(string teacherId, int classId, int divisionId);
        Task<List<GetChatMessageCountResponseDto>> GetChatMessageCountAsync(GetChatMessageCountRequestDto request);
        Task<IEnumerable<UserChatSummaryDTO>> GetAllUsersWithChatSummaryAsync(string currentUserId, int schoolId);
        Task<IEnumerable<UserChatSummaryDTO>> GetAllAdminChatsAsync(string currentUserId, int schoolId);
        Task<IEnumerable<UserChatSummaryDTO>> GetTeacherClassParentsChatSummaryAsync(string currentUserId, int schoolId);
        Task<IEnumerable<UserChatSummaryDTO>> GetAllTeachersChatSummaryAsync(string currentUserId, int schoolId, int? departmentId = null);

    }
}
