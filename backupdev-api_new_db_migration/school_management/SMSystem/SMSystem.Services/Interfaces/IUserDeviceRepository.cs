using System;

namespace SMSystem.Services.Interfaces
{
    public interface IUserDeviceRepository
    {
        Task TrackDeviceAsync(string userId, string deviceId, CancellationToken cancellationToken);
        Task<bool> IsDeviceRegisteredAsync(string userId, string deviceId, CancellationToken cancellationToken);
    }
}