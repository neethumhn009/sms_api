using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required]
        public string Comment { get; set; }

        public int Rating { get; set; } // 1 to 5 stars

        [Required]
        public int SurveyId { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        // Navigation Property
        public Survey Survey { get; set; }
    }
}
