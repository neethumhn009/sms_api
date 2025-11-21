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
    public class TeacherMarkRepository : ITeacherMarkInterface
    {
        private readonly ApplicationDbContext _context;
        public TeacherMarkRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TeacherMarks>> GetMarksByFilters(int classId, int divisionId, int examId, int subjectId)
        {
            return await _context.TeacherMarks
                .Include(m => m.Student)
                .Include(m => m.Subject)
                .Where(m => m.Student.ClassId == classId
                         && m.Student.DivisionId == divisionId
                         && m.SubjectId == subjectId)
                .ToListAsync();
        }
        public async Task<IEnumerable<TeacherMarks>> GetMarksByTeacherId(string teacherId)
        {
            return await _context.TeacherMarks.Where(m => m.TeacherId == teacherId).ToListAsync();
        }

        public async Task<string> UpdateMarks(TeacherMarks studentMark)
        {
            // Define maximum allowed marks
            const int MAX_WRITTEN_MARKS = 50;
            const int MAX_PRACTICAL_MARKS = 20;
            const int MAX_VIVA_MARKS = 10;
            const int MAX_TOTAL_MARKS = 100;

            // Ensure the teacher is assigned to the subject
            var isAssigned = await _context.TeacherAllocations
                .AnyAsync(ta => ta.TeacherId == studentMark.TeacherId.ToString() && ta.SubjectId == studentMark.SubjectId);

            if (!isAssigned)
            {
                return "Unauthorized"; // Teacher is not assigned to this subject
            }

            // Validate marks before saving
            if (studentMark.WrittenMarks > MAX_WRITTEN_MARKS ||
                studentMark.ParticularMarks > MAX_PRACTICAL_MARKS ||
                studentMark.VivaMarks > MAX_VIVA_MARKS ||
                studentMark.TotalMarks > MAX_TOTAL_MARKS)
            {
                return "Invalid Marks"; // Marks exceed the allowed limit
            }

            _context.TeacherMarks.Update(studentMark);
            await _context.SaveChangesAsync();
            return "Success";
        }


    }
}
