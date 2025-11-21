using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetBirthdayMessageDTO
    {
        public string Message { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
    }
}
