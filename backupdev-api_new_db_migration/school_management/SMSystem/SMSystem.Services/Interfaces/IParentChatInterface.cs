using SMSystem.Entity.ModelDTO.ParentChatDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IParentChatInterface
    {
        Task<ParentChat> SendMessageAsync(ParentChat message);
        Task<IEnumerable<TeacherMessageResponseDTO>> GetMessagesForTeacherAsync(string teacherId, string requestScheme, string requestHost);
        Task<ParentTeacherMessagesReponseDto> GetParentTeacherMessagesAsync(string teacherId, string parentId, string requestScheme, string requestHost);
    }
}
