using SMSystem.Entity.ModelDTO.TeacherReplyDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TeacherReplyMapper
    {
        public static GetTeacherReplyDTO ToGetTeacherReplyDTO(this TeacherReply TeacherReplyDTO)
        {

            return new GetTeacherReplyDTO
            {
                ReplyId = TeacherReplyDTO.ReplyId,
                Reply = TeacherReplyDTO.Reply,
                CreatedDate = TeacherReplyDTO.CreatedDate,
                SuggestionId = TeacherReplyDTO.SuggestionId,
                Subject = TeacherReplyDTO.ParentSuggestion?.Subject ?? string.Empty,
                Message = TeacherReplyDTO.ParentSuggestion?.Message ?? string.Empty,


            };
        }
        public static TeacherReply ToCreateTeacherReplyDTO(this CreateTeacherReplyDTO TeacherReplyDTO)
        {

            return new TeacherReply
            {
                Reply = TeacherReplyDTO.Reply,
                SuggestionId = TeacherReplyDTO.SuggestionId,

            };
        }
    }
}
