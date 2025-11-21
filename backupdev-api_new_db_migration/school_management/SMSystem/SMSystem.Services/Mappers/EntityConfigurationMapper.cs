using SMSystem.Entity.ModelDTO.EntityConfigurationDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class EntityConfigurationMapper
    {
        public static EntityConfigurationDto ToDto(EntityConfiguration entity)
        {
            return new EntityConfigurationDto
            {
                Id = entity.Id,
                EntityType = entity.EntityType,
                Prefix = entity.Prefix,
                StartNumber = entity.StartNumber,
                NumberOfDigits = entity.NumberOfDigits
            };
        }

        public static EntityConfiguration ToEntity(CreateEntityConfigurationDto dto)
        {
            return new EntityConfiguration
            {
                EntityType = dto.EntityType,
                Prefix = dto.Prefix,
                StartNumber = dto.StartNumber,
                NumberOfDigits = dto.NumberOfDigits
            };
        }

        public static void UpdateEntity(EntityConfiguration entity, UpdateEntityConfigurationDto dto)
        {
            entity.Prefix = dto.Prefix;
            entity.StartNumber = dto.StartNumber;
            entity.NumberOfDigits = dto.NumberOfDigits;
        }
    }
}
