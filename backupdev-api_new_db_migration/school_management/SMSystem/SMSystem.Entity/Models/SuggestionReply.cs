
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class SuggestionReply
    {
        [Key]
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        [ForeignKey("Suggestion")]
        public int SuggestionId { get; set; }
        public virtual ParentSuggestion Suggestion { get; set; }
    }
}
