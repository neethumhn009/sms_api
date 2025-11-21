using SMSystem.Entity.Models;


namespace SMSystem.Services.Interfaces
{
    public interface DeviceManagementInterface
    {
        Task<List<DeviceManagement>> GetAllAsync(int schoolId);
        Task<DeviceManagement?> GetDeviceManagementByIdAsync(int id);
        Task<DeviceManagement> CreateDeviceManagementAsync(DeviceManagement _DeviceManagement);
        Task<DeviceManagement?> UpdateDeviceManagementAsync(int id, DeviceManagement _DeviceManagement);
        Task<string?> DeleteDeviceManagementAsync(int id);
    }
}
