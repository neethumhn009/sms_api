using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatUserAvailabilityDTO
{
    public class ChatUserAvailabilityUpdateDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string RoleName { get; set; }
        public List<string> Days { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
    }
}
