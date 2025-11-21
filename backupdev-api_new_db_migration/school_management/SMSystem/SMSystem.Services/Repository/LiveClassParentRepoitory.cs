using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;

namespace SMSystem.Services.Repositories
{
    public class LiveClassParentRepository : LiveClassParentInterface
    {
        private readonly ApplicationDbContext _context;

        public LiveClassParentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<object>> GetAllAsync(int studentId)
        {
            // Assuming we have a Student entity that contains ClassId and DivisionId
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new { s.ClassId, s.DivisionId })
                .FirstOrDefaultAsync();

            if (student == null)
                return new List<object>(); // or throw an exception if the student is not found

            var liveClasses = await _context.LiveClass
                .Where(lc => lc.ClassId == student.ClassId && lc.DivisionId == student.DivisionId)
                .Select(lc => new
                {
                    lc.LiveClassId,
                    lc.ClassId,
                    lc.DivisionId,
                    lc.Date,
                    lc.MeetingTime,
                    lc.MeetingLink,
                    lc.Description,
                    ClassName = lc.Class.Name,
                    DivisionName = lc.Division.Name
                })
                .ToListAsync();

            var liveClassTeachers = await _context.LiveClassTeacher
                .Where(lct => lct.ClassId == student.ClassId && lct.DivisionId == student.DivisionId)
                .Select(lct => new
                {
                    lct.LiveClassTeacherId,
                    lct.ClassId,
                    lct.DivisionId,
                    lct.TeacherId,
                    lct.MeetingDate,
                    lct.MeetTime,
                    lct.MeetingLink,
                    lct.Description,
                    lct.LiveClassStatus,
                    ClassName = lct.Class.Name,
                    DivisionName = lct.Division.Name,
                    TeacherName = lct.Teacher.FirstName+lct.Teacher.LastName
                })
                .ToListAsync();

            var result = new List<object>();
            result.AddRange(liveClasses);
            result.AddRange(liveClassTeachers);

            return result;
        }
    }
}
