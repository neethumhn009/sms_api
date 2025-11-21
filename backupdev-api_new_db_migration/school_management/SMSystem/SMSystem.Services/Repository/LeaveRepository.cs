using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Mappers;


namespace SMSystem.Services.Repository
{
    public class LeaveRepository:LeaveInterface
    {
        private readonly ApplicationDbContext _context;
        
        private readonly StudentInterface _student;
        private readonly leavecategoryInterface _leavecategory;
        private readonly ClassInterface _Class;
        private readonly DivisionInterface _divide;

    public LeaveRepository(ApplicationDbContext context,StudentInterface student,leavecategoryInterface leavecategory,ClassInterface Class,DivisionInterface divide)
        {
            _context = context;
            
            _student = student;
            _leavecategory = leavecategory;
            _Class = Class;
            _divide = divide;
        }
        public async Task<Leave> CreateLeaveAsync(Leave leave)
        {
            // Get today's date (without time)
            DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

            // Prevent applying for leave in the past
            if (leave.StartDate < today)
            {
                throw new KeyNotFoundException("Cannot apply leave for past dates.");
            }

            // Check if the student exists
            var stud_leave = await _student.GetStudentByIdAsync(leave.studentId);
            if (stud_leave is null)
            {
                throw new KeyNotFoundException("Student not found.");
            }

            // Fetch the academic year details
            var school = await _context.Schools.FirstOrDefaultAsync(a => a.Id == leave.SchoolId);
            if (school == null)
            {
                throw new KeyNotFoundException("Academic year not found.");
            }

            AcademicYear? academic = await _context.AcademicYear.FindAsync(leave.academicyearId);
            if (academic == null)
            {
                throw new KeyNotFoundException("Academic year not found.");
            }

            // Check if leave dates fall within the academic year
            if (leave.StartDate < academic.StartDate || leave.EndDate > academic.EndDate)
            {
                throw new KeyNotFoundException($"Leave dates must be within the academic year: {academic.StartDate.ToShortDateString()} to {academic.EndDate.ToShortDateString()}.");
            }

            if (leave.StartDate > leave.EndDate)
            {
                throw new KeyNotFoundException("Start date cannot be later than end date.");
            }

            // Check for overlapping leave dates for the same student
            var overlappingLeave = await _context.leaves
                .FirstOrDefaultAsync(l =>
                    l.studentId == leave.studentId &&
                    !(leave.StartDate > l.EndDate || leave.EndDate < l.StartDate));

            if (overlappingLeave != null)
            {
                throw new KeyNotFoundException("Leave already exists for the specified dates.");
            }

            // Add the new leave
            await _context.leaves.AddAsync(leave);
            await _context.SaveChangesAsync();

            Console.WriteLine($"New Leave ID: {leave.LeaveId}");

            return leave;
        }



        public async Task<List<Leave>> GetLeavesByClassDivisionAsync(int classId, int divisionId,int schoolId,int academicyearId)
        {
            var studentleaves = await _context.leaves.Include(l=>l.school)
                .Include(l=>l.academicyear)
        .Include(l => l.student)
            .ThenInclude(s => s.Class)       // Eagerly load the Class entity
        .Include(l => l.student)
            .ThenInclude(s => s.Division)    // Eagerly load the Division entity
        .Where(l => l.SchoolId == schoolId && l.academicyearId==academicyearId &&l.student.ClassId == classId && l.student.DivisionId == divisionId )
        .ToListAsync();
            return studentleaves;
        }

