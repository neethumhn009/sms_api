using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class DeviceRFIDMapper
    {
        public static GetDeviceRFIDDTO ToGetDeviceRFIDDTO(this DeviceRFID model)
        {
            return new GetDeviceRFIDDTO
            {
                Id = model.Id,
                DeviceId = model.DeviceId,
                DeviceName = model.DeviceManagement?.DeviceId,
                VehicleId = model.VehicleId,
                VehicleName = model.VehicleManagement?.vehicleNumber,
                FileUpload = model.FileUpload,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
            };
        }

        // For Create/Update DTO
        public static DeviceRFID ToCreateDeviceRFIDDTO(this AuthorizeRFIDRequestDto dto)
        {
            return new DeviceRFID
            {
                DeviceId = dto.DeviceId,
                VehicleId = dto.VehicleId,
                CreatedAt = DateTime.UtcNow
            };
        }

        
    }
}
