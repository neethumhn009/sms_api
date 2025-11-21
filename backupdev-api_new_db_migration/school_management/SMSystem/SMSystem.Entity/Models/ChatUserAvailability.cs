using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    public class ChatUserAvailability
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Applicationuser")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string RoleName { get; set; } = string.Empty;

        // Days stored as JSON or CSV string in DB for simplicity
        // (You can use a separate table if needed)
        public string? Days { get; set; } // e.g. "Monday,Tuesday"

        [Required]
        public TimeSpan FromTime { get; set; }

        [Required]
        public TimeSpan ToTime { get; set; }

        public virtual Applicationuser? User { get; set; }
    }
}

