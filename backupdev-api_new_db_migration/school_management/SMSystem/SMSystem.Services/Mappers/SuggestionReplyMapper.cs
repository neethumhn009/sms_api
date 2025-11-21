using SMSystem.Entity.ModelDTO.SuggestionReplyDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SuggestionReplyMapper
    {
        public static GetSuggestionReplyDTO ToGetSuggestionReplyDTO(this SuggestionReply SuggestionReplyDTO)
        {

            return new GetSuggestionReplyDTO
            {
                ReplyId = SuggestionReplyDTO.ReplyId,
                Reply   = SuggestionReplyDTO.Reply,
                CreatedDate = SuggestionReplyDTO.CreatedDate,
                SuggestionId = SuggestionReplyDTO.SuggestionId,
             


            };
        }
        public static SuggestionReply ToCreateSuggestionReplyDTO(this CreateSuggestionReplyDTO SuggestionReplyDTO)
        {

            return new SuggestionReply
            {
                Reply = SuggestionReplyDTO.Reply,
                SuggestionId = SuggestionReplyDTO.SuggestionId,

            };
        }
    }
}
