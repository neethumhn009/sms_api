using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class AdminSuggestionReply
    {
        [Key]
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("AdminSuggestion")]
        public int SuggestionId { get; set; }
        public virtual Adminsuggestion AdminSuggestion { get; set; }
    }
}
