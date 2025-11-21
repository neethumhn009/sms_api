using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AttendanceteacherDTO;
using SMSystem.Entity.ModelDTO.StaffattendanceDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceteacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TeacherattendanceInterface _attendanceinterface;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceteacherController(ApplicationDbContext context, TeacherattendanceInterface attendanceinterface, ILogger<AttendanceController> logger)
        {
            _context = context;
            _attendanceinterface = attendanceinterface;
            _logger = logger;

        }
        [HttpPost("saveattendance-of-teacher")]
        public async Task<IActionResult> SaveAttendance([FromBody] teacherattendancedto dto)
        {
            try
            {
                var result = await _attendanceinterface.GetAttendanceteacherlogAsync(dto);

                List<object> absentTeachers = new List<object>();

                if (dto.teacherData != null && dto.teacherData.Any())
                {
                    absentTeachers = dto.teacherData
                        .Where(t => t.AttendanceStatus == false)
                        .Select(t => new
                        {
                            TeacherId = t.teacherid,
                            AttendanceStatus = t.AttendanceStatus
                        })
                        .Cast<object>()
                        .ToList();
                }

                var response = new
                {
                    Message = "Attendance saved successfully",
                    AttendanceLogId = result.Id,
                    AttendanceDate = result.Attendancedate,
                    SchoolId = result.schoolId,
                    AcademicYearId = result.academicyearId,
                    TotalTeachers = dto.teacherData.Count,
                    Attendancedate = dto.Attendancedate,
                    TeacherData = absentTeachers
                };

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpGet("get-monthly-attendance-teacher/{academicYearId}/{schoolId}/{month}/{year}")]
        public async Task<IActionResult> GetMonthlyAttendanceTeacher(
     int academicYearId, int schoolId, int month, int year)
        {
            var yearEntity = await _context.AcademicYear.FindAsync(academicYearId);
            if (yearEntity == null)
                return NotFound(new { Message = "Academic year not found." });

            DateOnly startDate = new DateOnly(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            DateOnly endDate = new DateOnly(year, month, daysInMonth);

            // Get all teachers in the school
            var allTeachers = await _context.Teacher
                .Where(t => t.SchoolId == schoolId)
                .Select(t => new
                {
                    t.Id,
                    FullName = $"{t.FirstName} {(string.IsNullOrWhiteSpace(t.MiddleName) ? "" : t.MiddleName + " ")}{t.LastName}"
                })
                .ToListAsync();

            // Fetch logs with absent teacher entries
            var logs = await _context.logattendanceteachers
                .Include(x => x.Attendanceofteachers)
                    .ThenInclude(a => a.teacher)
                .Where(x =>
                    x.schoolId == schoolId &&
                    x.academicyearId == academicYearId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            // Build dictionary of absent entries by date
            var absenteesByDate = logs.ToDictionary(
                log => log.Attendancedate,
                log => log.Attendanceofteachers
                    .Select(a => a.teacherid)
                    .ToHashSet()
            );

            List<teacherAttendanceByDateDTO> attendanceList = new();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var absentTeacherIds = absenteesByDate.ContainsKey(date)
    ? absenteesByDate[date]
    : new HashSet<string>();


                var teachersForDay = allTeachers.Select(t => new dateteacherAttendanceDTO
                {
                    Id = t.Id,
                    Name = t.FullName,
                    Status = absentTeacherIds.Contains(t.Id) ? "Absent" : "Present"
                }).ToList();

                attendanceList.Add(new teacherAttendanceByDateDTO
                {
                    Date = date,
                    teachers = teachersForDay
                });
            }

            var response = new teacherdetailAttendanceResponseDTO
            {
                AcademicyearName = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                Attendance = attendanceList
            };

            return Ok(response);
        }
    }

}
