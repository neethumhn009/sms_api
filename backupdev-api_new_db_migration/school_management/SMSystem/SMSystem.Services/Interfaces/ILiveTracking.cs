using System;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.LiveTrackingDTO;

namespace SMSystem.Services.Interfaces;

public interface ILiveTracking
{
    // Task<List<GetVehiclesLiveLocations>> GetAllVehicleLocations(int schoolId);
    // Task<GetSelectedVehicleDetails> GetSelectedVehicleDetailAsync(int schoolId, int vehicleId);
    Task<object> GetStudentsInVehicleAsync(int busId);
    Task<object> GetVehicleRoutesAsync(int busId);
    Task<object> GetVehicleStaffAsync(int busId);
    Task<object> GetSelectedVehicleCurrentLocationAsync(int vehicleId);
    Task<object> GetVehiclesDetailsAsync(int schoolId);
    Task<object> GetVehiclesWithLocation(int schoolId);

    Task<ApiResult<List<StudentInVehicleDto>>> GetStudentsInVehicleV2Async(int busId, CancellationToken cancellationToken);

    Task<ApiResult<GetVehicleCurrentLocationResponse>> GetSelectedVehicleCurrentLocationV2Async(int vehicleId, CancellationToken cancellationToken);
}
