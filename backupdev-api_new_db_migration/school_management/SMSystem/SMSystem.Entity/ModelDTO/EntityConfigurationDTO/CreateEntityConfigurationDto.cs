using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.EntityConfigurationDTO
{
    public class CreateEntityConfigurationDto
    {
        public EntityTypeEnum EntityType { get; set; }
        public string Prefix { get; set; } = string.Empty;
        public int StartNumber { get; set; }
        public int NumberOfDigits { get; set; }
    }

}
