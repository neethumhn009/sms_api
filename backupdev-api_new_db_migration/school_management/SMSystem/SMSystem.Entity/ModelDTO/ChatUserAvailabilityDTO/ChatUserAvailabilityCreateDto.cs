using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatUserAvailabilityDTO
{
    public class ChatUserAvailabilityCreateDto
    {
        public string UserId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public List<string>? Days { get; set; } // can be null or empty
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
    }

}
