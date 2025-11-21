using SMSystem.Entity.Models.Shared;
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
   public class TransportAdminfeedback
    {
        [Key]
        public int Id { get; set; }
       
           public string transportadminId { get; set; }
       
        public transportfeedbackcategory transcategory { get; set; }
        [ForeignKey("AcademicYear")]
        public int? AcademicyearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public virtual School School { get; set; }
        public required string Message { get; set; }


        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Transportfeedbackrecipients> Transportfeedbackrecipients { get; set; }
    }
}
