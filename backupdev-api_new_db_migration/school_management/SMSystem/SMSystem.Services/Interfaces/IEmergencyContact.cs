using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IEmergencyContact
    {
        Task<List<EmergencyContact>> GetAllEmergencyContactAsync();
        Task<List<EmergencyContact>> GetEmergencyContactAsyncIdAsync(int studentId);
        Task<EmergencyContact?> CreateEmergencyContactAsync(EmergencyContact emergencyContact);
        Task<EmergencyContact?> UpdateEmergencyContactAsync(int Id, EmergencyContact emergencyContact);
        Task<EmergencyContact?> DeleteEmergencyContactAsync(int Id);
        Task<EmergencyContact?> DeleteEmergencyContactByIdAsync(int Id);

    }

}
