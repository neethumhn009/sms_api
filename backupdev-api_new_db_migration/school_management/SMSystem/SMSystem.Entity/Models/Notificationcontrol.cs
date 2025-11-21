using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace SMSystem.Entity.Models
{
   public class Notificationcontrol
    {
        [Key]
        
        public int NotificationId { get; set; }
        public bool? Enable { get; set; }
        public string NotificationName { get; set; }
        public string? Notificationdescription { get; set; }
        public Boolean? parentnotify { get; set; } = false;
        public Boolean? teachernotify { get; set; } = false;
        public Boolean? drivernotify { get; set; } = false;
        public Boolean? SuperAdminNotify { get; set; } = false;
        public Boolean? Adminnotify { get; set; } = false;
        public Boolean? HrmsAdminNotify { get; set; } = false;
        public Boolean? libraryadminNotify { get; set; } = false;
        public string? Channelsnotification { get; set; }
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public virtual School? School { get; set; }
        public ICollection<NotificationChannel> NotificationChannels { get; set; }
    }
}
