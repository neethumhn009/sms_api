using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    /// <summary>
    /// Universal device tracking table for all user types
    /// This works alongside existing TeacherDevice and ParentDevice tables
    /// </summary>
    public class UserDevice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string DeviceId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Applicationuser User { get; set; }
    }
}
