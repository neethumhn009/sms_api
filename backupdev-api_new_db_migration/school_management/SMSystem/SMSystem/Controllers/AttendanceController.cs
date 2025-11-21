using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;
using SMSystem.Services.Mappers;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;
using SMSystem.Entity.ModelDTO.StudentDTO;
using OfficeOpenXml;
using System.Linq;
using ClosedXML.Excel;
using System.Globalization;
using NuGet.Protocol.Core.Types;
using DocumentFormat.OpenXml.InkML;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AttendanceInterface _attendanceinterface;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceController(ApplicationDbContext context, AttendanceInterface attendanceinterface, ILogger<AttendanceController> logger)
        {
            _context = context;
            _attendanceinterface = attendanceinterface;
            _logger = logger;

        }
        [HttpPost("saveattendance-of-class")]
        public async Task<IActionResult> SaveAttendance([FromBody] AttendanceDTO dto)
        {
            try
            {
                // If studentData exists, but all are present → return error
                if (dto.studentData != null && dto.studentData.Any() && dto.studentData.All(s => s.AttendanceStatus == true))
                {
                    return BadRequest(new { Message = "only send absent students if full students present leave studentData null." });
                }
                var result = await _attendanceinterface.GetAttendancelogAsync(dto);

                // Initialize absent student list
                List<object> absentStudents = new List<object>();

                if (dto.studentData != null && dto.studentData.Any())
                {
                    absentStudents = dto.studentData
                        .Where(s => s.AttendanceStatus == false)
                        .Select(s => new
                        {
                            StudentId = s.studentid,
                            AttendanceStatus = s.AttendanceStatus
                        })
                        .Cast<object>() // To make it compatible with List<object>
                        .ToList();
                }

                var response = new
                {
                    schoolId = dto.schoolId,
                    academicyearId = dto.academicyearId,
                    classid = dto.classid,
                    divisionid = dto.divisionid,
                    attendancedate = dto.Attendancedate,
                    studentData = absentStudents
                };

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpGet("get-date-attendance-status-of-class")]
        public async Task<IActionResult> GetDailyAttendanceStatusOfClass(
     int classId,
     int divisionId,
     int academicyearId,
     int schoolId,
     DateOnly date)
        {
            var students = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId&&!s.IsDeleted&&s.AcademicYearId==academicyearId)
                .ToListAsync();

            if (!students.Any())
                return NotFound("No students found for the given class and division.");

            var today = DateOnly.FromDateTime(DateTime.Today);

            // Get attendance log if available
            var attendanceLog = await _context.Attendancelogs
                .Include(log => log.Attendances)
                .FirstOrDefaultAsync(log =>
                    log.ClassId == classId &&
                    log.DivisionId == divisionId &&
                    log.academicyearId == academicyearId &&
                    log.schoolId == schoolId &&
                    log.Attendancedate == date);

            // Build response
            var studentStatusList = students.Select(s =>
            {
                string status;

                var admissionDate = s.AdmissionDate.HasValue
                    ? DateOnly.FromDateTime(s.AdmissionDate.Value)
                    : DateOnly.MinValue;

                if (date < admissionDate)
                {
                    status = "NA"; // Not applicable before admission
                }
                else if (attendanceLog != null)
                {
                    // Check if student is marked absent
                    bool isAbsent = attendanceLog.Attendances.Any(a => a.studentid == s.StudentId);
                    status = isAbsent ? "Absent" : "Present";
                }
                else
                {
                    // No attendance log
                    status = date < today ? "HD" : "Present";
                }

                return new
                {
                    studentId = s.StudentId,
                    rollNo = s.RollNo,
                    admissionprefix=s.AdmissionPrefix,
                    admissionNumber = s.AdmissionNumber,
                    studentCode = $"{s.StudentCodePrefix}{s.StudentCodeNumber}",
                    name = $"{s.FirstName} {(string.IsNullOrWhiteSpace(s.MiddelName) ? "" : s.MiddelName + " ")}{s.LastName}",
                    status
                };
            }).OrderBy(s => s.rollNo).ToList();

            var response = new
            {
                attendanceLogId = attendanceLog?.AttendanceLogId,
                attendancedate = date,
                students = studentStatusList
            };

            return Ok(response);
        }

        [HttpGet("get-attendance-by-dates/{classId}/{divisionId}/{startDate}/{endDate}/{academicyearId}/{schoolId}")]
        public async Task<IActionResult> GetAttendanceLogs(
        int classId, int divisionId, int schoolId, int academicyearId,
        DateOnly startDate, DateOnly endDate)
        {
            var classEntity = await _context.Classes.FindAsync(classId);
            var divisionEntity = await _context.Divisions.FindAsync(divisionId);
            var yearEntity = await _context.AcademicYear.FindAsync(academicyearId);

            if (classEntity == null || divisionEntity == null || yearEntity == null)
                return NotFound("Invalid Class, Division or Academic Year.");

            var studentsInClass = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && s.SchoolId == schoolId)
                .ToListAsync();

            var logs = await _context.Attendancelogs
                .Include(x => x.Attendances)
                .Where(x =>
                    x.ClassId == classId &&
                    x.DivisionId == divisionId &&
                    x.schoolId == schoolId &&
                    x.academicyearId == academicyearId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            var attendanceDict = logs.ToDictionary(
                log => log.Attendancedate,
                log => log.Attendances.Select(a => a.studentid).ToHashSet()
            );

            var attendanceList = new List<AttendanceByDateDTO>();
            var today = DateOnly.FromDateTime(DateTime.Today);

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var dailyAttendance = new List<dateStudentAttendanceDTO>();
                var isLogAvailable = attendanceDict.TryGetValue(date, out var absentIds);

                foreach (var student in studentsInClass)
                {
                    string status;

                    if (student.AdmissionDate > date.ToDateTime(TimeOnly.MinValue))
                    {
                        status = "NA"; // Not Admitted Yet
                    }
                    else if (!isLogAvailable)
                    {
                        status = (date < today) ? "HD" : "Not Marked"; // Past date = Holiday, Future date = Not Marked
                    }
                    else if (absentIds.Contains(student.StudentId))
                    {
                        status = "Absent";
                    }
                    else
                    {
                        status = "Present";
                    }

                    dailyAttendance.Add(new dateStudentAttendanceDTO
                    {
                        Id = student.StudentId,
                        RollNo = student.RollNo,
                        Name = $"{student.FirstName}{(string.IsNullOrWhiteSpace(student.MiddelName) ? " " : " " + student.MiddelName + " ")}{student.LastName}",
                        Status = status
                    });
                }

                attendanceList.Add(new AttendanceByDateDTO
                {
                    Date = date,
                    Students = dailyAttendance
                });
            }

            var response = new detailAttendanceResponseDTO
            {
                Class = classEntity.Name,
                Division = divisionEntity.Name,
                AcademicyearName = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                Attendance = attendanceList
            };

            return Ok(response);
        }
        [HttpGet("get-attendance-of-week-by-class-division/{classId}/{divisionId}/{academicyearId}/{schoolId}")]
        public async Task<IActionResult> GetSevenDayAttendance(int classId, int divisionId, int academicyearId, int schoolId)
        {
            var classEntity = await _context.Classes.FindAsync(classId);
            var divisionEntity = await _context.Divisions.FindAsync(divisionId);
            var yearEntity = await _context.AcademicYear.FindAsync(academicyearId);

            if (classEntity == null || divisionEntity == null || yearEntity == null)
                return NotFound("Invalid Class, Division, or Academic Year.");

            // 1. Calculate the next 7 days
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly startDate = today;
            DateOnly endDate = today.AddDays(6);

            // 2. Load all students for the class/division/school
            var studentsInClass = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && s.SchoolId == schoolId)
                .ToListAsync();

            // 3. Get attendance logs for the 7 days
            var logs = await _context.Attendancelogs
                .Include(x => x.Attendances)
                    .ThenInclude(a => a.students)
                .Where(x =>
                    x.ClassId == classId &&
                    x.DivisionId == divisionId &&
                    x.schoolId == schoolId &&
                    x.academicyearId == academicyearId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            // 4. Build dictionary: Date => Absent StudentId set
            var attendanceDict = new Dictionary<DateOnly, HashSet<int>>();
            var loggedDates = new HashSet<DateOnly>();

            foreach (var log in logs)
            {
                loggedDates.Add(log.Attendancedate); // This date has attendance
                if (!attendanceDict.ContainsKey(log.Attendancedate))
                    attendanceDict[log.Attendancedate] = new HashSet<int>();

                foreach (var att in log.Attendances)
                {
                    attendanceDict[log.Attendancedate].Add(att.studentid); // Only absent students saved
                }
            }

            // 5. Build the attendance list for each day
            List<AttendanceByDateDTO> attendanceList = new();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var dailyAttendance = new List<dateStudentAttendanceDTO>();

                foreach (var student in studentsInClass)
                {
                    string status;

                    if (!loggedDates.Contains(date))
                    {
                        status = "HD"; // Holiday / Not marked
                    }
                    else if (attendanceDict[date].Contains(student.StudentId))
                    {
                        status = "Absent";
                    }
                    else
                    {
                        status = "Present";
                    }

                    dailyAttendance.Add(new dateStudentAttendanceDTO
                    {
                        Id = student.StudentId,
                        RollNo = student.RollNo,
                        Name = $"{student.FirstName}{(string.IsNullOrWhiteSpace(student.MiddelName) ? " " : " " + student.MiddelName + " ")}{student.LastName}",
                        Status = status
                    });
                }

                attendanceList.Add(new AttendanceByDateDTO
                {
                    Date = date,
                    Students = dailyAttendance
                });
            }

            // 6. Final response
            var response = new detailAttendanceResponseDTO
            {
                Class = classEntity.Name,
                Division = divisionEntity.Name,
                AcademicyearName = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                Attendance = attendanceList
            };

            return Ok(response);
        }

        [HttpGet("get-last-seven-day-attendance/{classId}/{divisionId}/{academicYearId}/{schoolId}")]
        public async Task<IActionResult> GetLastSevenDayAttendance(
        int classId, int divisionId, int academicYearId, int schoolId)
        {
            var classEntity = await _context.Classes.FindAsync(classId);
            var divisionEntity = await _context.Divisions.FindAsync(divisionId);
            var yearEntity = await _context.AcademicYear.FindAsync(academicYearId);

            if (classEntity == null || divisionEntity == null || yearEntity == null)
                return NotFound("Invalid Class, Division, or Academic Year.");

            // Date range: today and last 6 days
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly startDate = today.AddDays(-6);

            // Get all students in the class and division
            var studentsInClass = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && s.SchoolId == schoolId)
                .ToListAsync();

            // Get attendance logs for the last 7 days
            var logs = await _context.Attendancelogs
                .Include(x => x.Attendances)
                    .ThenInclude(a => a.students)
                .Where(x =>
                    x.ClassId == classId &&
                    x.DivisionId == divisionId &&
                    x.schoolId == schoolId &&
                    x.academicyearId == academicYearId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= today)
                .ToListAsync();

            // Build dictionary: Date => StudentId => AttendanceStatus
            var attendanceDict = new Dictionary<DateOnly, Dictionary<int, bool>>();
            foreach (var log in logs)
            {
                if (!attendanceDict.ContainsKey(log.Attendancedate))
                    attendanceDict[log.Attendancedate] = new Dictionary<int, bool>();

                foreach (var att in log.Attendances)
                {
                    attendanceDict[log.Attendancedate][att.studentid] = att.AttendanceStatus;
                }
            }

            // Build attendance list day-wise
            var attendanceList = new List<AttendanceByDateDTO>();
            for (var date = startDate; date <= today; date = date.AddDays(1))
            {
                var dailyAttendance = new List<dateStudentAttendanceDTO>();

                foreach (var student in studentsInClass)
                {
                    string status;

                    if (student.AdmissionDate > date.ToDateTime(TimeOnly.MinValue))
                    {
                        status = "NA"; // Not Admitted Yet
                    }
                    else if (attendanceDict.ContainsKey(date))
                    {
                        var dailyDict = attendanceDict[date];

                        if (dailyDict.ContainsKey(student.StudentId))
                        {
                            status = "Absent"; // marked explicitly absent
                        }
                        else
                        {
                            status = "Present"; // attendance log exists, but student not marked absent
                        }
                    }
                    else
                    {
                        status = "HD"; // no attendance log => holiday
                    }

                    dailyAttendance.Add(new dateStudentAttendanceDTO
                    {
                        Id = student.StudentId,
                        RollNo = student.RollNo,
                        Name = $"{student.FirstName}{(string.IsNullOrWhiteSpace(student.MiddelName) ? " " : " " + student.MiddelName + " ")}{student.LastName}",
                        Status = status
                    });
                }

                attendanceList.Add(new AttendanceByDateDTO
                {
                    Date = date,
                    Students = dailyAttendance
                });
            }

            var response = new detailAttendanceResponseDTO
            {
                Class = classEntity.Name,
                Division = divisionEntity.Name,
                AcademicyearName = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                Attendance = attendanceList
            };

            return Ok(response);
        }


        [HttpGet("get-monthly-attendance/{classId}/{divisionId}/{academicYearId}/{schoolId}/{month}/{year}")]
        public async Task<IActionResult> GetMonthlyAttendance(
    int classId, int divisionId, int academicYearId, int schoolId,
    int month, int year)
        {
            var classEntity = await _context.Classes.FindAsync(classId);
            var divisionEntity = await _context.Divisions.FindAsync(divisionId);
            var yearEntity = await _context.AcademicYear.FindAsync(academicYearId);

            if (classEntity == null || divisionEntity == null || yearEntity == null)
                return NotFound("Invalid Class, Division, or Academic Year.");

            // Date range for the month
            DateOnly startDate = new DateOnly(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            DateOnly endDate = new DateOnly(year, month, daysInMonth);
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            // Get all students
            var studentsInClass = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && s.SchoolId == schoolId&&!s.IsDeleted&&s.AcademicYearId==academicYearId)
                .ToListAsync();

            // Get all attendance logs
            var logs = await _context.Attendancelogs
                .Include(x => x.Attendances)
                    .ThenInclude(a => a.students)
                .Where(x =>
                    x.ClassId == classId &&
                    x.DivisionId == divisionId &&
                    x.schoolId == schoolId &&
                    x.academicyearId == academicYearId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            // Build date-to-attendance dictionary
            var attendanceDict = new Dictionary<DateOnly, Dictionary<int, bool>>();
            foreach (var log in logs)
            {
                if (!attendanceDict.ContainsKey(log.Attendancedate))
                    attendanceDict[log.Attendancedate] = new Dictionary<int, bool>();

                foreach (var att in log.Attendances)
                {
                    attendanceDict[log.Attendancedate][att.studentid] = att.AttendanceStatus;
                }
            }

            // Prepare attendance list
            var attendanceList = new List<AttendanceByDateDTO>();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var dailyAttendance = new List<dateStudentAttendanceDTO>();

                foreach (var student in studentsInClass)
                {
                    string status;

                    // Ensure AdmissionDate is valid
                    var admissionDate = student.AdmissionDate.HasValue
                        ? DateOnly.FromDateTime(student.AdmissionDate.Value)
                        : startDate;

                    if (date < admissionDate)
                    {
                        status = "NA"; // Before Admission
                    }
                    else if (attendanceDict.ContainsKey(date))
                    {
                        var dailyDict = attendanceDict[date];

                        if (dailyDict.ContainsKey(student.StudentId))
                        {
                            status = "Absent";
                        }
                        else
                        {
                            status = "Present";
                        }
                    }
                    else
                    {
                        status = date > today ? "Not Marked" : "HD";
                    }

                    dailyAttendance.Add(new dateStudentAttendanceDTO
                    {
                        Id = student.StudentId,
                        RollNo = student.RollNo,
                        Admissionprefix=student.AdmissionPrefix,
                        Admissionnumber=student.AdmissionNumber,
                        Name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                        Status = status
                    });
                }

                attendanceList.Add(new AttendanceByDateDTO
                {
                    Date = date,
                    Students = dailyAttendance
                });
            }

            var response = new detailAttendanceResponseDTO
            {
                Class = classEntity.Name,
                Division = divisionEntity.Name,
                AcademicyearName = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                Attendance = attendanceList
            };

            return Ok(response);
        }

        [HttpGet("get-attendance-by-date-range/{studentId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetStudentAttendanceDetail(
     int studentId, int schoolId, int academicyearId,
     DateOnly startDate, DateOnly endDate)
        {
            var student = await _context.Students.FindAsync(studentId);
            var academicYear = await _context.AcademicYear.FindAsync(academicyearId);

            if (student == null || academicYear == null)
                return NotFound("Invalid student or academic year.");

            // Get all attendance logs in the given date range for the student’s class/division
            var attendanceLogs = await _context.Attendancelogs
                .Include(x => x.Attendances)
                .Where(x =>
                    x.schoolId == schoolId &&
                    x.academicyearId == academicyearId &&
                    x.ClassId == student.ClassId &&
                    x.DivisionId == student.DivisionId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            // Build map: Date => "Present"/"Absent"
            var attendanceMap = new Dictionary<DateOnly, string>();
            foreach (var log in attendanceLogs)
            {
                var attendance = log.Attendances.FirstOrDefault(a => a.studentid == studentId);
                attendanceMap[log.Attendancedate] = attendance != null ? "Absent" : "Present";
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            // Handle null admission date
            if (student.AdmissionDate == null)
            {
                return BadRequest("Admission date not available for this student.");
            }

            var admissionDate = DateOnly.FromDateTime(student.AdmissionDate.Value);


            // Build daily attendance summary with admission date logic
            var attendanceDetails = new List<object>();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                string status;

                if (date < admissionDate)
                {
                    status = "NA"; // Not admitted yet
                }
                else if (attendanceMap.TryGetValue(date, out var value))
                {
                    status = value; // Present or Absent
                }
                else
                {
                    status = date < today ? "HD" : "Not Marked"; // Holiday if past date, Not Marked if future
                }

                attendanceDetails.Add(new
                {
                    date,
                    status
                });
            }

            var response = new
            {
                academicyearname = $"{academicYear.StartDate.Year}-{academicYear.EndDate.Year}",
                studentId = student.StudentId,
                rollNo = student.RollNo,
                name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                gender = student.Gender,
                attendanceDetails
            };

            return Ok(response);
        }

        [HttpGet("StudentAttendanceMonthlycount")]
        public async Task<IActionResult> GetStudentMonthlyAttendanceSummary(
     int studentId, int month, int year)
        {
            var student = await _context.Students.FindAsync(studentId);

            if (student == null)
                return NotFound("Invalid student.");

            // Define date range for the month
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // Load all attendancelogs for the student's class/division/school within the month
            var attendanceLogs = await _context.Attendancelogs
                .Include(x => x.Attendances)
                .Where(x =>
                    x.ClassId == student.ClassId &&
                    x.DivisionId == student.DivisionId &&
                    x.schoolId == student.SchoolId &&
                    x.Attendancedate >= startDate &&
                    x.Attendancedate <= endDate)
                .ToListAsync();

            int presentCount = 0;
            int absentCount = 0;

            foreach (var log in attendanceLogs)
            {
                var attendance = log.Attendances.FirstOrDefault(a => a.studentid == studentId);
                if (attendance != null)
                {
                    // If student is in the log, and AttendanceStatus = false => absent
                    absentCount++;
                }
                else
                {
                    // If not in the log, they were present
                    presentCount++;
                }
            }

            // Response
            var response = new
            {
                studentId,
                month,
                year,
                presentCount,
                absentCount,
                totalMarkedDays = presentCount + absentCount
            };

            return Ok(response);
        }

        [HttpGet("AttendanceTodaySummary")]
        public async Task<IActionResult> GetTodayAttendanceSummary(
     int schoolId,
     int academicYearId,
     int? classId = null,
     int? divisionId = null)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Step 1: Get list of students
            var studentsQuery = _context.Students.AsQueryable();

            studentsQuery = studentsQuery.Where(s =>
                s.SchoolId == schoolId &&
                s.AcademicYearId == academicYearId&&!s.IsDeleted);

            if (classId.HasValue)
                studentsQuery = studentsQuery.Where(s => s.ClassId == classId.Value);

            if (divisionId.HasValue)
                studentsQuery = studentsQuery.Where(s => s.DivisionId == divisionId.Value);

            var studentList = await studentsQuery.ToListAsync();
            var studentIds = studentList.Select(s => s.StudentId).ToList();
            int totalStudents = studentIds.Count;

            // Step 2: Get today's attendance log
            var attendanceLog = await _context.Attendancelogs
                .Include(a => a.Attendances)
                .FirstOrDefaultAsync(a =>
                    a.schoolId == schoolId &&
                    a.academicyearId == academicYearId &&
                    a.Attendancedate == today &&
                    (!classId.HasValue || a.ClassId == classId.Value) &&
                    (!divisionId.HasValue || a.DivisionId == divisionId.Value));

            int present = 0;
            int absent = 0;
            int notMarked = 0;

            if (attendanceLog == null)
            {
                // No attendance log means nothing is marked
                notMarked = totalStudents;
            }
            else
            {
                // Build set of absent student IDs from the log
                var absentIds = attendanceLog.Attendances
                    .Where(a => studentIds.Contains(a.studentid))
                    .Select(a => a.studentid)
                    .ToHashSet();

                foreach (var studentId in studentIds)
                {
                    if (absentIds.Contains(studentId))
                        absent++;
                    else
                        present++;
                }
            }

            double percentage = totalStudents == 0 ? 0 : ((double)present / totalStudents) * 100;

            var response = new
            {
                totalStudents,
                presentStudents = present,
                absentStudents = absent,
                notMarkedStudents = notMarked,
                attendancePercentage = Math.Round(percentage, 2),
                classId,
                divisionId
            };

            return Ok(response);
        }
        [HttpPost("getmonthlyattendance-for-students")]
        public async Task<IActionResult> GetStudentMonthlyAttendance([FromBody] studentattendancemonthdto request)
        {
            Console.WriteLine(" Received request");

            // Parse month
            int month;
            if (!int.TryParse(request.Month.ToString(), out month) || month < 1 || month > 12)
            {
                return BadRequest("Invalid year or month value.");
            }

            int year = request.Year;
            if (year < 1 || year > 9999)
            {
                return BadRequest("Invalid year value.");
            }

            // Fetch student
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .FirstOrDefaultAsync(s => s.StudentId == request.StudentId
                                          && s.AcademicYearId == request.academicyearId
                                          && !s.IsDeleted);

            if (student == null)
                return NotFound("Invalid Student");

            var yearEntity = await _context.AcademicYear.FindAsync(request.academicyearId);
            if (yearEntity == null)
                return NotFound("Invalid Academic Year");

            if (!student.AdmissionDate.HasValue)
                return BadRequest("Student admission date is not available");

            var admissionDateOnly = DateOnly.FromDateTime(student.AdmissionDate.Value);

            // Start & end of month
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddDays(DateTime.DaysInMonth(year, month) - 1);
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Fetch logs for month for this class/division
            var logs = await _context.Attendancelogs
                .Include(l => l.Attendances)
                .Where(l =>
                    l.schoolId == request.schoolId &&
                    l.academicyearId == request.academicyearId &&
                    l.ClassId == student.ClassId &&
                    l.DivisionId == student.DivisionId &&
                    l.Attendancedate != null &&
                    l.Attendancedate >= startDate &&
                    l.Attendancedate <= endDate)
                .ToListAsync();

            // Dictionary: Date -> set of absent students
            var attendanceDict = logs
                .Where(log => log.Attendancedate != null)
                .GroupBy(log => log.Attendancedate)
                .ToDictionary(
                    g => g.Key,
                    g => g.SelectMany(log => log.Attendances ?? new List<Attendance>())
                          .Select(a => a.studentid)
                          .ToHashSet()
                );

            // Build response
            var attendanceDetails = new List<AttendanceDetailsDTO>();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                string status = "NotMarked"; // default

                if (date < admissionDateOnly)
                {
                    status = "NA";
                }
                else if (!attendanceDict.ContainsKey(date))
                {
                    if (date < today)
                        status = "HD";
                    else
                        status = "NotMarked";
                }
                else
                {
                    var absentees = attendanceDict[date];
                    status = absentees.Contains(student.StudentId) ? "Absent" : "Present";
                }

                attendanceDetails.Add(new AttendanceDetailsDTO
                {
                    Date = date,
                    Status = status
                });
            }

            var response = new studentattendancesummarydto
            {
                academicyearname = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                StudentId = student.StudentId,
                RollNo = student.RollNo,
                Name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                AttendanceDetails = attendanceDetails
            };

            return Ok(response);
        }
        [HttpGet("getmonthlyattendance-for-students")]
        public async Task<IActionResult> GetStudentMonthlyAttendance(
    [FromQuery] int studentId,
    [FromQuery] int schoolId,
    [FromQuery] int academicyearId,
    [FromQuery] int year,
    [FromQuery] int month)
        {
            Console.WriteLine(" Received GET request");

            if (year < 1 || year > 9999 || month < 1 || month > 12)
                return BadRequest("Invalid year or month");

            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .FirstOrDefaultAsync(s => s.StudentId == studentId&&!s.IsDeleted);

            if (student == null)
                return NotFound("Invalid Student");

            var yearEntity = await _context.AcademicYear.FindAsync(academicyearId);
            if (yearEntity == null)
                return NotFound("Invalid Academic Year");

            if (!student.AdmissionDate.HasValue)
                return BadRequest("Student admission date missing");

            DateOnly admissionDateOnly;
            try
            {
                admissionDateOnly = DateOnly.FromDateTime(student.AdmissionDate.Value);
            }
            catch (Exception ex)
            {
                return BadRequest($"Invalid admission date: {ex.Message}");
            }

            DateOnly startDate = new DateOnly(year, month, 1);
            DateOnly endDate = startDate.AddDays(DateTime.DaysInMonth(year, month) - 1);
            var today = DateOnly.FromDateTime(DateTime.Today);

            var logs = await _context.Attendancelogs
                .Include(l => l.Attendances)
                .Where(l =>
                    l.schoolId == schoolId &&
                    l.academicyearId == academicyearId &&
                    l.Attendancedate != null &&
                    l.Attendancedate >= startDate &&
                    l.Attendancedate <= endDate)
                .ToListAsync();

            var attendanceDict = logs
     .Where(log => log.Attendancedate != null)
     .GroupBy(log => log.Attendancedate)
     .ToDictionary(
         g => g.Key,
         g => g.SelectMany(log => log.Attendances ?? new List<Attendance>())
               .Select(a => a.studentid)
               .ToHashSet()
     );


            var attendanceDetails = new List<AttendanceDetailsDTO>();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                string status;

                if (date < admissionDateOnly)
                {
                    status = "NA";
                }
                else if (!attendanceDict.ContainsKey(date))
                {
                    if (date < today)
                        status = "HD";
                    else if (date == today)
                        status = "Not Marked";
                    else
                        status = "NotMarked";
                }
                else
                {
                    var absentees = attendanceDict[date];
                    status = absentees.Contains(student.StudentId) ? "Absent" : "Present";
                }

                attendanceDetails.Add(new AttendanceDetailsDTO
                {
                    Date = date,
                    Status = status
                });
            }

            var response = new studentattendancesummarydto
            {
                academicyearname = $"{yearEntity.StartDate.Year}-{yearEntity.EndDate.Year}",
                StudentId = student.StudentId,
                RollNo = student.RollNo,
                Name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                AttendanceDetails = attendanceDetails
            };

            return Ok(response);
        }
        [HttpGet("export-monthly-attendance")]
        public async Task<IActionResult> ExportMonthlyAttendance(int classId, int divisionId, int academicYearId, int month, int year)
        {
            var students = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId&&!s.IsDeleted)
                .OrderBy(s => s.RollNo)
                .ToListAsync();

            if (students == null || !students.Any())
                return NotFound("No students found for the given class and division.");

            var attendanceLogs = await _context.Attendancelogs
                .Where(al => al.ClassId == classId && al.DivisionId == divisionId
                    && al.academicyearId == academicYearId
                    && al.Attendancedate.Month == month && al.Attendancedate.Year == year)
                .ToListAsync();

            var logIds = attendanceLogs.Select(al => al.AttendanceLogId).ToList();

            var attendanceMap = await _context.attendances
                .Where(a => a.AttendancelogId.HasValue && logIds.Contains(a.AttendancelogId.Value))
                .ToListAsync();

            int daysInMonth = DateTime.DaysInMonth(year, month);
            var dateHeaders = Enumerable.Range(1, daysInMonth)
                .Select(day => new DateOnly(year, month, day))
                .ToList();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Monthly Attendance");

            // 🔸 Header row
            worksheet.Cells[1, 1].Value = "Admission No"; // NEW
            worksheet.Cells[1, 2].Value = "Roll No";
            worksheet.Cells[1, 3].Value = "Student Name";

            for (int i = 0; i < dateHeaders.Count; i++)
            {
                worksheet.Cells[1, i + 4].Value = dateHeaders[i].ToString("dd-MM-yyyy");
            }

            int currentRow = 2;

            foreach (var student in students)
            {
                // 🔸 Combine prefix and number
                var admissionNo = $"{student.AdmissionPrefix ?? ""}{student.AdmissionNumber ?? ""}".Trim();

                worksheet.Cells[currentRow, 1].Value = admissionNo;
                worksheet.Cells[currentRow, 2].Value = student.RollNo;
                worksheet.Cells[currentRow, 3].Value = $"{student.FirstName} {student.MiddelName ?? ""} {student.LastName}".Trim();

                for (int i = 0; i < dateHeaders.Count; i++)
                {
                    var date = dateHeaders[i];

                    if (date > DateOnly.FromDateTime(DateTime.UtcNow.Date))
                    {
                        worksheet.Cells[currentRow, i + 4].Value = "Not Marked";
                        continue;
                    }

                    var log = attendanceLogs.FirstOrDefault(al => al.Attendancedate == date);

                    if (log != null)
                    {
                        var attendance = attendanceMap
                            .FirstOrDefault(a => a.AttendancelogId == log.AttendanceLogId && a.studentid == student.StudentId);

                        if (attendance != null)
                        {
                            worksheet.Cells[currentRow, i + 4].Value = attendance.AttendanceStatus ? "P" : "A";
                        }
                        else
                        {
                            worksheet.Cells[currentRow, i + 4].Value = "HD";
                        }
                    }
                    else
                    {
                        worksheet.Cells[currentRow, i + 4].Value = "HD";
                    }
                }

                currentRow++;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            string fileName = $"Attendance_{month}_{year}.xlsx";
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            return File(stream, contentType, fileName);
        }

        // make sure EPPlus namespace present

