using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.ModelDTO.AttendanceDTO.Mobile;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface AttendanceInterface
    {
        Task<Attendancelog> GetAttendancelogAsync(AttendanceDTO log);
        //Task<List<Attendance>> GetAttendancesAsync(AttendanceDTO attendanceDTO);
        //Task<Attendance> UpdateAttendanceAsync(int attendanceid, Attendance attendance);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceForDateRangeAsync(int classId, int divisionId, DateOnly startDate, DateOnly endDate, int academicyearId, int schoolId);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceForTeacherLast7DaysAsync(string teacherId, int academicyearId, int schoolId);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceByDateClassDivisionAsync(DateOnly date, int classId, int divisionId, int academicyearId, int schoolId);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetMonthlyAttendancesAsync(int classId, int divisionId, int month, int year, int academicYearId, int schoolId);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceForCurrentWeekAsync(int classId, int divisionId, int academicYearId, int schoolId);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Attendancelog> AttendanceLogs)> GetAttendanceForCurrentWeekByStudentAsync(int studentId, int academicyearId, int schoolId);
        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Attendancelog> AttendanceLogs)> GetMonthlyAttendanceByStudentAsync(int studentId, int month, int year, int academicyearId, int schoolId);

        //Task<AttendanceResponseDTO> GetAttendanceAsync(int classId, int divisionId, int schoolId, int academicYearId, int month, int year);


        //Task<AttendanceSummaryDTO> GetAttendanceSchool(int schoolId, int academicYearId, int? classId = null, int? divisionId = null);
        //Task<StudentAttendanceMonthlyDTO> GetStudentAttendanceMonthlycountAsync(int studentId, int year, int month);

        ////======================================================================================================= Mobile API ===================================================================================================================================================================

        //Task<List<WeeklyAttendanceRecordDto>> MGetStudentAttendancesByWeeklyAsync(int studentId, int academicyearId, int schoolId, DateOnly startDate, DateOnly EndDate);
        //Task<List<WeeklyAttendanceRecordDto>> MGetStudentAttendancesByMonthlyAsync(int studentId, int academicyearId, int schoolId, string month, string year);

        //Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Attendancelog> AttendanceLogs)> GetAttendanceByDateRangeAsync(int studentId, int academicyearId, int schoolId, DateOnly startDate, DateOnly endDate);
        Task<AttendancePercentageDTO?> GetAttendancePercentageByClassTeacherAsync(string teacherId, int classId, int divisionId, int month, int year, int academicYearId);
        Task<List<WeeklyAttendanceResponseDTO>> GetWeeklyAttendanceAsync(string teacherId, int month, int year, int academicYearId, int schoolId);
    }

}
