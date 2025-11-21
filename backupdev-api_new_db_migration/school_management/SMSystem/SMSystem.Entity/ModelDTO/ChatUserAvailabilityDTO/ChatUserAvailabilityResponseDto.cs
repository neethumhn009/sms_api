using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatUserAvailabilityDTO
{
    public class ChatUserAvailabilityResponseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public List<string>? Days { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
    }
}