[HttpPost("import-monthly-attendance")]
public async Task<IActionResult> ImportMonthlyAttendance(IFormFile file, int academicYearId, int schoolId)
{
    if (file == null || file.Length == 0)
        return BadRequest(new { errorMessage = "No file uploaded." });

    // EPPlus license context (if using EPPlus)
    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    var errorMessages = new List<string>();
    var attendancesToAdd = new List<Attendance>();
    var existingLogs = new Dictionary<(DateOnly, int, int), Attendancelog>();
    
    // Track if we have any valid data rows
    var validDataRowCount = 0;

    using var package = new ExcelPackage(file.OpenReadStream());
    var worksheet = package.Workbook.Worksheets[0];
    int rowCount = worksheet.Dimension?.Rows ?? 0;
    int colCount = worksheet.Dimension?.Columns ?? 0;

    if (rowCount < 2 || colCount < 5)
        return BadRequest(new { errorMessage = "Excel file doesn't contain expected rows/columns." });

    // === Step 1: Extract date columns from header row ===
    var dateColumns = new Dictionary<int, DateOnly>();
    for (int col = 5; col <= colCount; col++)
    {
        var headerText = worksheet.Cells[1, col].Text?.Trim();
        if (string.IsNullOrWhiteSpace(headerText))
            continue;

        if (DateTime.TryParseExact(headerText, "dd-MM-yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime parsedDt))
        {
            dateColumns[col] = DateOnly.FromDateTime(parsedDt);
        }
        else
        {
            return BadRequest(new
            {
                errorMessage = $"Invalid date format in column {col}. Expected format is 'dd-MM-yyyy'."
            });
        }
    }

    // Check if we have any date columns
    if (!dateColumns.Any())
    {
        return BadRequest(new { errorMessage = "No valid date columns found in the Excel file." });
    }

    var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
    var istNow = TimeZoneInfo.ConvertTime(DateTime.UtcNow, ist);
    var today = DateOnly.FromDateTime(istNow);

    // === Step 2: Iterate student rows ===
    for (int row = 2; row <= rowCount; row++)
    {
        string className = worksheet.Cells[row, 1].Text.Trim();
        string divisionName = worksheet.Cells[row, 2].Text.Trim();
        string rollNoText = worksheet.Cells[row, 3].Text.Trim();
        string studentRawText = worksheet.Cells[row, 4].Text.Trim();

        // Check if this row has any data at all
        bool hasAnyData = !string.IsNullOrWhiteSpace(className) ||
                         !string.IsNullOrWhiteSpace(divisionName) ||
                         !string.IsNullOrWhiteSpace(rollNoText) ||
                         !string.IsNullOrWhiteSpace(studentRawText);

        // Check if this row has any attendance data
        bool hasAttendanceData = false;
        foreach (var kvp in dateColumns)
        {
            int col = kvp.Key;
            string status = worksheet.Cells[row, col].Text?.Trim().ToUpper() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(status) && status != "HD")
            {
                hasAttendanceData = true;
                break;
            }
        }

        // If no data in this row, skip it
        if (!hasAnyData && !hasAttendanceData)
            continue;

        // If we have some data, increment the valid row counter
        if (hasAnyData)
            validDataRowCount++;

        // Continue with existing validation logic...
        if (!int.TryParse(rollNoText, out int rollNo))
        {
            errorMessages.Add($"Invalid Roll No at row {row}");
            continue;
        }

        // Rest of the existing validation and processing logic...
        // (Keep all existing validation logic for class, division, student matching, etc.)
        
        var classMatches = await _context.Classes
            .Where(c => c.Name.Trim().ToLower() == className.Trim().ToLower())
            .ToListAsync();

        if (classMatches.Count == 0)
        {
            errorMessages.Add($"Class not found at row {row}: '{className}'");
            continue;
        }
        if (classMatches.Count > 1)
        {
            errorMessages.Add($"Duplicate class entries found for the Class name '{className}' at row {row}. Please ensure class names are unique in database.");
            continue;
        }
        var classObj = classMatches.First();

        var divisionMatches = await _context.Divisions
            .Where(d => d.Name.Trim().ToLower() == divisionName.Trim().ToLower() && d.ClassId == classObj.ClassId)
            .ToListAsync();

        if (divisionMatches.Count == 0)
        {
            errorMessages.Add($"Division not found at row {row}: '{divisionName}'");
            continue;
        }
        if (divisionMatches.Count > 1)
        {
            errorMessages.Add($"Duplicate division entries found for name '{divisionName}' at row {row}. Please ensure division names are unique.");
            continue;
        }
        var divisionObj = divisionMatches.First();

        if (classObj == null || divisionObj == null)
        {
            errorMessages.Add($"Class or Division not found at row {row} (Class: {className}, Division: {divisionName})");
            continue;
        }

        var knownStatuses = new[] { "P", "A", "AB", "HD", "ABSENT" };
        var words = studentRawText.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        if (words.Count > 0 && knownStatuses.Contains(words.Last().ToUpper()))
        {
            words.RemoveAt(words.Count - 1);
        }
        string cleanedName = string.Join(" ", words).Trim().ToLower();

        var possibleStudents = await _context.Students
            .Where(s =>
                s.ClassId == classObj.ClassId &&
                s.DivisionId == divisionObj.DivisionId &&
                s.RollNo == rollNo)
            .ToListAsync();

        if (!possibleStudents.Any())
        {
            errorMessages.Add($"No student found by Roll No: {rollNo}, Class: {className}, Division: {divisionName} at row {row}");
            continue;
        }

        var matchedStudent = possibleStudents.FirstOrDefault(s =>
        {
            string dbName = $"{s.FirstName} {s.MiddelName} {s.LastName}".Trim().Replace("  ", " ").ToLower();
            return dbName.Contains(cleanedName) || cleanedName.Contains(dbName);
        });

        if (matchedStudent == null)
        {
            var dbNames = possibleStudents.Select(s => $"{s.FirstName} {s.MiddelName} {s.LastName}".Trim()).ToList();
            errorMessages.Add($"Name mismatch at row {row}: Excel = '{studentRawText}', DB candidates = [{string.Join(" | ", dbNames)}]");
            continue;
        }

        // === Step 3: Read attendance for each date ===
        foreach (var kvp in dateColumns)
        {
            int col = kvp.Key;
            DateOnly date = kvp.Value;
            string status = worksheet.Cells[row, col].Text?.Trim().ToUpper() ?? string.Empty;

            if (date > today && !string.IsNullOrWhiteSpace(status) && status != "HD")
            {
                return BadRequest(new
                {
                    errorMessage = $"Future attendance date '{date:dd-MM-yyyy}' found in column {col}. Attendance for future dates is not allowed."
                });
            }

            if (string.IsNullOrWhiteSpace(status) || status == "HD")
                continue;

            var logKey = (date, classObj.ClassId, divisionObj.DivisionId);

            if (!existingLogs.ContainsKey(logKey))
            {
                var existingLog = await _context.Attendancelogs
                    .FirstOrDefaultAsync(al =>
                        al.Attendancedate == date &&
                        al.ClassId == classObj.ClassId &&
                        al.DivisionId == divisionObj.DivisionId);

                if (existingLog != null)
                {
                    existingLogs[logKey] = existingLog;
                }
                else
                {
                    var newLog = new Attendancelog
                    {
                        Attendancedate = date,
                        ClassId = classObj.ClassId,
                        DivisionId = divisionObj.DivisionId,
                        academicyearId = academicYearId,
                        schoolId = schoolId,
                        IsAttendanceMarked = true
                    };

                    _context.Attendancelogs.Add(newLog);
                    await _context.SaveChangesAsync();
                    existingLogs[logKey] = newLog;
                }
            }

            var logId = existingLogs[logKey].AttendanceLogId;

            var existingAttendance = await _context.attendances
                .FirstOrDefaultAsync(a => a.studentid == matchedStudent.StudentId && a.AttendancelogId == logId);

            if (status == "A" || status == "AB" || status == "ABSENT")
            {
                if (existingAttendance == null)
                {
                    attendancesToAdd.Add(new Attendance
                    {
                        studentid = matchedStudent.StudentId,
                        AttendancelogId = logId,
                        AttendanceStatus = false
                    });
                }
            }
            else
            {
                if (existingAttendance != null)
                {
                    _context.attendances.Remove(existingAttendance);
                }
            }
        }
    }

    // === NEW VALIDATION: Check if we have any valid data rows ===
    if (validDataRowCount == 0)
    {
        return BadRequest(new { errorMessage = "Excel file contains no valid student data rows. Please ensure the file has proper student information." });
    }

    // === Save attendance records ===
    if (attendancesToAdd.Any())
    {
        await _context.attendances.AddRangeAsync(attendancesToAdd);
    }

    await _context.SaveChangesAsync();

    // === Return response ===
    if (errorMessages.Any())
    {
        return BadRequest(new
        {
            errorMessage = string.Join(" | ", errorMessages)
        });
    }

    return Ok(new
    {
        message = $"Attendance imported successfully. Processed {validDataRowCount} student records."
    });
}

        [HttpGet("download-attendance-template")]
        public IActionResult DownloadAttendanceTemplate()
        {
            // ✅ Use current date
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            string today = new DateTime(year, month, 1).ToString("dd-MM-yyyy");


            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Attendance Template");

            // === Row 1: Headers ===
            worksheet.Cells[1, 1].Value = "Class";
            worksheet.Cells[1, 2].Value = "Division";
            worksheet.Cells[1, 3].Value = "Roll No";
            worksheet.Cells[1, 4].Value = "Student Name";

            // ✅ Only one date column (today or first of month)
            worksheet.Cells[1, 5].Value = today;

            worksheet.Cells.AutoFitColumns();

            var fileBytes = package.GetAsByteArray();
            string fileName = $"Attendance_Template_{month}_{year}.xlsx";

            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        [HttpGet("teacher-attendance-percentage")]
        public async Task<IActionResult> GetAttendancePercentage(
     [FromQuery] string teacherId,
     [FromQuery] int classId,
     [FromQuery] int divisionId,
     [FromQuery] int month,
     [FromQuery] int year,
     [FromQuery] int academicYearId)
        {
            try
            {
                var result = await _attendanceinterface.GetAttendancePercentageByClassTeacherAsync(
                    teacherId, classId, divisionId, month, year, academicYearId);

                if (result == null)
                    return NotFound(new { message = "Teacher is not assigned to the specified class/division or not a class teacher." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
        [HttpGet("weekly-attendance/class-teacher")]
        public async Task<IActionResult> GetWeeklyAttendanceForClassTeacher(
    string teacherId, int month, int year, int academicYearId, int schoolId)
        {
            var result = await _attendanceinterface.GetWeeklyAttendanceAsync(teacherId, month, year, academicYearId, schoolId);
            return Ok(result);
        }


    }
}

//        //[HttpPost("takeattendanceofstudents")]
//        //public async Task<IActionResult> SaveAttendance([FromBody] AttendanceDTO attendanceDTO)
//        //{
//        //    if (attendanceDTO == null)
//        //    {
//        //        return BadRequest("Invalid attendance data.");
//        //    }

//        //    try
//        //    {
//        //        var addedAttendances = await _attendanceinterface.GetAttendancesAsync(attendanceDTO);

//        //        if (addedAttendances == null || !addedAttendances.Any())
//        //        {
//        //            return Ok(new { message="All students are present. Attendance has been marked." });
//        //        }

//        //        var attendanceResponse = AttendanceMapper.ToAttendanceDTO(addedAttendances);
//        //        return Ok(attendanceResponse);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return BadRequest(ex.Message);
//        //    }
//        //}
//        [HttpPost("takeattendanceofstudents")]
//        public async Task<IActionResult> SaveAttendance([FromBody] AttendanceDTO attendanceDTO)
//        {
//            if (attendanceDTO == null)
//            {
//                return BadRequest(new { message = "Invalid attendance data." });
//            }

//            try
//            {
//                var addedAttendances = await _attendanceinterface.GetAttendancesAsync(attendanceDTO);

//                // Add the attendance status message and absent students to the response
//                var attendanceResponse = new
//                {
//                    Message = (addedAttendances == null || !addedAttendances.Any())
//                                ? " Attendance taken successfully."
//                                : " Absent students are listed below.",
//                    AbsentStudents = addedAttendances?.Select(att => AttendanceMapper.ToGetattendanceDTO(att)).ToList() ?? new List<GetattendanceDTO>()
//                };

//                return Ok(attendanceResponse);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { errormessage = ex.Message });
//            }
//        }

//        [HttpPut("update-attendanceofstudents/{attendanceid:int}")]
//        public async Task<IActionResult> UpdateAttendance(int attendanceid, UpdateattendanceDTO updto)
//        {
//            var attendanceDTO = updto.ToUpdateattendanceDTO();

//            var newattendance = await _attendanceinterface.UpdateAttendanceAsync(attendanceid, attendanceDTO);

//            if (newattendance is null) return NotFound(new { message = "No data found" });

//            return Ok(newattendance.ToGetattendanceDTO());
//        }
//        [HttpGet("get-attendance-by-dates/{classId}/{divisionId}/{startDate}/{endDate}/{academicyearId}/{schoolId}")]
//        public async Task<IActionResult> GetAttendanceForDateRange(int classId, int divisionId, DateTime startDate, DateTime endDate, int academicyearId, int schoolId)
//        {
//            // Convert DateTime to DateOnly for easier manipulation
//            var start = DateOnly.FromDateTime(startDate);
//            var end = DateOnly.FromDateTime(endDate);

//            var result = await _attendanceinterface.GetAttendanceForDateRangeAsync(classId, divisionId, start, end, academicyearId, schoolId);

//            string? className = null;
//            string? divisionName = null;
//            string? academicyearname = null;

//            if (result.Attendances != null && result.Attendances.Any())
//            {
//                // If attendance records are found, get the class and division names from the first record
//                var firstAttendance = result.Attendances.First();
//                className = firstAttendance.Classes?.Name;
//                divisionName = firstAttendance.Divisions?.Name;
//                academicyearname = $"{firstAttendance.academicyear.StartDate.Year}-{firstAttendance.academicyear.EndDate.Year}";
//            }
//            else
//            {
//                // If no attendance records found, directly fetch the class and division names using classId and divisionId
//                var classEntity = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == classId);
//                var divisionEntity = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == divisionId);
//                var academicEntity = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicyearId);

//                if (classEntity != null)
//                {
//                    className = classEntity.Name;
//                }

//                if (divisionEntity != null)
//                {
//                    divisionName = divisionEntity.Name;
//                }
//                if (academicEntity != null)
//                {
//                    academicyearname = $"{academicEntity.StartDate.Year}-{academicEntity.EndDate.Year}";
//                }

//            }

//            // Map to DTO
//            var classAttendanceDTO = PreviousattendanceMapper.ToClassAttendanceDTO(
//                className,
//                divisionName,
//                academicyearname,
//                result.Attendances,
//                result.AllStudents,
//                result.AttendanceLogs,
//                result.Dates
//            );

//            return Ok(classAttendanceDTO);
//        }

//        [HttpGet("getprevioussevendays-attendance-of-class-onload/{teacherId}/{academicyearId}/{schoolId}")]
//        public async Task<IActionResult> GetAttendanceForTeacher(string teacherId, int academicyearId, int schoolId)
//        {
//            var result = await _attendanceinterface.GetAttendanceForTeacherLast7DaysAsync(teacherId, academicyearId, schoolId);

//            // Initialize className and divisionName as null
//            string? className = null;
//            string? divisionName = null;
//            string? academicyearname = null;

//            if (result.Attendances != null && result.Attendances.Any())
//            {
//                var firstAttendance = result.Attendances.First();
//                className = firstAttendance.Classes?.Name;
//                divisionName = firstAttendance.Divisions?.Name;
//                academicyearname = $"{firstAttendance.academicyear.StartDate.Year}-{firstAttendance.academicyear.EndDate.Year}";

//            }
//            else
//            {
//                // If no attendance records found, get class and division names based on the teacher's assigned class
//                var assignTeacher = await _context.Assignteachers
//                    .Include(at => at.Class)
//                    .Include(at => at.division)
//                    .FirstOrDefaultAsync(at => at.teacher_id == teacherId);
//                var academicEntity = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicyearId);



//                if (assignTeacher != null)
//                {
//                    className = assignTeacher.Class?.Name;
//                    divisionName = assignTeacher.division?.Name;

//                }
//                if (academicEntity != null)
//                {
//                    academicyearname = $"{academicEntity.StartDate.Year}-{academicEntity.EndDate.Year}";
//                }

//            }

//            // Call the mapper to create the DTO
//            var classAttendanceDTO = PreviousattendanceMapper.ToClassAttendanceDTO(
//                className,
//                divisionName,
//                academicyearname,
//                result.Attendances,
//                result.AllStudents,
//                result.AttendanceLogs,
//                result.Dates
//            );

//            return Ok(classAttendanceDTO);
//        }
//        [HttpGet("getpreviousdays-attendance-of-class-by-date/{classId}/{divisionId}/{date}/{academicyearId}/{schoolId}")]
//        public async Task<IActionResult> GetAttendanceFordate(DateOnly date, int classId, int divisionId, int academicyearId, int schoolId)
//        {

//            var result = await _attendanceinterface.GetAttendanceByDateClassDivisionAsync(date, classId, divisionId, academicyearId, schoolId);

//            string? className = null;
//            string? divisionName = null;
//            string? academicyearname = null;

//            if (result.Attendances != null && result.Attendances.Any())
//            {
//                // If attendance records are found, get the class and division names from the first record
//                var firstAttendance = result.Attendances.First();
//                className = firstAttendance.Classes?.Name;
//                divisionName = firstAttendance.Divisions?.Name;
//                academicyearname = $"{firstAttendance.academicyear.StartDate.Year}-{firstAttendance.academicyear.EndDate.Year}";
//            }
//            else
//            {
//                // If no attendance records found, directly fetch the class and division names using classId and divisionId
//                var classEntity = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == classId);
//                var divisionEntity = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == divisionId);
//                var academicEntity = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicyearId);

//                if (classEntity != null)
//                {
//                    className = classEntity.Name;
//                }

//                if (divisionEntity != null)
//                {
//                    divisionName = divisionEntity.Name;
//                }
//                if (academicEntity != null)
//                {
//                    academicyearname = $"{academicEntity.StartDate.Year}-{academicEntity.EndDate.Year}";
//                }

//            }
//            var classAttendanceDTO = PreviousattendanceMapper.ToClassAttendanceDTO(
//               className,
//               divisionName,
//                 academicyearname,
//               result.Attendances,
//               result.AllStudents,
//               result.AttendanceLogs,
//               result.Dates
//           );
//            return Ok(classAttendanceDTO);
//        }

//        //[HttpPost("getmonthlyattendance")]
//        //public async Task<IActionResult> GetMonthlyAttendance([FromBody] AttendanceMonthRequestDTO attendanceMonthDTO)
//        //{
//        //    if (attendanceMonthDTO == null)
//        //    {
//        //        return BadRequest(new { message = "Invalid request data." });
//        //    }
//        //    // Check if the school exists
//        //    var schoolExists = await _context.Schools.AnyAsync(s => s.Id == attendanceMonthDTO.schoolId);
//        //    if (!schoolExists)
//        //    {
//        //        return NotFound(new { message = "The provided School ID does not exist." });
//        //    }

//        //    try
//        //    {
//        //        // Fetch attendance data for the month using the service
//        //        var result = await _attendanceinterface.GetMonthlyAttendancesAsync(
//        //            attendanceMonthDTO.ClassId, attendanceMonthDTO.DivisionId, attendanceMonthDTO.Month, attendanceMonthDTO.Year, attendanceMonthDTO.academicyearId, attendanceMonthDTO.schoolId);

//        //        // Fetch class and division names
//        //        var classEntity = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == attendanceMonthDTO.ClassId);
//        //        var divisionEntity = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == attendanceMonthDTO.DivisionId);
//        //        var academicyearEntity = await _context.AcademicYear.FirstOrDefaultAsync(d => d.AcademicYearId == attendanceMonthDTO.academicyearId);
//        //        if (academicyearEntity == null)
//        //        {
//        //            return NotFound(new { message = "The provided Academic Year  does not exist." });
//        //        }
//        //        if (classEntity == null)
//        //        {
//        //            return NotFound(new { message = "The provided class does not exist." });
//        //        }
//        //        if (divisionEntity == null)
//        //        {
//        //            return NotFound(new { message = "The provided division does not exist." });
//        //        }
//        //        string? className = classEntity?.Name;
//        //        string? divisionName = divisionEntity?.Name;

//        //        string? academicYearName = $"{academicyearEntity.StartDate.Year}-{academicyearEntity.EndDate.Year}";

//        //        // Map the data to DTO format
//        //        var classAttendanceDTO = PreviousattendanceMapper.ToClassAttendanceDTO(
//        //            className,
//        //            divisionName,
//        //            academicYearName,
//        //            result.Attendances,
//        //            result.AllStudents,
//        //            result.AttendanceLogs,
//        //            result.Dates
//        //        );

//        //        return Ok(classAttendanceDTO);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        // Catch any exceptions and return a detailed error response
//        //        return StatusCode(500, new { errorMessage = ex.Message });
//        //    }
//        //}

//        [HttpGet("get-attendance-of-week-by-class-division/{classId}/{divisionId}/{academicyearId}/{schoolId}")]
//        public async Task<IActionResult> GetAttendanceForWeek(int classId, int divisionId, int academicyearId, int schoolId)
//        {
//            var result = await _attendanceinterface.GetAttendanceForCurrentWeekAsync(classId, divisionId, academicyearId, schoolId);

//            string? className = null;
//            string? divisionName = null;
//            string? academicyearname = null;

//            if (result.Attendances != null && result.Attendances.Any())
//            {
//                // If attendance records are found, get the class and division names from the first record
//                var firstAttendance = result.Attendances.First();
//                className = firstAttendance.Classes?.Name;
//                divisionName = firstAttendance.Divisions?.Name;
//                academicyearname = $"{firstAttendance.academicyear.StartDate.Year}-{firstAttendance.academicyear.EndDate.Year}";
//            }
//            else
//            {
//                // If no attendance records found, directly fetch the class and division names using classId and divisionId
//                var classEntity = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == classId);
//                var divisionEntity = await _context.Divisions.FirstOrDefaultAsync(d => d.DivisionId == divisionId);
//                var academicyearEntity = await _context.AcademicYear.FirstOrDefaultAsync(d => d.AcademicYearId == academicyearId);
//                if (academicyearEntity == null)
//                {
//                    return NotFound(new { message = "The provided Academic Year  does not exist." });
//                }
//                if (classEntity == null)
//                {
//                    return NotFound(new { message = "The provided class does not exist." });
//                }
//                if (divisionEntity == null)
//                {
//                    return NotFound(new { message = "The provided division does not exist." });
//                }


//                if (classEntity != null)
//                {
//                    className = classEntity.Name;
//                }

//                if (divisionEntity != null)
//                {
//                    divisionName = divisionEntity.Name;
//                }
//                if (academicyearEntity != null)
//                {

//                    string? academicYearName = $"{academicyearEntity.StartDate.Year}-{academicyearEntity.EndDate.Year}";
//                }
//            }

//            var classAttendanceDTO = PreviousattendanceMapper.ToClassAttendanceDTO(
//                className,
//                divisionName,
//                academicyearname,
//                result.Attendances,
//                result.AllStudents,
//                result.AttendanceLogs,
//                result.Dates
//            );
//            return Ok(classAttendanceDTO);
//        }
//        [HttpGet("get-attendance-of-week-by-student/{studentId}/{schoolId}/{academicyearId}")]
//        public async Task<IActionResult> GetAttendanceForStudent(int studentId, int academicyearId, int schoolId)
//        {
//            // Fetch the student details and their attendance data for the current week
//            var result = await _attendanceinterface.GetAttendanceForCurrentWeekByStudentAsync(studentId, academicyearId, schoolId);

//            // Check if no attendance records exist for the student
//            if (!result.Attendances.Any() && !result.AttendanceLogs.Any())
//            {
//                return NotFound("Attendance records not found.");
//            }

//            // Fetch student information directly
//            var student = await _context.Students
//                .FirstOrDefaultAsync(s => s.StudentId == studentId);

//            if (student == null)
//            {
//                return NotFound("Student not found.");
//            }
//            var academics = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicyearId);
//            if (student == null)
//            {
//                return NotFound("Academic year not found ");
//            }
//            var schools = await _context.Schools.FirstOrDefaultAsync(a => a.Id == schoolId);
//            if (student == null)
//            {
//                return NotFound("School not found.");
//            }



//            // Call the mapper to convert to the DTO for student attendance summary
//            var studentAttendanceDTO = studentattendancesummaryMapper.ToStudentAttendanceSummaryDTO(
//                student,               // Student information
//                academics,

//                result.Attendances,    // Attendance records for the student
//                result.AttendanceLogs, // Attendance logs
//                result.Dates           // List of dates for the past week
//            );

//            // Return the formatted student attendance data
//            return Ok(studentAttendanceDTO);
//        }

//        [HttpPost("getmonthlyattendance-for-students")]
//        public async Task<IActionResult> GetMonthlyAttendanceforstudents([FromBody] studentattendancemonthdto studentattendanceMonthDTO)
//        {
//            if (studentattendanceMonthDTO == null)
//            {
//                return BadRequest(new { message = "Invalid request data." });
//            }

//            try
//            {
//                var student = await _context.Students
//                .FirstOrDefaultAsync(s => s.StudentId == studentattendanceMonthDTO.StudentId && s.AcademicYearId == studentattendanceMonthDTO.academicyearId && s.SchoolId == studentattendanceMonthDTO.schoolId);
//                var academicyear = await _context.AcademicYear
//              .FirstOrDefaultAsync(s => s.AcademicYearId == studentattendanceMonthDTO.academicyearId && s.SchoolId == studentattendanceMonthDTO.schoolId);

//                // Fetch attendance data for the month using the service
//                var result = await _attendanceinterface.GetMonthlyAttendanceByStudentAsync(
//                    studentattendanceMonthDTO.StudentId, studentattendanceMonthDTO.Month, studentattendanceMonthDTO.Year, studentattendanceMonthDTO.academicyearId, studentattendanceMonthDTO.schoolId);

//                if (!result.Attendances.Any() && !result.AttendanceLogs.Any())
//                {
//                    return NotFound("Attendance records not found.");
//                }
//                // Map the data to DTO format
//                var classAttendanceDTO = studentattendancesummaryMapper.ToStudentAttendanceSummaryDTO(
//                    student,
//                    academicyear,
//                    result.Attendances,
//                    result.AttendanceLogs,
//                    result.Dates
//                );

//                return Ok(classAttendanceDTO);
//            }
//            catch (Exception ex)
//            {
//                // Catch any exceptions and return a detailed error response
//                return StatusCode(500, new { errorMessage = ex.Message });
//            }
//        }

//        [HttpGet("GetMonthAttendance")]
//        public async Task<IActionResult> GetAttendancemonths([FromQuery] int classId, [FromQuery] int divisionId, [FromQuery] int schoolId, [FromQuery] int academicYearId, [FromQuery] int month, [FromQuery] int year)
//        {
//            var result = await _attendanceinterface.GetAttendanceAsync(classId, divisionId, schoolId, academicYearId, month, year);

//            if (result == null)
//                return NotFound();

//            return Ok(result);
//        }

//        //    [HttpGet("get-attendance-today")]
//        //    public async Task<IActionResult> GetTodayAttendance(
//        //[FromQuery] int schoolId,
//        //[FromQuery] int academicYearId,
//        //[FromQuery] int? classId = null,
//        //[FromQuery] int? divisionId = null)
//        //    {
//        //        try
//        //        {
//        //            // Check if the required filters are provided
//        //            if (schoolId <= 0 || academicYearId <= 0)
//        //            {
//        //                return BadRequest(new { message = "School ID and Academic Year ID are required." });
//        //            }

//        //            // Fetch the current date (without time part)
//        //            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

//        //            // Debugging: Log current date
//        //            Console.WriteLine($"Current Date: {currentDate}");

//        //            // Determine the query based on filters
//        //            var query = _context.Attendancelogs.AsQueryable()
//        //                .Where(a => a.schoolId == schoolId && a.academicyearId == academicYearId && a.Attendancedate == currentDate);

//        //            // Debugging: Log query before filters
//        //            Console.WriteLine($"Initial Query (Before Filters): {query}");

//        //            // If classId filter is applied, further filter by classId
//        //            if (classId.HasValue)
//        //            {
//        //                query = query.Where(a => a.ClassId == classId);

//        //                // If divisionId filter is applied, further filter by divisionId
//        //                if (divisionId.HasValue)
//        //                {
//        //                    query = query.Where(a => a.DivisionId == divisionId);
//        //                }
//        //                else if (divisionId.HasValue && !classId.HasValue)
//        //                {
//        //                    return BadRequest(new { message = "Division filter cannot be applied without a class filter." });
//        //                }
//        //            }

//        //            // Debugging: Log final query after all filters
//        //            Console.WriteLine($"Final Query (After Filters): {query}");

             
//        //            // Get the attendance data
//        //            var attendanceRecords = await query.ToListAsync();

//        //            // Check if there are any attendance records returned
//        //            if (attendanceRecords.Count == 0)
//        //            {
//        //                return Ok(new { message = "No attendance records found for today." });
//        //            }

//        //            // Count present and absent students
//        //            var totalPresent = attendanceRecords.Count(a => a.IsAttendanceMarked == true);
//        //            var totalAbsent = attendanceRecords.Count(a => a.IsAttendanceMarked == false);
//        //            var totalStudents = attendanceRecords.Count;
//        //            var presentPercentage = totalStudents > 0
//        //        ? (double)totalPresent / totalStudents * 100
//        //        : 0;

//        //            // Prepare the response
//        //            var attendanceSummary = new
//        //            {
//        //                TotalPresent = totalPresent,
//        //                TotalAbsent = totalAbsent,
//        //                PresentPercentage = Math.Round(presentPercentage, 2) 

//        //            };

//        //            return Ok(attendanceSummary);
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            return StatusCode(500, new { errorMessage = ex.Message });
//        //        }
//        //    }


//        [HttpGet("AttendanceTodaySummary")]
//        public async Task<IActionResult> Schoolattendance([FromQuery] int schoolId, [FromQuery] int academicYearId, [FromQuery] int? classId = null, [FromQuery] int? divisionId = null)
//        {
//            try
//            {
//                var attendanceSummary = await _attendanceinterface.GetAttendanceSchool(schoolId, academicYearId, classId, divisionId);
//                return Ok(attendanceSummary);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//        }
//        [HttpGet("StudentAttendanceMonthlycount")]
//        public async Task<IActionResult> GetStudentAttendanceMonthly([FromQuery] int studentId, [FromQuery] int year, [FromQuery] int month)
//        {
//            try
//            {
//                // Get current year and month
//                var currentDate = DateTime.UtcNow;
//                var currentYear = currentDate.Year;
//                var currentMonth = currentDate.Month;

//                // Define limits
//                const int minYear = 2000; // Adjust based on your requirement
//                const int maxFutureMonths = 1; // Allow up to 1 future month

//                var maxDate = currentDate.AddMonths(maxFutureMonths);

//                // Validate year and month
//                if (year < minYear || year > maxDate.Year || (year == maxDate.Year && month > maxDate.Month))
//                {
//                    return BadRequest(new { message = "Year or month is not within the valid range." });
//                }

//                if (month < 1 || month > 12)
//                {
//                    return BadRequest(new { message = "Invalid month value. Must be between 1 and 12." });
//                }

//                // Perform the attendance retrieval
//                var attendanceSummary = await _attendanceinterface.GetStudentAttendanceMonthlycountAsync(studentId, year, month);
//                return Ok(attendanceSummary);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }


//        }

//        [HttpGet("get-attendance-by-date-range/{studentId}/{schoolId}/{academicyearId}")]
//        public async Task<IActionResult> GetAttendanceByDateRange(int studentId, int schoolId, int academicyearId, DateOnly startDate, DateOnly endDate)
//        {
//            // Fetch attendance data for the student within the specified date range
//            var result = await _attendanceinterface.GetAttendanceByDateRangeAsync(studentId, academicyearId, schoolId, startDate, endDate);

//            // Check if no attendance records exist for the student
//            if (!result.Attendances.Any() && !result.AttendanceLogs.Any())
//            {
//                return NotFound("Attendance records not found.");
//            }

//            // Fetch student information directly
//            var student = await _context.Students
//                .FirstOrDefaultAsync(s => s.StudentId == studentId);

//            if (student == null)
//            {
//                return NotFound("Student not found.");
//            }

//            var academics = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicyearId);
//            if (academics == null)
//            {
//                return NotFound("Academic year not found.");
//            }

//            var schools = await _context.Schools.FirstOrDefaultAsync(a => a.Id == schoolId);
//            if (schools == null)
//            {
//                return NotFound("School not found.");
//            }

//            // Call the mapper to convert to the DTO for student attendance summary
//            var studentAttendanceDTO = studentattendancesummaryMapper.ToStudentAttendanceSummaryDTO(
//                student,               // Student information
//                academics,
//                result.Attendances,    // Attendance records for the student
//                result.AttendanceLogs, // Attendance logs
//                result.Dates           // List of dates in the range
//            );

//            // Return the formatted student attendance data
//            return Ok(studentAttendanceDTO);
//        }



//    }
//}

