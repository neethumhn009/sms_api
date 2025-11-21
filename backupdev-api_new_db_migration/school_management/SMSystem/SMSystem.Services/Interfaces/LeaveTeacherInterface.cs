using SMSystem.Entity.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface LeaveTeacherInterface
    {
        // Get all leave records for a specific Teacher
        Task<IEnumerable<LeaveTeacher>> GetLeavesByTeacherIdAsync(string teacherId);

        // Create a new leave entry
        Task<LeaveTeacher> CreateLeaveTeacherAsync(LeaveTeacher leaveTeacher);

        // Update an existing leave entry
        Task<LeaveTeacher> UpdateLeaveTeacherAsync(int leaveTeacherId, LeaveTeacher leaveTeacher);

        // Delete a leave entry
        Task<bool> DeleteLeaveTeacherAsync(int leaveTeacherId);
        Task<LeaveTeacher> AcceptLeaveTeacherAsync(int leaveTeacherId, LeaveTeacher leaveTeacher);
        Task<List<LeaveTeacher>> GetAllAsync(int schoolId);

    }
}