        public async Task<List<Leave>> GetLeavesByTeacherIdAsync(string teacherId,int schoolId,int academicyearId)
        {
            // Find the class and division assigned to this teacher
            var assignedTeacher = await _context.Assignteachers
                .Include(at => at.Class)
                .Include(at => at.division)
                .FirstOrDefaultAsync(at => at.teacher_id == teacherId);

            if (assignedTeacher == null)
            {
                return null; // No class assigned to this teacher
            }

            // Get all the leaves of students in the assigned class and division, sorted by LeaveStatus (Pending first)
            var studentLeaves = await _context.leaves.Include(l=>l.school)
                .Include(l=>l.academicyear)
                .Include(l => l.student)
                    .ThenInclude(s => s.Class)
                .Include(l => l.student)
                    .ThenInclude(s => s.Division)
                .Where(l => l.student.ClassId == assignedTeacher.class_id &&
                            l.student.DivisionId == assignedTeacher.div_id)
                .OrderBy(l => l.leaveStatus == LeaveStatus.Pending ? 0 : 1)
                .ThenBy(l => l.leaveStatus)
                .ToListAsync();

            return studentLeaves;
        }
        public async Task<Leave> AcceptLeaveAsync(int leaveId, Leave leave)
        {
            // Find the leave request by leaveId
            var leaves = await _context.leaves.FirstOrDefaultAsync(l => l.LeaveId == leaveId);

            if (leaves== null)
            {
                return null; // Leave not found
            }

          
            
            // Update the leave status
            leaves.leaveStatus =leave. leaveStatus; // or whatever status indicates acceptance
            
           
            // Save changes
            await _context.SaveChangesAsync();

            return leaves; // Return the updated leave
        }
        //public async Task<IEnumerable<Leave>> GetLeaveAsync(int studentId)
        //{
        //    // filtering the Division by Class
        //    var filteredLeave = await _context.leaves.Where(d => d.studentId == studentId).ToListAsync();
        //    Console.WriteLine("Filtered Leave: ", filteredLeave);
        //    return filteredLeave;
        //}
        public async Task<Leave?> GetLeaveByIdAsync(int Id)
        {
            return await _context.leaves.FindAsync(Id);
        }
        public async Task<Leave?> UpdateLeaveAsync(int leaveId, Leave leave)
        {
            var existingLeave = await _context.leaves.FirstOrDefaultAsync(s => s.LeaveId == leaveId);
            if (existingLeave is null)
            {
                return null;
            }

            // Get today's date (without time)
            DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

            // Prevent updating leave to past dates
            if (leave.StartDate < today)
            {
                throw new Exception("Cannot update leave to past dates.");
            }

            // Fetch the academic year details
            var academicyear = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == leave.academicyearId);
            if (academicyear == null)
            {
                throw new Exception("Academic year not found.");
            }

            // Ensure leave dates are within the academic year
            if (leave.StartDate < academicyear.StartDate || leave.EndDate > academicyear.EndDate)
            {
                throw new Exception($"Leave dates must be within the academic year: {academicyear.StartDate.ToShortDateString()} to {academicyear.EndDate.ToShortDateString()}.");
            }

            if (leave.StartDate > leave.EndDate)
            {
                throw new Exception("Start date cannot be later than end date.");
            }

            // Check for overlapping leave dates (excluding the current leave)
            bool overlappingLeaveExists = await _context.leaves
                .AnyAsync(l =>
                    l.studentId == leave.studentId &&
                    l.LeaveId != leaveId && // Exclude the current leave
                    !(leave.StartDate > l.EndDate || leave.EndDate < l.StartDate));

            if (overlappingLeaveExists)
            {
                throw new Exception("Updated leave dates overlap with an existing leave.");
            }

            // Update fields
            existingLeave.academicyearId = leave.academicyearId;
            existingLeave.LeaveCategory = leave.LeaveCategory;
            existingLeave.Leavetype = leave.Leavetype;
            existingLeave.StartDate = leave.StartDate;
            existingLeave.EndDate = leave.EndDate;

            // Conditionally update the document field only if a new document is provided
            if (!string.IsNullOrEmpty(leave.Documents))
            {
                existingLeave.Documents = leave.Documents;
            }

            _context.leaves.Update(existingLeave);
            await _context.SaveChangesAsync();
            return existingLeave;
        }


        public async Task<Leave?> DeleteLeaveAsync(int Id)
        {
            var leave = await _context.leaves.FindAsync(Id);
            if (leave is null)
            {
                return null;
            }
            _context.leaves.Remove(leave);
            await _context.SaveChangesAsync();
            return leave;
        }
        public async Task<List<Leave>> GetLeavesByStudentIdAsync(int studentId)
        {
            var sub = await _student.GetStudentByIdAsync(studentId);
            if (sub is null)
            {
                return null;
            }
            var students = await _context.leaves.Include(s => s.student)          // Eagerly load the related Class entity

                 .Where(s => s.studentId == studentId)

                 .ToListAsync();

            return students;
        }

        public async Task<List<Leave>> SearchLeavesAsync(DateOnly startDate, DateOnly endDate, string leaveCategory)
        {
            var leaves = await _context.leaves
                .Include(l => l.student).AsNoTracking()
                .Where(l =>(l.StartDate >= startDate && l.EndDate <= endDate) ||
            (!string.IsNullOrEmpty(leaveCategory) && l.LeaveCategory == leaveCategory))
                .ToListAsync();

            return leaves;
        }









    }
}
