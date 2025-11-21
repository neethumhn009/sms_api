using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.EntityConfigurationDTO
{
    public class UpdateEntityConfigurationDto
    {
        public int Id { get; set; }
        public string Prefix { get; set; } = string.Empty;
        public int StartNumber { get; set; }
        public int NumberOfDigits { get; set; }
    }
}
