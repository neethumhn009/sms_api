using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface LeaveInterface
    {
        Task<Leave> CreateLeaveAsync(Leave leave);
        Task<List<Leave>> GetLeavesByClassDivisionAsync(int classId, int divisionId,int schoolId,int academicyearId);
        Task<List<Leave>> GetLeavesByTeacherIdAsync(string teacherId,int schoolId, int academicyearId);
        Task<Leave> AcceptLeaveAsync(int leaveId,Leave leave);





        Task<List<Leave>> GetLeavesByStudentIdAsync(int studentId);
        Task<Leave?> GetLeaveByIdAsync(int Id);  // Method to get a leave by its ID
        Task<Leave?> UpdateLeaveAsync( int leaveId,Leave leave);  // Method to update an existing leave
        Task<Leave?> DeleteLeaveAsync(int Id);  // Method to delete a leave by its ID
        Task<List<Leave>> SearchLeavesAsync(DateOnly startDate, DateOnly endDate, string leaveCategory);

    }
}
