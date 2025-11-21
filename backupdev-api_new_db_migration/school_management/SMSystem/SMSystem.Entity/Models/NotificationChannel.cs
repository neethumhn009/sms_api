using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
   public class NotificationChannel
    {
        public int Id { get; set; }
        public string NotificationChannelName { get; set; }
        public string ?UserType { get; set; } // "Parent", "Teacher", "Driver"
        [ForeignKey("Notificationcontrol")]
        public int NotificationId { get; set; }  // Foreign key
   
        public virtual Notificationcontrol Notificationcontrol { get; set; }
    }
}
