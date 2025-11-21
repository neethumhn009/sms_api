using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO
{
    public class SendNotificationDTO
    {
        public string NotificationContent { get; set; } = null!;
        public int HomeworkId { get; set; }
        public string TeacherId { get; set; }
        public string ParentId { get; set; }
    }
}
