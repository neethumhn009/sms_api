using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SuggestionReplyDTO
{
    public class GetSuggestionReplyDTO
    {
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; }
        public int SuggestionId { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }


    }
}
