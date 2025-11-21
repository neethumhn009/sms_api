using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.LeaveRequest;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces
{
    public interface ILeaveRequestInterface
    {
        Task<LeaveRequest> CreateLeaveRequestAsync(LeaveRequest leaveRequest);
        Task<IEnumerable<LeaveRequest>> GetAllLeaveRequestsAsync();
        Task<LeaveRequest> GetLeaveRequestByIdAsync(int id);
        Task<IEnumerable<LeaveRequest>> GetLeaveRequestsBySchoolIdAsync(int schoolId);
        Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByParentIdAsync(string parentId, int studentId,int academicyearId);
        Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByTeacherIdAsync(string teacherId, int academicyearId);
        Task<IEnumerable<LeaveRequest>> GetFilteredLeaveRequestsAsync(string parentId,int studentId, DateTime? fromDate, DateTime? toDate, LeaveRequestStatus? status);
        Task<bool> DeleteLeaveRequestAsync(int id);
        Task<bool> UpdateLeaveRequestStatusAsync(int id, LeaveRequestStatus status);
        Task<List<StudentLeaveParentDTO>> GetStudentsWithLeaveFlagAsync(int classId, int divisionId,int academicyearId);
        Task<List<LeaveRequest>> GetLeavesByTeacherAndOptionalFiltersAsync(string teacherId, DateOnly date, int? classId = null, int? divisionId = null);
    }

}
