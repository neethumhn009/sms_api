using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.Models
{
   public class Adminsuggestion
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Recipient")]
        public required string RecipientId { get; set; }
        public virtual Applicationuser? Recipient { get; set; }
       
       

        public string AdminId { get; set; }
        
        public required string? Subject { get; set; }

        public required string Message { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        [ForeignKey("AcademicYear")]
        public int? AcademicyearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public virtual School School { get; set; }
        public category? category { get; set; }
        public bool? IsRead { get; set; } = false;
        //public string? Reply { get; set; }
        public virtual ICollection<AdminSuggestionReply> AdminSuggestionReplies { get; set; }
        [ForeignKey("Student")]
        public int? studentId { get; set; }
        public virtual Student Student { get; set; }

    }
}
