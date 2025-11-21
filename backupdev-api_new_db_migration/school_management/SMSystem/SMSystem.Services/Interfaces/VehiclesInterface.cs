using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface VehiclesInterface
    {
        Task<VehicleManagement?> CreatevehiclesAsync(VehicleManagement vehicle, string? driverId, string? caretakerId);


       Task<List<VehicleManagement>> GetAllVehiclesAsync(int schoolId);
        Task<List<VehicleManagement>>GetAllvehiclesbystatus(int schoolId);
        Task<VehicleManagement?> GetVehicleByIdAsync(int id);
        Task<VehicleManagement?> DeleteVehicleAsync(int vehicleId);
        Task<VehicleDocumentStatusDTO?> GetVehicleDocumentStatusAsync(int vehicleId);
        Task<List<VehicleDocumentStatusDTO>> SearchVehiclesAsync(string? vehicleCode, int? seatCapacity);
        Task<VehicleManagement?> UpdateVehicleAsync(int vehicleId, VehicleManagement updatedVehicle, string? driverId, string? caretakerId);
        Task<VehicleDetailsDTO> GetVehicleDetailsByStudentIdAsync(int studentId);

    }
}
