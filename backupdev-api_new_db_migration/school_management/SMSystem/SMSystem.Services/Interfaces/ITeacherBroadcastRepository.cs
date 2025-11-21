using System;
using SMSystem.Entity.ModelDTO.BoradCastMessageDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherBroadcastRepository
    {
        Task<String> SendBroadcastMessageAsync(ClassBroadcastMessageRequest request, CancellationToken cancellationToken);
        Task<IEnumerable<ClassBroadcastMessageResponse>> ViewBroadcastMessageAsync(int classId, int divisionId, CancellationToken cancellationToken);
        Task<IEnumerable<ClassBroadcastMessageResponse>> ViewBroadcastMessageByStudentAsync(int studentId, CancellationToken cancellationToken);

    }
}