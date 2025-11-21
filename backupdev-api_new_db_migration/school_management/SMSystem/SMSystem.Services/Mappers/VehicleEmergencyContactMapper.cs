using SMSystem.Entity.ModelDTO.VehicleEmergencyContactDTO;
using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class VehicleEmergencyContactMapper
    {
        public static VehicleEmergencyContact ToCreateVehicleEmergencyContactDto(CreateVehicleEmergencyContactDto dto)
        {
            return new VehicleEmergencyContact
            {
                Name = dto.Name,
                Number = dto.Number,
                IsSOS = dto.IsSOS,
                SchoolId = dto.SchoolId,
                IsDeleted = false
            };
        }

        public static void ToUpdateVehicleEmergencyContactDto(VehicleEmergencyContact entity, UpdateVehicleEmergencyContactDto dto)
        {
            entity.Name = dto.Name;
            entity.Number = dto.Number;
            entity.SchoolId = dto.SchoolId;
            entity.IsSOS = dto.IsSOS;
        }

        public static GetVehicleEmergencyContactDto ToGetVehicleEmergencyContactDto(VehicleEmergencyContact entity)
        {
            return new GetVehicleEmergencyContactDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Number = entity.Number,
                SchoolId = entity.SchoolId,
                SchoolName = entity.School.SchoolName,
                IsSOS = entity.IsSOS
            };
        }
    }
}
