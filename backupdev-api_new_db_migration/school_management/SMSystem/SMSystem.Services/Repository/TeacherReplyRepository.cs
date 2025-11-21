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
    public class TeacherReplyRepository: TeacherReplyInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ParentSuggestionInterface _parentSuggestion;


        // Constructor
        public TeacherReplyRepository(ApplicationDbContext context, ParentSuggestionInterface parents)
        {
            _context = context;
            _parentSuggestion = parents;
        }


        public async Task<TeacherReply> CreateTeacherReplyAsync(TeacherReply _TeacherReply)
        {
            await _context.TeacherReply.AddAsync(_TeacherReply);
            await _context.SaveChangesAsync();
            return _TeacherReply;
        }

        public async Task<TeacherReply?> DeleteTeacherReplyAsync(int id)
        {
            var sub = await _context.TeacherReply.FirstOrDefaultAsync(c => c.ReplyId == id);
            if (sub is null) return null;

            _context.TeacherReply.Remove(sub);
            await _context.SaveChangesAsync();
            return sub;

        }

        public async Task<List<TeacherReply>> GetAllAsync()
        {

            return await _context.TeacherReply
                .Include(e => e.ParentSuggestion)
                .ToListAsync();


        }

        public async Task<TeacherReply?> GetTeacherReplyByIdAsync(int id)
        {
            var sub = await _context.TeacherReply
                .Include(e => e.ParentSuggestion)
                .FirstOrDefaultAsync(c => c.ReplyId == id);

            if (sub == null) return null;

            return sub;

        }

        public async Task<TeacherReply?> UpdateTeacherReplyAsync(int id, TeacherReply _TeacherReply)
        {
            var sug = await _context.TeacherReply.FirstOrDefaultAsync(c => c.ReplyId == id);
            if (sug is null) return null;
            sug.Reply = _TeacherReply.Reply;
            sug.SuggestionId = _TeacherReply.SuggestionId;

            await _context.SaveChangesAsync();

            return sug;

        }
    }
}
