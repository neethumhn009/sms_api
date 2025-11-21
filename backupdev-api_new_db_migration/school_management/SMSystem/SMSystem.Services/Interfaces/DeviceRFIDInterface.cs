using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface DeviceRFIDInterface
    {
        Task<List<DeviceRFID>> GetAllAsync();
        Task<DeviceRFID?> GetDeviceRFIDByIdAsync(int id);
        Task<DeviceRFID> CreateDeviceRFIDAsync(DeviceRFID _DeviceRFID);
        Task<DeviceRFID?> UpdateDeviceRFIDAsync(int id, DeviceRFID _DeviceRFID);
        Task<string?> DeleteDeviceRFIDAsync(int id);
        Task<AuthorizeRFIDResponseDto> AuthorizeRFIDsAsync(AuthorizeRFIDRequestDto request, List<string> rfidNumbers);
        Task<object> DeAuthorizeRFIDsAsync(DeAuthorizeRFIDRequestDto request, List<string> rfidNumbers);
        Task<object> CheckRFIDStatusAsync(CheckRFIDStatusRequestDto request, List<string> rfidNumbers);
        Task<List<StudentRFIDStatusDto>> GetAllRfidAsync();




    }
}
