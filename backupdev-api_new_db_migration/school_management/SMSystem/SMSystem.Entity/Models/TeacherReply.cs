using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class TeacherReply
    {
        [Key]
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int SuggestionId { get; set; }
        public ParentSuggestion ParentSuggestion { get; set; }
    }
}
