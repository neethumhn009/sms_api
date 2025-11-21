using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.Security;

namespace SMSystem.Services.Repository
{
    public class ParentCommunicationRepository: ParentCommunicationInterface
    {
        
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        // Constructor
        public ParentCommunicationRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ParentCommunication> CreateParentCommunicationAsync(ParentCommunication ParentCommunication)
        {
            var teacher_assign = await _userManager.FindByIdAsync(ParentCommunication.TeacherId);

            if (teacher_assign is null)
            {
                return null;
            }

            var parent_assign = await _userManager.FindByIdAsync(ParentCommunication.ParentId);

            if (parent_assign is null)
            {
                return null;
            }



            await _context.ParentCommunication.AddAsync(ParentCommunication);
            await _context.SaveChangesAsync();

            return ParentCommunication;
        }


        public async Task<List<ParentCommunication>> GetAllParentCommunicationAsync()
        {

            return await _context.ParentCommunication
                .Include(c => c.Teacher)
                .Include(d => d.Parent)
                .ToListAsync();

        }

        public async Task<ParentCommunication?> GetParentCommunicationByIdAsync(int id)
        {
            var stud = await _context.ParentCommunication
                .Include(c => c.Teacher)
                .Include(d => d.Parent)
                .FirstOrDefaultAsync(c => c.CommunicationId == id);

            if (stud == null) return null;

            return stud;

        }

        public async Task<ParentCommunication?> UpdateParentCommunicationAsync(int Id, ParentCommunication ParentCommunication)
        {
            var tcr = await _context.ParentCommunication.FirstOrDefaultAsync(s => s.CommunicationId == Id);

            if (tcr is null) return null;

            tcr.Reply = ParentCommunication.Reply;
            tcr.TeacherId = ParentCommunication.TeacherId;
            tcr.ParentId = ParentCommunication.ParentId;

            await _context.SaveChangesAsync();
            return tcr;

        }
        //public async Task<List<ParentCommunication>> GetParentCommunicationByParentIdAsync(string teacherId)
        //{
        //    // Find the class and division assigned to the teacher
        //    var assignTeacher = await _context.Assignteachers.Include(c => c.Class).ThenInclude(d => d.Divisions)
        //        .FirstOrDefaultAsync(at => at.teacher_id == teacherId);

        //    if (assignTeacher == null)
        //    {
        //        return null; // Or an empty list depending on your requirement
        //    }

        //    // Fetch ParentCommunication belonging to the assigned class and division
        //    var ParentCommunication = await _context.ParentCommunication
        //        .Where(s => s.ClassId == assignTeacher.class_id && s.DivisionId == assignTeacher.div_id)
        //        .ToListAsync();

        //    return ParentCommunication;
        //}
        public async Task<List<ParentCommunication>> GetParentCommunicationByTeacherIdAsync(string parentId)
        {
            var ParentCommunication = await _context.ParentCommunication
         .Include(s => s.Teacher)
         .Include(s => s.Parent)
         .Where(s => s.ParentId == parentId)
         .ToListAsync();

            return ParentCommunication;
        }
        public async Task<ParentCommunication?> DeleteParentCommunicationAsync(int id)
        {
            var tcr = await _context.ParentCommunication.FirstOrDefaultAsync(c => c.CommunicationId == id);
            if (tcr is null) return null;

            _context.ParentCommunication.Remove(tcr);
            await _context.SaveChangesAsync();
            return tcr;

        }
    }
}
