using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.ModelDTO.StaffattendanceDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Staffattendancecontrollers : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        private readonly staffatttendanceInterface _attendanceinterface;
        private readonly ILogger<Staffattendancecontrollers> _logger;

        public Staffattendancecontrollers(ApplicationDbContext context, staffatttendanceInterface attendanceinterface, ILogger<Staffattendancecontrollers> logger)
        {
            _context = context;
            _attendanceinterface = attendanceinterface;
            _logger = logger;

        }
        [HttpPost("saveattendance-of-staff")]
        public async Task<IActionResult> SaveAttendance([FromBody] attendancestaffdto dto)
        {
            try
            {
                var result = await _attendanceinterface.GetAttendancestafflogAsync(dto);
                // Initialize absent student list
                List<object> absentStaffs = new List<object>();

                if (dto.staffData != null && dto.staffData.Any())
                {
                    absentStaffs = dto.staffData
                        .Where(s => s.AttendanceStatus == false)
                        .Select(s => new
                        {
                            StaffId = s.staffid,
                            AttendanceStatus = s.AttendanceStatus
                        })
                        .Cast<object>() // To make it compatible with List<object>
                        .ToList();
                }

                var response = new
                {
                    Message = "Attendance saved successfully",
                    AttendanceLogId = result.Id,
                    AttendanceDate = result.Attendancedate,
                   
                    SchoolId = result.schoolId,
                    AcademicYearId = result.academicyearId,
                    TotalStaffs = dto.staffData.Count,
                    attendancedate = dto.Attendancedate,
                    staffData = absentStaffs
                };

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }

        }
        [HttpGet("get-monthly-attendance/{academicYearId}/{schoolId}/{month}/{year}")]
        public async Task<IActionResult> GetMonthlyAttendance(
                  int academicYearId, int schoolId,
                  int month, int year)
        {
           
            var yearEntity = await _context.AcademicYear.FindAsync(academicYearId);

          

            // Calculate first and last day of the month
            DateOnly startDate = new DateOnly(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            DateOnly endDate = new DateOnly(year, month, daysInMonth);

            var logs = await _context.attendancestafflog
                .Include(x => x.attendancesstaff)
                    .ThenInclude(a => a.staff)
                .Where(x =>
                   
                    x.schoolId == schoolId &&
                    x.academicyearId == academicYearId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            var attendanceByDate = logs.ToDictionary(
                x => x.Attendancedate,
                x => x.attendancesstaff?.Select(att => new dateStaffAttendanceDTO
                {
                    Id = att.staffid,
                    
                    Name = $"{att.staff.FirstName} {(string.IsNullOrWhiteSpace(att.staff.MiddleName) ? "" : att.staff.MiddleName + " ")}{att.staff.LastName}",
                    Status = att.AttendanceStatus ? "Present" : "Absent"
                }).ToList() ?? new List<dateStaffAttendanceDTO>()
            );

            List<staffAttendanceByDateDTO> attendanceList = new();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                attendanceList.Add(new staffAttendanceByDateDTO
                {
                    Date = date,
                    Staffs = attendanceByDate.ContainsKey(date) ? attendanceByDate[date] : new List<dateStaffAttendanceDTO>()
                });
            }

            var response = new staffdetailAttendanceResponseDTO
            {
                AcademicyearName = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                Attendance = attendanceList
            };

            return Ok(response);
        }


    }
}
