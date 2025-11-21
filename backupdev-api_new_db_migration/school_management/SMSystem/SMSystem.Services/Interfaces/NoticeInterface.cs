using SMSystem.Entity.ModelDTO.NoticeDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface NoticeInterface
    {
        Task<List<Notice>> GetAllAsync(int schoolId, int? academicYearId = null);
        Task<Notice?> GetNoticeByIdAsync(int id);
        Task<List<Notice?>> GetNoticeByRoleAsync(string id);
        Task<Notice?> CreateNoticeAsync(CreateNoticeDTO notice);
        Task<Notice> UpdateNoticeAsync(int Id, UpdateNoticeDto notice);
        Task<Notice> DeleteNoticeAsync(int id);
        Task<List<Notice>> GetNoticeForTeacherAsync(string teacherId, string teahcerRole);
        Task<List<Notice>> GetNoticeForParentAsync(string studentId, string parentId, DateOnly? startDate = null, DateOnly? endDate = null);
        Task<string?> PublishNoticeAsync(int noiceId, int schoolId, bool status);
        Task<List<Notice>> GetAllAsyncadded(int schoolId, string createdbyId,int? academicYearId = null);
        Task<List<NoticeResponseDTO>> GetNoticesByTeacherAsync(string teacherId, int academicyearId);
        Task<List<TeacherNoticeDTO>> GetNoticesForTeacherAsync(string teacherId, int academicYearId);
        Task<NoticeHomeworkCountResponse> GetNoticeAndHomeworkCountAsync(int studentId, string parentId);
    
}
}
