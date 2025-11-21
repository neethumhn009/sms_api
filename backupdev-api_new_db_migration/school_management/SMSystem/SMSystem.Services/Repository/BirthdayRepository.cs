using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class BirthdayRepository : BirthdayInterface
    {
        private readonly ApplicationDbContext _context;

        public BirthdayRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetStudentsBydobAsync(int schoolId, DateTime dateOfBirth)
        {
            return await _context.Students
                .Where(s => s.SchoolId == schoolId &&
                            s.dob.HasValue &&
                            s.dob.Value.Month == dateOfBirth.Month &&
                            s.dob.Value.Day == dateOfBirth.Day)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetStudentsdobByTeacherClassIdAsync(int classId, DateTime dateOfBirth)
        {
            return await _context.Students
                .Where(s => s.ClassId == classId &&
                            s.dob.HasValue &&
                            s.dob.Value.Month == dateOfBirth.Month &&
                            s.dob.Value.Day == dateOfBirth.Day)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetStudentsdobByParentIdAsync(string parentId, DateTime dateOfBirth)
        {
            return await _context.ParentStudents
                .Include(s => s.Student.Class)
                .Include(s => s.Student.Division)
                .Where(ps => ps.ParentId == parentId &&
                             ps.Student.dob.HasValue &&
                             ps.Student.dob.Value.Month == dateOfBirth.Month &&
                             ps.Student.dob.Value.Day == dateOfBirth.Day)
                .Select(ps => ps.Student)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetTodaysBirthdaysAsync(int schoolId)
        {
            var today = DateTime.Now;
            return await _context.Students
                .Where(s => s.SchoolId == schoolId &&
                            s.dob.HasValue &&
                            s.dob.Value.Month == today.Month &&
                            s.dob.Value.Day == today.Day)
                .Include(s => s.Class)
                .Include(s => s.Division)
                .ToListAsync();
        }


    }
}
