using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.VerifyDTO
{
    public class VerifyUserFieldsDto
    {
        public string UserId { get; set; } = string.Empty;
        public List<string> FieldNames { get; set; } = new();
        public bool IsVerified { get; set; }
    }
}
