using SMSystem.Entity.ModelDTO.DeviceManagementDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;


namespace SMSystem.Services.Mappers
{
    public static class DeviceManagementMapper
    {
        public static GetDeviceManagementDTO ToGetDeviceManagementDTO(this DeviceManagement AuthDTO)
        {

            return new GetDeviceManagementDTO
            {
                Id = AuthDTO.Id,
                DeviceId = AuthDTO.DeviceId,
                SchoolId = AuthDTO.SchoolId,
                VehicleId = AuthDTO.VehicleId,
                VehicleCode = AuthDTO.vehicles?.vehicleNumber ?? "Unknown",
                Model =AuthDTO.Model,
                IMEI = AuthDTO.IMEI,
                SimNumber = AuthDTO.SimNumber,
                SlNo = AuthDTO.SlNo,
            };
        }
        public static DeviceManagement ToCreateDeviceManagementDTO(this CreateDeviceManagementDTO authDTO)
        {

            return new DeviceManagement
            {
                DeviceId = authDTO.DeviceId,
                SchoolId = authDTO.SchoolId,
                VehicleId = authDTO.VehicleId,
                Model = authDTO.Model,
                IMEI = authDTO.IMEI,
                SimNumber = authDTO.SimNumber,
                SlNo= authDTO.SlNo,
            };
        }
    }
}
