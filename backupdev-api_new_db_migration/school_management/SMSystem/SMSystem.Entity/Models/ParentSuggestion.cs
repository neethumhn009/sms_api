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
    public class ParentSuggestion
    {
        [Key]
        public int SuggestionId {  get; set; }
        [ForeignKey("Recipients")]
        public string Recipient { get; set; }
        public virtual Applicationuser? Recipients { get; set; }
        public string? RecipientName { get; set; }
        public string ?Subject {  get; set; }
        public string Message { get; set; }
        public string ParentId { get; set; }
        public int SchoolId { get; set; }
        public School School { get; set; }
        public string? ParentName { get; set; }
        public string? Attachments { get; set; } = string.Empty;
        public string? feedbacktype { get; set; }
        public feedbackstatus feedbackstatus{get; set; }
        public category? category { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool? IsRead { get; set; } = false;
        [ForeignKey("AcademicYear")]
        public int? AcademicyearId { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
        public Parent Parent { get; set; }
        public string? Reply { get; set; }
        [ForeignKey("Student")]
        public int? StudentId { get; set; }
        public virtual Student? Student { get; set; }

        public ICollection<SuggestionReply> SuggestionReply { get; set; }
        public ICollection<TeacherReply> TeacherReply { get; set; }



    }
}
