using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.TransportationModels
{
    public class BusJourneyConfig
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public TimeSpan MorningFromTime { get; set; }

        [Required]
        public TimeSpan MorningToTime { get; set; }

        [Required]
        public TimeSpan EveningFromTime { get; set; }

        [Required]
        public TimeSpan EveningToTime { get; set; }
        public string? Days { get; set; } // e.g. "Monday,Tuesday"

        [Required]
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public virtual School? School { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
