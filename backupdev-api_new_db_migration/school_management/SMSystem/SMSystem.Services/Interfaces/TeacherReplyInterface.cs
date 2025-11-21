using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface TeacherReplyInterface
    {
        Task<List<TeacherReply>> GetAllAsync();
        Task<TeacherReply?> GetTeacherReplyByIdAsync(int id);

        Task<TeacherReply> CreateTeacherReplyAsync(TeacherReply _reply);

        Task<TeacherReply?> UpdateTeacherReplyAsync(int id, TeacherReply _reply);

        Task<TeacherReply?> DeleteTeacherReplyAsync(int id);
    }
}
