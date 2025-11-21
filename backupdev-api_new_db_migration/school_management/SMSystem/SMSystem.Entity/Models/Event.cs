using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        public string Title { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public TimeOnly? EndTime { get; set; } // ⏰ Optional End Time
        public string Description { get; set; }
        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }

    }
}
