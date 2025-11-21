using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface SuggestionReplyInterface
    {
        Task<List<SuggestionReply>> GetAllAsync();
        Task<SuggestionReply?> GetSuggestionReplyByIdAsync(int id);

        Task<SuggestionReply> CreateSuggestionReplyAsync(SuggestionReply _reply);

        Task<SuggestionReply?> UpdateSuggestionReplyAsync(int id, SuggestionReply _reply);

        Task<SuggestionReply?> DeleteSuggestionReplyAsync(int id);
    }
}
