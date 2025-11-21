using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface TeacherCommunicationInterface
    {
        Task<List<TeacherCommunication>> GetAllTeacherCommunicationAsync();
        Task<TeacherCommunication?> GetTeacherCommunicationByIdAsync(int id);
        Task<TeacherCommunication> CreateTeacherCommunicationAsync(TeacherCommunication TeacherCommunication);
        Task<TeacherCommunication?> UpdateTeacherCommunicationAsync(int Id, TeacherCommunication TeacherCommunication);
        Task<List<TeacherCommunication>> GetTeacherCommunicationByParentIdAsync(string parentId);
        Task<TeacherCommunication?> DeleteTeacherCommunicationAsync(int id);
    }
}
