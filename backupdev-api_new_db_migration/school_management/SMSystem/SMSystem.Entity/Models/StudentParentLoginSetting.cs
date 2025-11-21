using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
   public class StudentParentLoginSetting
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }  // Navigation

        public bool SendLoginCredentials { get; set; }   // Whether to send credentials
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public NotificationOption NotifyBy { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
