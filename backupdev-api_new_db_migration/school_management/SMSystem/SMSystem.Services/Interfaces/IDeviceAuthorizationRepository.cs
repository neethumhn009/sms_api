using System;
using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IDeviceAuthorizationRepository
    {
        Task<DeviceAuthorizationResponse> DeviceAuthorizationAsync(DeviceAuthorizatioRequest request, CancellationToken cancellationToken);
    }
}