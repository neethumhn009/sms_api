using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.AttendanceTrackerDto;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces
{
    public interface IAttendanceTracker
    {
        Task<ApiResponse> AddAttendanceAsync(AttendanceTrackerDto attendance);
        Task<ApiResponse> GetAllAttendanceAsync(int schoolId, int academicYearId, string monthAndYear);
        Task<ApiResponse> GetAttendanceByStudentAsync(int studentId, DateTime date);
        Task<ApiResponse> GetAllAttendanceByPaginationWithFilter(int pageIndex, int pageSize, int schoolId, int academicYearId, string monthAndYear, int? classId = null, int? divisionId = null);
        Task<ApiResponse> GetAllAttendanceByFilterSearch(int schoolId, int academicYearId, string monthAndYear, int? classId = null, int? divisionId = null);
    }

}
