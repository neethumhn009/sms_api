using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class TeacherHomeworkNotification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NotificationContent { get; set; } = null!;

        [ForeignKey("TeacherHomeWork")]
        public int HomeworkId { get; set; }
        public virtual Homework Homework { get; set; } = null!; // Navigation property

        public string TeacherId { get; set; } // Navigation property

        public string? ParentId { get; set; }
        public int? studentId { get; set; }
        public virtual Student Student { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;
    }

}
