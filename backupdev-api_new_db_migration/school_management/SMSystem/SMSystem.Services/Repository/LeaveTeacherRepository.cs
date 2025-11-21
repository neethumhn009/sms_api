using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;

namespace SMSystem.Services.Repositories
{
    public class LeaveTeacherRepository : LeaveTeacherInterface
    {
        private readonly ApplicationDbContext _context;

        public LeaveTeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all leave records for a specific Teacher
        public async Task<IEnumerable<LeaveTeacher>> GetLeavesByTeacherIdAsync(string teacherId)
        {
            return await _context.Set<LeaveTeacher>()
                .Include(l => l.Teacher)
                .Where(lt => lt.TeacherId == teacherId)
                .ToListAsync();
        }

        public async Task<List<LeaveTeacher>> GetAllAsync(int schoolId)
        {
            return await _context.LeaveTeachers
                .Include(l => l.Teacher)
                .Where(pt => pt.SchoolId == schoolId)
                
                .ToListAsync();
                
        }

        // Create a new leave entry
        public async Task<LeaveTeacher> CreateLeaveTeacherAsync(LeaveTeacher leaveTeacher)
        {
            var createdleaveteacher = (await _context.LeaveTeachers.AddAsync(leaveTeacher)).Entity;
            await _context.SaveChangesAsync();
            return createdleaveteacher;
        }

        // Update an existing leave entry
        public async Task<LeaveTeacher> UpdateLeaveTeacherAsync(int leaveTeacherId, LeaveTeacher leaveTeacher)
        {
            var existingLeave = await _context.Set<LeaveTeacher>()
                .FirstOrDefaultAsync(lt => lt.LeaveTeacherId == leaveTeacherId);

            if (existingLeave != null)
            {
                // Update properties
                existingLeave.Leavetype = leaveTeacher.Leavetype;
                existingLeave.LeaveCategory = leaveTeacher.LeaveCategory;
                existingLeave.StartDate = leaveTeacher.StartDate;
                existingLeave.EndDate = leaveTeacher.EndDate;
                existingLeave.Documents = leaveTeacher.Documents;
                existingLeave.leaveStatus = leaveTeacher.leaveStatus;

                await _context.SaveChangesAsync();
                return existingLeave;
            }
            return null;
        }

        // Delete a leave entry
        public async Task<bool> DeleteLeaveTeacherAsync(int leaveTeacherId)
        {
            var leaveToDelete = await _context.Set<LeaveTeacher>()
                .FirstOrDefaultAsync(lt => lt.LeaveTeacherId == leaveTeacherId);

            if (leaveToDelete != null)
            {
                _context.Set<LeaveTeacher>().Remove(leaveToDelete);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<LeaveTeacher> AcceptLeaveTeacherAsync(int leaveTeacherId, LeaveTeacher leaveTeacher)
        {
            // Find the leave request by leaveTeacherId
            var leaves = await _context.Set<LeaveTeacher>()
                .FirstOrDefaultAsync(lt => lt.LeaveTeacherId == leaveTeacherId);
            if (leaves == null)
            {
                return null; // Leave not found
            }



            // Update the leave status
            leaves.leaveStatus = leaveTeacher.leaveStatus; // or whatever status indicates acceptance


            // Save changes
            await _context.SaveChangesAsync();

            return leaves; // Return the updated leave
        }
    }
}
