using System;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.ModelDTO.StudentAttendanceDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IStudentAttendanceRepository
    {
        Task<ApiResult<List<StudentAttendanceResponse>>> GetAllStudentAttendanceAsync(int schoolId, StudentAttendanceQuery query, CancellationToken cancellationToken);

        /// <summary>
        /// Get monthly attendance for all students in a class and division for teacher and adu=min view
        /// </summary>
        /// <param name="schoolId"></param>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<ApiResult<List<StudentMonthlyAttendanceResponse>>> GetAllStudentMonthlyAttendanceAsync(int schoolId, StudentAttendanceQuery query, CancellationToken cancellationToken);

        Task<ApiResult<StudentAttendanceResponse>> GetSingleStudentAttendanceAsync(int attendanceId, CancellationToken cancellationToken);

        /// <summary>
        /// Get student monthly attendance summary for Parent Side
        /// </summary>
        /// <param name="schoolId"></param>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<ApiResult<studentattendancesummarydto>> GetStudentMonthlyAttendanceSummaryAsync(studentattendancemonthdto request, CancellationToken cancellationToken);

        /// <summary>
        /// Get Student Attendance Details between date range
        /// </summary>
        /// <param name="studentId"></param>
        /// <param name="schoolId"></param>
        /// <param name="academicyearId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<ApiResult<StudentAttendanceDetailsSimpleResponseDto>> GetStudentAttendanceDetailsAsync(int studentId, int schoolId, int academicyearId,
        DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);

        Task<ApiResult<string>> EditStudentAttendanceAsync(int schoolId, CreateStudentAttendanceRequest request, CancellationToken cancellationToken);

        Task<ApiResult<BulkAttendanceResult>> BulkUpsertStudentAttendanceAsync(int schoolId, List<CreateStudentAttendanceRequest> requests, CancellationToken cancellationToken);
    }
}