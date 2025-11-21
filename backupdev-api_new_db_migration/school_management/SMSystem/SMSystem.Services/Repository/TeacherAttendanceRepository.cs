using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class TeacherAttendanceRepository : ITeacherAttendanceInterface
    {
        private readonly ApplicationDbContext _context;

        public TeacherAttendanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> MarkAttendance(TeacherAttendance attendance)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.StudentId == attendance.StudentId);
            if (!studentExists)
            {
                throw new Exception("Invalid StudentId: Student does not exist.");
            }

            _context.TeacherAttendances.Add(attendance);
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<IEnumerable<TeacherAttendance>> GetAttendanceByClassDivisionAndDate(int classId, int divisionId, DateTime date)
        {
            return await _context.TeacherAttendances
                .Include(t => t.Student)
                .Where(t => t.Student.ClassId == classId && t.Student.DivisionId == divisionId && t.Date.Date == date.Date)
                .ToListAsync();
        }


        public async Task<IEnumerable<TeacherAttendance>> GetAttendanceByClassDivision(int classId, int divisionId)
        {
            return await _context.TeacherAttendances
                .Include(t => t.Student) // Ensure student details are included
                .Where(t => t.Student.ClassId == classId && t.Student.DivisionId == divisionId)
                .ToListAsync();
        }

    }
}
