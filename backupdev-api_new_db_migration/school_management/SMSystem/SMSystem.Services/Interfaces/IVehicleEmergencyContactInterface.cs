using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IVehicleEmergencyContactInterface 
    {
        Task<VehicleEmergencyContact> CreateAsync(VehicleEmergencyContact contact);
        Task<VehicleEmergencyContact?> GetByIdAsync(int id);
        Task<IEnumerable<VehicleEmergencyContact>> GetAllAsync(int schoolId);
        Task<VehicleEmergencyContact?> UpdateAsync(VehicleEmergencyContact contact);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNumberAsync(string number, int schoolId);
        Task<bool> ExistsByNumberAsync(string number, int schoolId, int? excludeId = null);


    }
}
