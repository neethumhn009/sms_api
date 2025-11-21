using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentSuggestionDTO
{
    public class SuggestionReplyDTO
    {
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
