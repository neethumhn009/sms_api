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
    public class TeacherCommunicationRepository: TeacherCommunicationInterface
    {
        
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        // Constructor
        public TeacherCommunicationRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<TeacherCommunication> CreateTeacherCommunicationAsync(TeacherCommunication TeacherCommunication)
        {
            var teacher_assign = await _userManager.FindByIdAsync(TeacherCommunication.TeacherId);

            if (teacher_assign is null)
            {
                return null;
            }
            var parent_assign = await _userManager.FindByIdAsync(TeacherCommunication.ParentId);

            if (parent_assign is null)
            {
                return null;
            }

            await _context.TeacherCommunication.AddAsync(TeacherCommunication);
            await _context.SaveChangesAsync();

            return TeacherCommunication;
        }


        public async Task<List<TeacherCommunication>> GetAllTeacherCommunicationAsync()
        {

            return await _context.TeacherCommunication
                .Include(c => c.Teacher)
                .Include(d => d.Parent)
                .ToListAsync();

        }

        public async Task<TeacherCommunication?> GetTeacherCommunicationByIdAsync(int id)
        {
            var stud = await _context.TeacherCommunication
                .Include(c => c.Teacher)
                .Include(d => d.Parent)
                .FirstOrDefaultAsync(c => c.CommunicationId == id);

            if (stud == null) return null;

            return stud;

        }

        public async Task<TeacherCommunication?> UpdateTeacherCommunicationAsync(int Id, TeacherCommunication TeacherCommunication)
        {
            var tcr = await _context.TeacherCommunication.FirstOrDefaultAsync(s => s.CommunicationId == Id);

            if (tcr is null) return null;

            tcr.Reply = TeacherCommunication.Reply;
            tcr.TeacherId = TeacherCommunication.TeacherId;
            tcr.ParentId = TeacherCommunication.ParentId;

            await _context.SaveChangesAsync();
            return tcr;

        }
        //public async Task<List<TeacherCommunication>> GetTeacherCommunicationByParentIdAsync(string teacherId)
        //{
        //    // Find the class and division assigned to the teacher
        //    var assignTeacher = await _context.Assignteachers.Include(c => c.Class).ThenInclude(d => d.Divisions)
        //        .FirstOrDefaultAsync(at => at.teacher_id == teacherId);

        //    if (assignTeacher == null)
        //    {
        //        return null; // Or an empty list depending on your requirement
        //    }

        //    // Fetch TeacherCommunication belonging to the assigned class and division
        //    var TeacherCommunication = await _context.TeacherCommunication
        //        .Where(s => s.ClassId == assignTeacher.class_id && s.DivisionId == assignTeacher.div_id)
        //        .ToListAsync();

        //    return TeacherCommunication;
        //}
        public async Task<List<TeacherCommunication>> GetTeacherCommunicationByParentIdAsync(string parentId)
        {
            var TeacherCommunication = await _context.TeacherCommunication
         .Include(s => s.Teacher)  
         .Include(s => s.Parent) 
         .Where(s => s.ParentId == parentId)
         .ToListAsync();

            return TeacherCommunication;
        }
        public async Task<TeacherCommunication?> DeleteTeacherCommunicationAsync(int id)
        {
            var tcr = await _context.TeacherCommunication.FirstOrDefaultAsync(c => c.CommunicationId == id);
            if (tcr is null) return null;

            _context.TeacherCommunication.Remove(tcr);
            await _context.SaveChangesAsync();
            return tcr;

        }
    }
}
