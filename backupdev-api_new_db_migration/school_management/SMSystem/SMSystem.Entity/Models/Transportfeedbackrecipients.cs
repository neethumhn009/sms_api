using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Transportfeedbackrecipients
    {
        [Key]
        public int Id { get; set; }
      
        [ForeignKey("Recipient")]
        public string RecipientId { get; set; }
        public virtual Applicationuser? Recipient { get; set; }
        public string? RoleId { get; set; }
        public bool? IsRead { get; set; } = false;
        [ForeignKey("transportAdminfeedback")]
        public int feedbackId { get; set; }
        public TransportAdminfeedback transportAdminfeedback { get; set; }
    }
}
