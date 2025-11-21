using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AttendanceTrackerDto;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SMSystem.Services.Repository
{
    public class AttendanceTrackerRepository : IAttendanceTracker
    {
        private readonly ApplicationDbContext _context;

        public AttendanceTrackerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddAttendanceAsync(AttendanceTrackerDto attendance)
        {
            var student = await _context.Students.FindAsync(attendance.StudentId);
            if (student == null)
            {
                return new ApiResponse(false, "Student not found", null);
            }

            var newAttendance = new AttendanceTracker
            {
                StudentId = attendance.StudentId,
                AttendanceStatus = attendance.AttendanceStatus,
                AttendanceDate = attendance.AttendanceDate,
                CheckInTime = attendance.CheckInTime,
                CheckOutTime = attendance.CheckOutTime
            };

            await _context.AttendanceTrackers.AddAsync(newAttendance);
            await _context.SaveChangesAsync();

            return new ApiResponse(true, "Attendance added successfully", null);
        }

        public async Task<ApiResponse> GetAllAttendanceAsync(int schoolId, int academicYearId, string monthAndYear)
        {
            string[] parts = monthAndYear.Split('-');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);

            var attendances = await _context.AttendanceTrackers
            .Where(a => a.Student.SchoolId == schoolId && a.Student.IsBusFacilityEnabled == true && a.Student.AcademicYearId == academicYearId && a.AttendanceDate.Year == year && a.AttendanceDate.Month == month)
            .Select(a => new
            {
                StudentId = a.StudentId,
                StudentName = $"{a.Student.FirstName} {(string.IsNullOrEmpty(a.Student.MiddelName) ? "" : a.Student.MiddelName + " ")}{a.Student.LastName}",
                Class = a.Student.Class.Name,
                Division = a.Student.Division.Name,
                AttendanceStatus = a.AttendanceStatus,
                CheckInTime = a.CheckInTime.HasValue ? a.CheckInTime.Value.ToString(@"hh\:mm") : "-",
                CheckOutTime = a.CheckOutTime.HasValue ? a.CheckOutTime.Value.ToString(@"hh\:mm") : "-",
                AttendanceDate = a.AttendanceDate.ToString("yyyy-MM-dd"),
            })
            .ToListAsync();

            if (attendances == null)
            {
                return new ApiResponse(false, "No attendance found for the given date.", null);
            }
            return new ApiResponse(true, "Attendance retrieved successfully", attendances);
        }

        public async Task<ApiResponse> GetAllAttendanceByFilterSearch(int schoolId, int academicYearId, string monthAndYear, int? classId = null, int? divisionId = null)
        {
            string[] parts = monthAndYear.Split('-');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);

            var query = _context.AttendanceTrackers
                .Where(a => a.Student.SchoolId == schoolId
                    && a.Student.IsBusFacilityEnabled == true
                    && a.Student.AcademicYearId == academicYearId
                    && a.AttendanceDate.Year == year
                    && a.AttendanceDate.Month == month);

            if (classId.HasValue)
            {
                query = query.Where(a => a.Student.ClassId == classId.Value);
            }

            if (divisionId.HasValue)
            {
                query = query.Where(a => a.Student.DivisionId == divisionId.Value);
            }

            var attendances = await query
            .Select(a => new
            {
                StudentId = a.StudentId,
                StudentName = $"{a.Student.FirstName} {(string.IsNullOrEmpty(a.Student.MiddelName) ? "" : a.Student.MiddelName + " ")}{a.Student.LastName}",
                Class = a.Student.Class.Name,
                Division = a.Student.Division.Name,
                AttendanceStatus = a.AttendanceStatus,
                CheckInTime = a.CheckInTime.HasValue ? a.CheckInTime.Value.ToString(@"hh\:mm") : "-",
                CheckOutTime = a.CheckOutTime.HasValue ? a.CheckOutTime.Value.ToString(@"hh\:mm") : "-",
                AttendanceDate = a.AttendanceDate.ToString("yyyy-MM-dd"),
            })
            .ToListAsync();

            if (attendances == null)
            {
                return new ApiResponse(false, "No attendance found for the given date.", null);
            }
            return new ApiResponse(true, "Attendance retrieved successfully", attendances);
        }

        public async Task<ApiResponse> GetAttendanceByStudentAsync(int studentId, DateTime date)
        {
            var attendance = await _context.AttendanceTrackers
                .Where(a => a.StudentId == studentId && a.AttendanceDate.Date == date.Date)
                .Select(a => new
                {
                    StudentName = a.Student.FirstName,
                    Class = a.Student.Class, // Assuming Class exists in Student table
                    Division = a.Student.Division,
                    AttendanceStatus = a.AttendanceStatus,
                    CheckInTime = a.CheckInTime.HasValue ? a.CheckInTime.Value.ToString(@"hh\:mm") : "-",
                    CheckOutTime = a.CheckOutTime.HasValue ? a.CheckOutTime.Value.ToString(@"hh\:mm") : "-"
                })
        .FirstOrDefaultAsync();
            if (attendance==null)
            {
                return new ApiResponse(false, "No attendance found for the given date.", null);
            }
            return new ApiResponse(true, "Attendance retrieved successfully", attendance);
        }

        public async Task<ApiResponse> GetAllAttendanceByPaginationWithFilter(int pageIndex, int pageSize, int schoolId, int academicYearId, string monthAndYear, int? classId = null, int? divisionId = null)
        {
            string[] parts = monthAndYear.Split('-');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);

            var query = _context.AttendanceTrackers
                .Where(a => a.Student.SchoolId == schoolId
                    && a.Student.IsBusFacilityEnabled == true
                    && a.Student.AcademicYearId == academicYearId
                    && a.AttendanceDate.Year == year
                    && a.AttendanceDate.Month == month);

            if (classId.HasValue)
            {
                query = query.Where(a => a.Student.ClassId == classId.Value);
            }

            if (divisionId.HasValue)
            {
                query = query.Where(a => a.Student.DivisionId == divisionId.Value);
            }

            var totalRecords = await query
                .Select(a => a.StudentId)
                .Distinct()
                .CountAsync();

            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var rawAttendanceData = await query
                .Select(a => new
                {
                    StudentId = a.StudentId,
                    StudentName = $"{a.Student.FirstName} {(string.IsNullOrEmpty(a.Student.MiddelName) ? "" : a.Student.MiddelName + " ")}{a.Student.LastName}",
                    Class = a.Student.Class.Name,
                    Division = a.Student.Division.Name,
                    AttendanceStatus = a.AttendanceStatus,
                    CheckInTime = a.CheckInTime.HasValue ? a.CheckInTime.Value.ToString(@"hh\:mm") : "-",
                    CheckOutTime = a.CheckOutTime.HasValue ? a.CheckOutTime.Value.ToString(@"hh\:mm") : "-",
                    AttendanceDate = a.AttendanceDate.ToString("yyyy-MM-dd"),
                })
                .ToListAsync();

            var groupedAttendances = rawAttendanceData
                .GroupBy(a => new { a.StudentId, a.StudentName, a.Class, a.Division })
                .Select(group => new
                {
                    StudentId = group.Key.StudentId,
                    StudentName = group.Key.StudentName,
                    Class = group.Key.Class,
                    Division = group.Key.Division,
                    AttendanceRecords = group.Select(a => new
                    {
                        AttendanceDate = a.AttendanceDate,
                        CheckInTime = a.CheckInTime == "-" ? null : a.CheckInTime,
                        CheckOutTime = a.CheckOutTime == "-" ? null : a.CheckOutTime,
                        AttendanceStatus = a.AttendanceStatus
                    }).ToList()
                })
                .ToList();

            var attendances = groupedAttendances
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new ApiResponse(true, "Attendance data retrieved successfully", new
            {
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = attendances
            });
        }
    }

}
