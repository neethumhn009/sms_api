using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ParentCommunicationInterface
    {
        Task<List<ParentCommunication>> GetAllParentCommunicationAsync();
        Task<ParentCommunication?> GetParentCommunicationByIdAsync(int id);
        Task<ParentCommunication> CreateParentCommunicationAsync(ParentCommunication ParentCommunication);
        Task<ParentCommunication?> UpdateParentCommunicationAsync(int Id, ParentCommunication ParentCommunication);
        Task<List<ParentCommunication>> GetParentCommunicationByTeacherIdAsync(string teacherId);
        Task<ParentCommunication?> DeleteParentCommunicationAsync(int id);
    }
}
