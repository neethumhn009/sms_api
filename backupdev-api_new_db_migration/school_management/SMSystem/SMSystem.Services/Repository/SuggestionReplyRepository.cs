using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class SuggestionReplyRepository:SuggestionReplyInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ParentSuggestionInterface _parentSuggestion;


        // Constructor
        public SuggestionReplyRepository(ApplicationDbContext context, ParentSuggestionInterface parents )
        {
            _context = context; 
            _parentSuggestion = parents;
        }


        public async Task<SuggestionReply> CreateSuggestionReplyAsync(SuggestionReply _SuggestionReply)
        {
            await _context.SuggestionReply.AddAsync(_SuggestionReply);
            await _context.SaveChangesAsync();
            return _SuggestionReply;
        }

        public async Task<SuggestionReply?> DeleteSuggestionReplyAsync(int id)
        {
            var sub = await _context.SuggestionReply.FirstOrDefaultAsync(c => c.ReplyId == id);
            if (sub is null) return null;

            _context.SuggestionReply.Remove(sub);
            await _context.SaveChangesAsync();
            return sub;

        }

        public async Task<List<SuggestionReply>> GetAllAsync()
        {

            return await _context.SuggestionReply
                .Include(e => e.Suggestion)
                .ToListAsync();


        }

        public async Task<SuggestionReply?> GetSuggestionReplyByIdAsync(int id)
        {
            var sub = await _context.SuggestionReply
                .Include(e => e.Suggestion)
                .FirstOrDefaultAsync(c => c.ReplyId == id);

            if (sub == null) return null;

            return sub;

        }

        public async Task<SuggestionReply?> UpdateSuggestionReplyAsync(int id, SuggestionReply _SuggestionReply)
        {
            var sug = await _context.SuggestionReply.FirstOrDefaultAsync(c => c.ReplyId == id);
            if (sug is null) return null;
            sug.Reply = _SuggestionReply.Reply;
            sug.SuggestionId = _SuggestionReply.SuggestionId;

            await _context.SaveChangesAsync();

            return sug;

        }
  

    }
}
