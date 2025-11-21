using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.AttendanceteacherDTO;
namespace SMSystem.Services.Repository
{
    public class Attendanceteacherrepository : TeacherattendanceInterface
    {
        private readonly ApplicationDbContext _context;
        public Attendanceteacherrepository(ApplicationDbContext context)
        {
            _context = context;


        }
        public async Task<logattendanceteacher> GetAttendanceteacherlogAsync(teacherattendancedto log)
        {
            var school = await _context.Schools.FindAsync(log.schoolId);
            if (school == null)
                throw new KeyNotFoundException("School Not found");

            bool attendanceExists = await _context.logattendanceteachers.AnyAsync(a =>
                a.schoolId == log.schoolId &&
                a.academicyearId == log.academicyearId &&
                a.Attendancedate == log.Attendancedate);

            if (attendanceExists)
                throw new KeyNotFoundException("Attendance has already been marked for this date.");

            var validTeacherIds = await _context.Teacher
                .Where(t => t.SchoolId == log.schoolId)
                .Select(t => t.Id)
                .ToListAsync();

            var invalidTeacherIds = log.teacherData
                .Where(t => !validTeacherIds.Contains(t.teacherid))
                .Select(t => t.teacherid)
                .ToList();

            if (invalidTeacherIds.Any())
                throw new KeyNotFoundException($"The following teacher IDs {string.Join(", ", invalidTeacherIds)} do not belong to this school.");

            // Create log entry
            var logEntry = new logattendanceteacher
            {
                schoolId = log.schoolId,
                academicyearId = log.academicyearId,
                Attendancedate = log.Attendancedate
            };

            await _context.logattendanceteachers.AddAsync(logEntry);
            await _context.SaveChangesAsync();

            // Save only absent teachers
            var absentTeachers = log.teacherData
                .Where(t => t.AttendanceStatus == false)
                .Select(t => new attendanceofteacher
                {
                    teacherlogId = logEntry.Id,
                    teacherid = t.teacherid,
                    AttendanceStatus = false
                }).ToList();

            if (absentTeachers.Any())
            {
                _context.attendanceofteacher.AddRange(absentTeachers);
                await _context.SaveChangesAsync();
            }

            return logEntry;
        }
    }
}