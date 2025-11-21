using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;
using System.Globalization;
using static SMSystem.Services.Mappers.subjectlistMapper;
using SMSystem.Services.Service.pushnotificationservices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ExamTimeTableController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ExamTimeTableInterface _examInterface;
        private readonly IFileService _fileService;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly PushNotificationService _pushService;
        private readonly NotificationService _notificationService;
        private readonly Handlenotificationservices _commonNotificationService;

        public ExamTimeTableController(ApplicationDbContext context, ExamTimeTableInterface examInterface, IFileService fileService, UserManager<Applicationuser> userManager, PushNotificationService pushService, NotificationService notificationService, Handlenotificationservices commonNotificationService)
        {
            _context = context;
            _examInterface = examInterface;
            _fileService = fileService;
            _userManager = userManager;
            _pushService = pushService;
            _notificationService = notificationService;
            _commonNotificationService = commonNotificationService;
        }
        [HttpPost("create-examtimetable-by-admin")]
        public async Task<IActionResult> CreateExam([FromBody] CreateExam dto)


        {
            try
            {
                var exam = await _examInterface.CreateExamAsync(dto);

                // Fetch the related subjects
                var subjects = await _context.examsubjects
                    .Include(s => s.subjects) // optional: if you want SubjectName
                    .Where(s => s.examId == exam.ExamID)
                    .ToListAsync();

                var result = ExamTimetableMapper.ToExamResponseDTO(exam, subjects);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }
        [HttpGet("examoverview-of-school/{schoolId}")]
        public async Task<IActionResult> GetExamOverview(int schoolId)
        {
            try
            {
                var exams = await _examInterface.GetExamOverviewBySchoolIdAsync(schoolId);
                return Ok(exams);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving exams", error = ex.Message });
            }
        }

        [HttpGet("examtimetableoverview-of-school/{schoolId}")]
        public async Task<IActionResult> GetExamTimetableOverview(int schoolId)
        {
            try
            {
                var exams = await _examInterface.GetSubmittedExamOverviewBySchoolIdAsync(schoolId);
                return Ok(exams);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving exams", error = ex.Message });
            }
        }

        [HttpGet("examdetailsofclass/{examId}")]
        public async Task<IActionResult> GetExamDetails(int examId)
        {
            try
            {
                var examDetails = await _examInterface.GetExamDetailsByIdAsync(examId);
                if (examDetails == null)
                    return NotFound(new { message = "Exam not found" });

                return Ok(examDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving exam details", error = ex.Message });
            }
        }

        [HttpGet("exam-details-filtered")]
        public async Task<IActionResult> GetFilteredExamDetails(
    [FromQuery] int schoolId,
    [FromQuery] int academicYearId,
    [FromQuery] int? classId,
    [FromQuery] int? examId,
    [FromQuery] int? subjectId,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate)
        {
            try
            {
                var result = await _examInterface.GetFilteredExamDetailsAsync(schoolId, academicYearId, classId, examId, subjectId, fromDate, toDate);
                if (result == null || !result.Any())
                    return NotFound(new { message = "No exam details found for the given filters." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving exam details.", error = ex.Message });
            }
        }

        [HttpGet("get-exam-subjects-by-date-range")]
        public async Task<IActionResult> GetExamSubjectsByDateRange(
        DateOnly startDate,
        DateOnly endDate,
        int? studentId = null)
        {
            try
            {
                // Fetch exam subjects within the date range
                var examSubjects = await _examInterface.GetExamSubjectsByDateRangeAsync(startDate, endDate, studentId);

                if (examSubjects == null || !examSubjects.Any())
                {
                    return NotFound("No exam subjects found for the specified criteria.");
                }

                var response = examSubjects.Select(es => new
                {
                    ExamSubjectId = es.Id,
                    ExamDate = es.ExamDate,
                    ExamStartTime = es.ExamStartTime,
                    Duration = es.Duration ?? "N/A",
                    TotalMarks = es.ExamTotalMarks,
                    MinimumMarks = es.ExamMinimumMarks,
                    
                    SubjectId = es.SubjectId,
                    SubjectName = es.subjects?.Name ?? "Unknown Subject",
                    ExamId = es.examId,
                    ExamName = es.examtimetable?.ExamName ?? "Unknown Exam",
                    ClassId = es.examtimetable.Class?.ClassId ?? 0,
                    ClassName = es.examtimetable.Class?.Name ?? "Unknown Class"
                });

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("get-exam-subjects-by-class")]
        public async Task<IActionResult> GetExamSubjectsByClass(int classId)
        {
            try
            {
                var examSubjects = await _examInterface.GetExamSubjectsByClassAsync(classId);
                if (examSubjects == null || !examSubjects.Any())
                {
                    return NotFound("No exam subjects found for the given class.");
                }

                var response = examSubjects.Select(es =>
                {
                    var start = TimeSpan.TryParse(es.ExamStartTime, out var startSpan) ? (TimeSpan?)startSpan : null;
                    var duration = TimeSpan.TryParse(es.Duration, out var durationSpan) ? (TimeSpan?)durationSpan : null;

                    DateTime? startDateTime = start.HasValue ? DateTime.Today.Add(start.Value) : (DateTime?)null;
                    DateTime? endDateTime = (startDateTime != null && duration != null)
                        ? startDateTime.Value.Add(duration.Value)
                        : (DateTime?)null;

                    return new
                    {
                        ExamId = es.examId,
                        ExamName = es.examtimetable?.ExamName,
                        ExamPublished = es.examtimetable?.ExamPublished,   
                        es.Id,
                        es.ExamDate,
                        ExamStartTime = startDateTime?.ToString("hh:mm tt"),
                        

                        es.Duration,
                        EndTime = endDateTime?.ToString("hh:mm tt"),
                        es.ExamTotalMarks,
                        es.ExamMinimumMarks,
                        es.SubjectId,
                        SubjectName = es.subjects?.Name,
                        SubjectType = es.subjects?.SubjectType.ToString()
                    };
                }).ToList();


                return Ok(response);
                        }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("update-examtimetable/{examId}")]
        public async Task<IActionResult> UpdateExam(int examId, [FromBody] CreateExam dto)
        {
            try
            {
                var updatedExam = await _examInterface.UpdateExamAsync(examId, dto);

                // Fetch updated subjects for the response
                var subjects = await _context.examsubjects
                    .Include(s => s.subjects)
                    .Where(s => s.examId == updatedExam.ExamID)
                    .ToListAsync();

                var result = ExamTimetableMapper.ToExamResponseDTO(updatedExam, subjects);
                // ✅ If exam is already published, send notifications
                if (updatedExam.ExamPublished)
                {
                    await SendExamUpdatedNotificationsAsync(updatedExam);
                }
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An internal error occurred", error = ex.Message });
            }
        }



        /// Publishes the exam timetable for the specified exam ID.
        /// Sets the exam as published, checks date validity, and sends notifications to teachers, parents, and super admins.
        /// </summary>
        /// <param name="examId">The ID of the exam timetable to publish.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation.
        /// Returns 200 OK with the published exam details if successful,
        /// 404 NotFound if the exam is not found,
        /// 400 BadRequest if the exam is already published or dates are invalid,
        /// or 500 InternalServerError for unexpected errors.
        /// </returns>
        //[HttpPut("publish-examtimetable/{examId}")]
        //public async Task<IActionResult> PublishExamTimeTable(int examId)
        //{
        //    try
        //    {
        //        var updatedExam = await _context.examtimetables
        //            .Include(e => e.Class)
        //            .FirstOrDefaultAsync(e => e.ExamID == examId);

        //        if (updatedExam == null)
        //            return NotFound("Exam not found.");

        //        if (updatedExam.ExamPublished)
        //            return BadRequest(new { message = "This exam timetable is already published." });

        //        // Check if exam date is in the past
        //        var today = DateOnly.FromDateTime(DateTime.Now);

        //        if (updatedExam.fromdate.HasValue && updatedExam.fromdate.Value < today)
        //        {
        //            return BadRequest(new { message = "The exam timetable cannot be published because the exam start date is in the past." });
        //        }

        //        if (updatedExam.todate.HasValue && updatedExam.todate.Value < today)
        //        {
        //            return BadRequest(new { message = "The exam timetable cannot be published because the exam end date is in the past." });
        //        }

        //        updatedExam.ExamPublished = true;
        //        _context.examtimetables.Update(updatedExam);
        //        await _context.SaveChangesAsync();

        //        // Fetch related subjects for the response
        //        var subjects = await _context.examsubjects
        //            .Include(s => s.subjects)
        //            .Where(s => s.examId == updatedExam.ExamID)
        //            .ToListAsync();

        //        var result = ExamTimetableMapper.ToExamResponseDTO(updatedExam, subjects);

        //        // Find assigned teachers from TeacherAllocation
        //        var assignedTeacherUserIds = await _context.TeacherAllocations
        //            .Where(a =>
        //                a.ClassId == updatedExam.classid &&
        //                a.AcademicYearId == updatedExam.academicyearid &&
        //                a.SchoolId == updatedExam.schoolId)
        //            .Select(a => a.TeacherId)
        //            .Distinct()
        //            .ToListAsync();

        //        string startDate = updatedExam.fromdate.HasValue
        //            ? updatedExam.fromdate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        //            : "N/A";

        //        string endDate = updatedExam.todate.HasValue
        //            ? updatedExam.todate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        //            : "N/A";
        //        var rawClassName = updatedExam.Class?.Name ?? "Unknown";

        //        // Apply prefix "Class" only if class name is numeric and between 1 to 10
        //        bool isStandardNumeric = int.TryParse(rawClassName, out int numericClass) && numericClass >= 1 && numericClass <= 10;
        //        var className = isStandardNumeric ? $"Class {rawClassName}" : rawClassName;

        //        var messageText = $"The exam timetable for {className} from {startDate} to {endDate} has been published.";

        //        // --- TEACHER NOTIFICATIONS ---
        //        var acceptedTeacherNames = new[] { "Exam Schedule Published" };

        //        var teacherNotifControls = await _context.Notificationcontrols
        //            .Include(n => n.NotificationChannels)
        //            .Where(n => n.Enable == true &&
        //                        acceptedTeacherNames.Contains(n.NotificationName.Trim().ToLower()) &&
        //                        n.SchoolId == updatedExam.schoolId)
        //            .ToListAsync();

        //        var teacherNotifControl = teacherNotifControls
        //            .OrderBy(n => Array.IndexOf(acceptedTeacherNames, n.NotificationName.Trim().ToLower()))
        //            .FirstOrDefault();

        //        if (teacherNotifControl != null)
        //        {
        //            var tableChannels = teacherNotifControl.NotificationChannels
        //                .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
        //                .Select(nc => nc.NotificationChannelName.ToLower())
        //                .Distinct()
        //                .ToList();

        //            bool sendPush = tableChannels.Contains("pushnotification");
        //            bool saveToDb = tableChannels.Contains("notification");

        //            if (saveToDb)
        //            {
        //                // Save Teacher DB Notifications
        //                await _notificationService.SaveTeacherNotificationsAsync(
        //                    assignedTeacherUserIds,
        //                    "Exam Timetable Published",
        //                    messageText,
        //                    "Admin"
        //                );
        //            }

        //            if (sendPush)
        //            {
        //                // Send Push Notification to Teacher Devices
        //                var teacherDeviceIds = await _context.UserDevices
        //                    .Where(d => assignedTeacherUserIds.Contains(d.UserId))
        //                    .Select(d => d.DeviceId)
        //                    .Distinct()
        //                    .ToListAsync();

        //                if (teacherDeviceIds.Any())
        //                {
        //                    await _pushService.SendPushNotificationTeacherAsync(
        //                        "Exam Timetable Published",
        //                        messageText,
        //                        teacherDeviceIds
        //                    );
        //                }
        //            }
        //        }

        //        // --- PARENT NOTIFICATIONS ---
        //        var acceptedNames = new[] { "Exam Schedule Published" };

        //        var notifControls = await _context.Notificationcontrols
        //            .Include(n => n.NotificationChannels)
        //            .Where(n => n.Enable == true && acceptedNames.Contains(n.NotificationName.Trim().ToLower()) &&
        //                        n.SchoolId == updatedExam.schoolId)
        //            .ToListAsync();

        //        var notifControl = notifControls
        //            .OrderBy(n => Array.IndexOf(acceptedNames, n.NotificationName.Trim().ToLower()))
        //            .FirstOrDefault();
        //        if (notifControl != null)
        //        {
        //            var tableChannels = notifControl.NotificationChannels
        //                .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
        //                .Select(nc => nc.NotificationChannelName.ToLower())
        //                .Distinct()
        //                .ToList();

        //            bool sendPush = tableChannels.Contains("pushnotification");
        //            bool saveToDb = tableChannels.Contains("notification");

        //            if (saveToDb)
        //            {
        //                var studentParentIds = await _context.Students
        //                    .Where(s => s.ClassId == updatedExam.classid)
        //                    .SelectMany(s => s.ParentStudents
        //                        .Where(ps => ps.Parent.isParentLoginRequired == true).Select(ps => ps.Parent.Id))
        //                    .Distinct()
        //                    .ToListAsync();

        //                await _notificationService.SaveParentNotificationsAsync(
        //                    studentParentIds,
        //                    "Exam Timetable Published",
        //                    messageText,
        //                    "Admin"
        //                );
        //                if (sendPush)
        //                {
        //                    // Get all device IDs (OneSignal PlayerIds) of these parents
        //                    var parentDeviceIds = await _context.UserDevices
        //                        .Where(d => studentParentIds.Contains(d.UserId))
        //                        .Select(d => d.DeviceId)
        //                        .Distinct()
        //                        .ToListAsync();

        //                    // Send push notification to parent devices
        //                    await _pushService.SendPushNotificationAsync("Exam Timetable Published", messageText, parentDeviceIds);
        //                }
        //            }
        //        }

        //        // --- SUPERADMIN NOTIFICATIONS ---
        //        var acceptedSuperAdminNames = new[] { "Exam Schedule Published" };

        //        var superAdminNotifControls = await _context.Notificationcontrols
        //            .Include(n => n.NotificationChannels)
        //            .Where(n => n.Enable == true &&
        //                        acceptedSuperAdminNames.Contains(n.NotificationName.Trim().ToLower()) &&
        //                        n.SchoolId == updatedExam.schoolId)
        //            .ToListAsync();

        //        var superAdminNotifControl = superAdminNotifControls
        //            .OrderBy(n => Array.IndexOf(acceptedSuperAdminNames, n.NotificationName.Trim().ToLower()))
        //            .FirstOrDefault();

        //        if (superAdminNotifControl != null)
        //        {
        //            var superAdminChannels = superAdminNotifControl.NotificationChannels
        //                .Where(nc => nc.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
        //                .Select(nc => nc.NotificationChannelName.ToLower())
        //                .Distinct()
        //                .ToList();

        //            bool saveToDb = superAdminChannels.Contains("notification");

        //            // Fetch all users under the "super_admin" role
        //            var superAdminRole = await _context.Roles
        //                .Where(r => r.Name.ToLower() == "super_admin")
        //                .FirstOrDefaultAsync();

        //            if (superAdminRole != null)
        //            {
        //                var superAdminIds = await _context.UserRoles
        //                    .Where(ur => ur.RoleId == superAdminRole.Id)
        //                    .Select(ur => ur.UserId)
        //                    .Distinct()
        //                    .ToListAsync();

        //                if (superAdminIds.Any())
        //                {
        //                    // Save notifications to DB
        //                    if (saveToDb)
        //                    {
        //                        await _notificationService.SavesuperadminNotificationsAsync(
        //                            superAdminIds,
        //                            "Exam Timetable Published",
        //                            messageText,
        //                            "Admin"
        //                        );
        //                    }
        //                }
        //            }
        //        }

        //        return Ok(result);
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { message = ex.Message });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An internal error occurred", error = ex.Message });
        //    }
        //}
        [HttpPut("publish-examtimetable/{examId}")]
        public async Task<IActionResult> PublishExamTimeTable(int examId)
        {
            try
            {
                var updatedExam = await _context.examtimetables
                    .Include(e => e.Class)
                    .FirstOrDefaultAsync(e => e.ExamID == examId);

                if (updatedExam == null)
                    return NotFound("Exam not found.");

                if (updatedExam.ExamPublished)
                    return BadRequest(new { message = "This exam timetable is already published." });

                var today = DateOnly.FromDateTime(DateTime.Now);

                if (updatedExam.fromdate.HasValue && updatedExam.fromdate.Value < today)
                    return BadRequest(new { message = "The exam timetable cannot be published because the exam start date is in the past." });

                if (updatedExam.todate.HasValue && updatedExam.todate.Value < today)
                    return BadRequest(new { message = "The exam timetable cannot be published because the exam end date is in the past." });

                // Marking as Published
                updatedExam.ExamPublished = true;
                _context.examtimetables.Update(updatedExam);
                await _context.SaveChangesAsync();

                // Fetch subjects
                var subjects = await _context.examsubjects
                    .Include(s => s.subjects)
                    .Where(s => s.examId == updatedExam.ExamID)
                    .ToListAsync();

                var result = ExamTimetableMapper.ToExamResponseDTO(updatedExam, subjects);

                // -----------------------------------------------------------
                // 1️⃣  FETCH USER IDs (teacher, parent, superadmin)
                // -----------------------------------------------------------

                // Teachers
                var assignedTeacherUserIds = await _context.TeacherAllocations
                    .Where(a =>
                        a.ClassId == updatedExam.classid &&
                        a.AcademicYearId == updatedExam.academicyearid &&
                        a.SchoolId == updatedExam.schoolId)
                    .Select(a => a.TeacherId)
                    .Distinct()
                    .ToListAsync();

                // Parents
                var parentUserIds = await _context.Students
                    .Where(s => s.ClassId == updatedExam.classid)
                    .SelectMany(s => s.ParentStudents
                        .Where(ps => ps.Parent.isParentLoginRequired == true)
                        .Select(ps => ps.Parent.Id))
                    .Distinct()
                    .ToListAsync();

                // SuperAdmin
                var superAdminRole = await _context.Roles
                    .Where(r => r.Name.ToLower() == "super_admin")
                    .FirstOrDefaultAsync();

                List<string> superAdminIds = new();


                if (superAdminRole != null)
                {
                    superAdminIds = await _context.UserRoles
                        .Where(ur => ur.RoleId == superAdminRole.Id)
                        .Select(ur => ur.UserId)
                        .Distinct()
                        .ToListAsync();
                }

                // -----------------------------------------------------------
                // 2️⃣  PREPARE MESSAGE TEXT
                // -----------------------------------------------------------

                string startDate = updatedExam.fromdate?.ToString("dd/MM/yyyy") ?? "N/A";
                string endDate = updatedExam.todate?.ToString("dd/MM/yyyy") ?? "N/A";

                var rawClassName = updatedExam.Class?.Name ?? "Unknown";
                bool isStandardNumeric = int.TryParse(rawClassName, out int numClass) && numClass >= 1 && numClass <= 10;
                var className = isStandardNumeric ? $"Class {rawClassName}" : rawClassName;

                var messageText = $"The exam timetable for {className} from {startDate} to {endDate} has been published.";

                // -----------------------------------------------------------
                // 3️⃣  CALL COMMON NOTIFICATION SERVICE HERE (IMPORTANT)
                // -----------------------------------------------------------

                await _commonNotificationService.HandleNotificationsAsync(
     updatedExam.schoolId,
     "Exam Schedule Published",        // <-- EVENT NAME STRING
     "Exam Timetable Published",
     messageText,
     assignedTeacherUserIds,
     parentUserIds,
     superAdminIds
 );

                // -----------------------------------------------------------
                // 4️⃣ RETURN RESPONSE
                // -----------------------------------------------------------

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An internal error occurred", error = ex.Message });
            }
        }


        private static TimeSpan? ParseStartTime(string start)
        {
            if (string.IsNullOrWhiteSpace(start))
                return null;

            // Try to parse directly as TimeSpan (e.g., "10:00")
            if (TimeSpan.TryParse(start, out var ts))
                return ts;

            // Try to parse as DateTime and extract TimeSpan
            if (DateTime.TryParse(start, out var dt))
                return dt.TimeOfDay;

            return null;
        }

        private static TimeSpan? ParseDuration(string duration)
        {
            if (string.IsNullOrWhiteSpace(duration))
                return null;

            var raw = duration.Trim().ToLowerInvariant();

            // 1. Try TimeSpan format (e.g., "02:00")
            if (TimeSpan.TryParse(raw, out var tsColon))
                return tsColon;

            // 2. Try numeric duration (e.g., "2", "1.5") — interpret as hours
            if (double.TryParse(raw, out var hours))
                return TimeSpan.FromHours(hours);

            // 3. Handle text formats like "6 hrs 8 min", "2 hr", "45 min"
            int h = 0, m = 0;

            var hrMatch = System.Text.RegularExpressions.Regex.Match(raw, @"(\d+)\s*(hr|hrs)");
            if (hrMatch.Success)
                h = int.Parse(hrMatch.Groups[1].Value);

            var minMatch = System.Text.RegularExpressions.Regex.Match(raw, @"(\d+)\s*min");
            if (minMatch.Success)
                m = int.Parse(minMatch.Groups[1].Value);

            if (h == 0 && m == 0)
                return null;

            return TimeSpan.FromHours(h) + TimeSpan.FromMinutes(m);
        }

        [HttpDelete("DeleteExam/{examId}")]
        public async Task<IActionResult> DeleteExamTimetable(int examId)
        {
            // Check if the exam exists in ExamSubjects
            bool isScheduled = await _context.results.AnyAsync(es => es.examtypeId == examId);

            if (isScheduled)
            {
                return BadRequest(new { message = "A result is present based on this exam. It cannot be deleted." });
            }

            // Find the exam in ExamTimeTable
            var examTimetable = await _context.examtimetables.FirstOrDefaultAsync(et => et.ExamID == examId);

            if (examTimetable == null)
            {
                return NotFound(new { message = "Exam not found in timetable." });
            }

            // Remove the exam
            _context.examtimetables.Remove(examTimetable);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exam deleted successfully from the timetable." });
        }
        private DateTime? reParseStartTime(string timeStr)
        {
            if (string.IsNullOrWhiteSpace(timeStr)) return null;

            string[] formats = { "h:mm tt", "hh:mm tt", "HH:mm", "H:mm" };

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(timeStr, format, null, System.Globalization.DateTimeStyles.None, out var parsed))
                {
                    return parsed;
                }
            }

            // fallback to regular parsing
            if (DateTime.TryParse(timeStr, out var defaultParsed))
                return defaultParsed;

            return null;
        }

        private TimeSpan? reParseDuration(string durationStr)
        {
            if (string.IsNullOrWhiteSpace(durationStr)) return null;

            if (TimeSpan.TryParseExact(durationStr, "hh\\:mm", null, out var parsed))
                return parsed;

            if (TimeSpan.TryParse(durationStr, out var fallbackParsed))
                return fallbackParsed;

            return null;
        }
        private async Task SendExamUpdatedNotificationsAsync(ExamTimeTable updatedExam)
        {
            var examName = updatedExam.ExamName ?? "Exam";
            var startDate = updatedExam.fromdate;
            var endDate = updatedExam.todate;
            var rawClassName = updatedExam.Class?.Name ?? "Unknown";

            // Apply prefix "Class" only if numeric (like your publish logic)
            bool isStandardNumeric = int.TryParse(rawClassName, out int numericClass) && numericClass >= 1 && numericClass <= 10;
            var className = isStandardNumeric ? $"Class {rawClassName}" : rawClassName;

            var title = $"{examName} Timetable Updated";
            var messageText = $"Please note: The {examName} timetable for {className} has been revised. Exams are scheduled from {startDate:dd MMM yyyy} to {endDate:dd MMM yyyy}.";

            // --- TEACHER NOTIFICATIONS ---
            var assignedTeacherUserIds = await _context.TeacherAllocations
                .Where(a =>
                    a.ClassId == updatedExam.classid &&
                    a.AcademicYearId == updatedExam.academicyearid &&
                    a.SchoolId == updatedExam.schoolId)
                .Select(a => a.TeacherId)
                .Distinct()
                .ToListAsync();

            var acceptedTeacherNames = new[] { "Exam Schedule Published" };

            var teacherNotifControls = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n => n.Enable == true &&
                            acceptedTeacherNames.Contains(n.NotificationName.Trim().ToLower()) &&
                            n.SchoolId == updatedExam.schoolId)
                .ToListAsync();

            var teacherNotifControl = teacherNotifControls.FirstOrDefault();
            if (teacherNotifControl != null)
            {
                var tableChannels = teacherNotifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                bool sendPush = tableChannels.Contains("pushnotification");
                bool saveToDb = tableChannels.Contains("notification");

                if (saveToDb)
                {
                    await _notificationService.SaveTeacherNotificationsAsync(
                        assignedTeacherUserIds,
                        title,
                        messageText,
                        "Admin"
                    );
                }

                if (sendPush)
                {
                    var teacherDeviceIds = await _context.UserDevices
                        .Where(d => assignedTeacherUserIds.Contains(d.UserId))
                        .Select(d => d.DeviceId)
                        .Distinct()
                        .ToListAsync();

                    if (teacherDeviceIds.Any())
                    {
                        await _pushService.SendPushNotificationTeacherAsync(
                            title,
                            messageText,
                            teacherDeviceIds
                        );
                    }
                }
            }

            // --- PARENT NOTIFICATIONS ---
            var acceptedParentNames = new[] { "Exam Schedule Published" };

            var notifControls = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n => n.Enable == true &&
                            acceptedParentNames.Contains(n.NotificationName.Trim().ToLower()) &&
                            n.SchoolId == updatedExam.schoolId)
                .ToListAsync();

            var notifControl = notifControls.FirstOrDefault();
            if (notifControl != null)
            {
                var tableChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                bool sendPush = tableChannels.Contains("pushnotification");
                bool saveToDb = tableChannels.Contains("notification");

                if (saveToDb)
                {
                    var studentParentIds = await _context.Students
                        .Where(s => s.ClassId == updatedExam.classid)
                        .SelectMany(s => s.ParentStudents
                            .Where(ps => ps.Parent.isParentLoginRequired == true)
                            .Select(ps => ps.Parent.Id))
                        .Distinct()
                        .ToListAsync();

                    await _notificationService.SaveParentNotificationsAsync(
                        studentParentIds,
                        title,
                        messageText,
                        "Admin"
                    );

                    if (sendPush)
                    {
                        var parentDeviceIds = await _context.UserDevices
                            .Where(d => studentParentIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        if (parentDeviceIds.Any())
                        {
                            await _pushService.SendPushNotificationAsync(
                                title,
                                messageText,
                                parentDeviceIds
                            );
                        }
                    }
                }
            }
        }



    }
}





//        [HttpPost("AddExamSubjects-for-admin-added-exam")]
//        public async Task<IActionResult> AddExamSubjects([FromBody] AddExamSubjectDTO addExamSubjectsDto)
//        {
//            if (!ModelState.IsValid)
//            {
//                // If the model is invalid, return a bad request with validation errors
//                return BadRequest(ModelState);
//            }
//            try
//            {
//                var addedSubjects = await _examInterface.AddExamSubjectsAsync(addExamSubjectsDto);

//                // Fetch the associated exam
//                var exam = await _context.examtimetables
//                    .Include(e => e.ExamClasses)
//                    .Include(e => e.examsubjects)
//                    .FirstOrDefaultAsync(e => e.ExamID == addExamSubjectsDto.ExamId);

//                if (exam == null)
//                    return NotFound(new { Message = "Exam not found." });

//                // Use the mapper to transform the data into the required response format
//                var response = ExamSubjectMapper.ToExamSubjectResponseDTO(exam, addedSubjects);

//                // Return the added subjects along with a success message
//                return Ok(new
//                {
//                    Message = "Subjects added successfully.",
//                    AddedSubjects = response // Return the transformed response
//                });
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return BadRequest(new
//                {
//                    Message = ex.Message,
//                    InnerException = ex.InnerException?.Message
//                });
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new
//                {
//                    Message = ex.Message,
//                    InnerException = ex.InnerException?.Message
//                });
//            }
//        }
//        //[HttpGet("get-subjects-in-class/{classId}/subjects")]
//        //public async Task<IActionResult> GetSubjectsByClassId(int classId)
//        //{
//        //    // Fetch raw data from the service
//        //    var timetables = await _examInterface.GetTimetablesByClassIdAsync(classId);

//        //    // Check if no data exists
//        //    if (!timetables.Any())
//        //        return NotFound("No subjects found for the specified class.");

//        //    // Map raw data to DTO using the mapper
//        //    var response = ClassTimetableMapper.ToClassSubjectsDTO(timetables);

//        //    return Ok(response);
//        //}

//        [HttpGet("GetExam-by-id/{examId}")]

//        public async Task<IActionResult> GetExam(int examId)
//        {
//            // Fetch the exam details
//            var exam = await _examInterface.GetExamsAsync(examId);

//            if (exam == null)
//            {
//                return NotFound(new { Message = "Exam not found." });
//            }

//            // Fetch the list of admin user IDs
//            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
//            var adminUserIds = adminUsers.Select(admin => admin.Id).ToList();

//            // Check if the exam was created by an admin
//            if (adminUserIds.Contains(exam.createdbyid))
//            {
//                // Map to Admin DTO
//                var adminExamDetailsDto = exam.ToGetExamDTO();
//                return Ok(adminExamDetailsDto);
//            }
//            else
//            {
//                // Map to Teacher DTO
//                var teacherExamDetailsDto = exam.ToGetteacherexamdto();
//                return Ok(teacherExamDetailsDto);
//            }

//        }
//        [HttpGet("subjects-of-classes/{examId}")]
//        public async Task<IActionResult> GetSubjectsByExamId(int examId)
//        {
//            var result = await _examInterface.GetSubjectsByExamIdAsync(examId);
//            if (result == null)
//                return NotFound("Exam not found or no subjects available.");

//            return Ok(result);
//        }

//        [HttpGet("download-student-exam-timetable/{studentId}/{schoolId}")]
//        public async Task<IActionResult> DownloadStudentExamTimetable(int studentId, int schoolId, int? examTypeId)
//        {
//            var timetable = await _examInterface.GetStudentExamTimetableAsync(studentId, schoolId, examTypeId);
//            if (timetable == null)
//            {
//                return NotFound(new { Message = "Exam timetable not found." });
//            }

//            byte[] pdfBytes = GenerateExamTimetablePdf(timetable);

//            return File(pdfBytes, "application/pdf", "ExamTimetable.pdf");
//        }

//        private byte[] GenerateExamTimetablePdf(Studentexamtabledto timetable)
//        {
//            QuestPDF.Settings.License = LicenseType.Community;

//            return Document.Create(container =>
//            {
//                container.Page(page =>
//                {
//                    page.Size(PageSizes.A4);
//                    page.Margin(30);
//                    page.DefaultTextStyle(x => x.FontSize(12));

//                    page.Header()
//                        .AlignCenter()
//                        .Text($"Exam Timetable for {timetable.StudentName} - {timetable.ClassName}")
//                        .FontSize(16)
//                        .SemiBold();

//                    foreach (var exam in timetable.Exams)
//                    {
//                        page.Content().Column(col =>
//                        {
//                            col.Item().Text($"{exam.ExamName} - {exam.ExamType}")
//                                .FontSize(14)
//                                .SemiBold();

//                            col.Item().Table(table =>
//                            {
//                                table.ColumnsDefinition(columns =>
//                                {
//                                    columns.RelativeColumn();
//                                    columns.RelativeColumn();
//                                    columns.RelativeColumn();
//                                    columns.RelativeColumn();
//                                });

//                                table.Header(header =>
//                                {
//                                    header.Cell().Background(Colors.Grey.Lighten2).Text("Subject Name").Bold();
//                                    header.Cell().Background(Colors.Grey.Lighten2).Text("Exam Date").Bold();
//                                    header.Cell().Background(Colors.Grey.Lighten2).Text("Start Time").Bold();
//                                    header.Cell().Background(Colors.Grey.Lighten2).Text("Venue").Bold();
//                                });

//                                foreach (var subject in exam.Subjects)
//                                {
//                                    table.Cell().Text(subject.SubjectName);
//                                    table.Cell().Text(subject.ExamDate.ToString("yyyy-MM-dd"));
//                                    table.Cell().Text(subject.ExamStartTime);
//                                    table.Cell().Text(subject.ExamVenue ?? "TBD");
//                                }
//                            });
//                        });
//                    }
//                });
//            }).GeneratePdf();
//        }



//        [HttpGet("GetAllExams-by-admin")]
//        public async Task<IActionResult> GetAllExams([FromQuery] string adminId, [FromQuery] int schoolId)
//        {
//            try
//            {
//                var exams = await _examInterface.GetAllExamsAsync(adminId, schoolId);
//                if (exams == null)
//                {
//                    return NotFound(new { Message = "Exam not found." });
//                }
//                var examDetailsDto = ExamsnameMapper.ToExamGroupedResponse(exams); // Use the mapper method

//                return Ok(examDetailsDto);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { Message = ex.Message });
//            }
//        }

//        [HttpGet("examsdetails-of-class/{classId}/{schoolId}/{academicYearId}")]
//        public async Task<IActionResult> GetExamTimeTable(int classId, int schoolId, int academicYearId)
//        {
//            try
//            {
//                var exam = await _examInterface.GetExamByClassAndDivisionAsync(classId, schoolId, academicYearId);

//                if (exam == null)
//                {
//                    return NotFound(new { message = "Exam timetable not found for the provided class and division." });
//                }

//                var examDtos = exam.Select(exam => ExamdetailMapper.ToExamDetailDto(exam, classId)).ToList();
//                return Ok(examDtos);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { Message = ex.Message });
//            }
//        }

//        [HttpGet("examsdetails/{examId}/{academicyearId}")]
//        public async Task<ExamDetailByIdDto?> GetExamdetailsbyExamIdAsync(int examId, int academicyearId)
//        {
//            var exam = await _examInterface.GetExamWithDetailsAsync(examId, academicyearId);
//            if (exam == null)
//                return null;

//            return ExamdetailMapper.ToExamDetailByIdDto(exam);
//        }
//        [HttpGet("GetExamDetails-of-class/{examId}/{classId}/{academicyearId}")]
//        public async Task<IActionResult> GetExamDetails(int examId, int classId, int academicyearId)
//        {
//            var examDetails = await _examInterface.GetExamDetailsclassAsync(examId, classId, academicyearId);

//            if (examDetails == null)
//                return NotFound(new { message = "Exam details not found" });

//            return Ok(examDetails);
//        }

//        //[HttpGet("GetAllExams-of-teacher-added-by-admin")]
//        //public async Task<IActionResult> GetAllExamses([FromQuery] string teacherId, [FromQuery] int academicyearId, [FromQuery] int schoolId)
//        //{
//        //    try
//        //    {
//        //        var exams = await _examInterface.GetAdminCreatedExamsForTeacherAsync(teacherId,academicyearId,schoolId);
//        //        if (exams == null)
//        //        {
//        //            return NotFound(new { Message = "Exam not found." });
//        //        }
//        //        var examDetailsDto = ExamsnameMapper.ToExamGroupedResponse(exams); // Use the mapper method

//        //        return Ok(examDetailsDto);
//        //    }
//        //    catch (KeyNotFoundException ex)
//        //    {
//        //        return NotFound(new { Message = ex.Message });
//        //    }
//        //}
//        [HttpPut("update-examtimetable")]
//        public async Task<IActionResult> Updateexamtimetable(int examId, UpdateExam updateExamDto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            try
//            {
//                // Pass the `exam` object directly to the UpdateExamTimetableAsync method
//                var examTimeTable = await _examInterface.UpdateExamTimetableAsync(examId, updateExamDto);

//                if (examTimeTable == null)
//                {
//                    return BadRequest(new { message = "Unable to update exam timetable due to missing or invalid class, division, or subject information." });
//                }

//                // Map to List<GetExamDTO> if necessary using your mapping logic
//                var result = ExamTimetableMapper.ToGetExamDTO(examTimeTable);
//                return Ok(result);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { Message = ex.Message });
//            }
//        }


//        // 1. Get Exam Details by ExamId, ClassId, and AcademicYearId

//        // 2. Update ExamSubjects for a Particular Class
//        [HttpPut("update-examtimetable-of-class/{classId}/{examId}")]
//        public async Task<IActionResult> UpdateclassExamTimetable(int classId, int examId, [FromBody] List<updatesubjectrow> subjectDetails)
//        {
//            try
//            {
//                if (subjectDetails == null || !subjectDetails.Any())
//                {
//                    return BadRequest("Subject details cannot be empty.");
//                }

//                var updatedSubjectDetails = await _examInterface.UpdateclassExamTimetableAsync(classId, examId, subjectDetails);

//                if (updatedSubjectDetails != null && updatedSubjectDetails.Any())
//                {
//                    return Ok(new
//                    {
//                        Message = "Exam timetable updated successfully.",
//                        UpdatedData = updatedSubjectDetails
//                    });
//                }
//                else
//                {
//                    return NotFound("Exam timetable not found or update failed.");
//                }
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { Message = ex.Message });
//            }
//        }
//        //[HttpPost("publish-exam")]
//        //public async Task<IActionResult> PublishExam([FromBody] PublishExamRequest request)
//        //{
//        //    try
//        //    {
//        //        // Call the PublishExamAsync method to get the full response
//        //        var response = await _examInterface.PublishExamAsync(request.ClassId, request.ExamId, request.RowIds);

//        //        // Return the full response with message and class details
//        //        return Ok(response); // The response includes both the message and the class details
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        // If an exception occurs, return an error message
//        //        return BadRequest(new { Message = ex.Message });
//        //    }
//        //}






//        [HttpPut("update-publish/{examScheduleId}")]
//        public async Task<IActionResult> UpdatePublishExam(int examScheduleId, [FromBody] UpdatePublishExamDTO request)
//        {
//            var result = await _examInterface. UpdatePublishExamAsync(examScheduleId, request);

//            if (!result)
//                return NotFound(new { message = "Exam schedule not found" });

//            return Ok(new { message = "PublishExam  successfully" });
//        }
//    }

//}

//    //[HttpPut("revoke-admitcard/{examId}")]
//    //public async Task<IActionResult> RevokeAdmitCard(int examId)
//    //{
//    //    try
//    //    {
//    //        var result = await _examInterface.UpdateAdmitCardStatusAsync(examId, false);

//    //        if (!result)
//    //        {
//    //            return NotFound(new { message = "Exam timetable not found." });
//    //        }

//    //        return Ok(new { message = "Admit card revoked successfully." });
//    //    }
//    //    catch (KeyNotFoundException ex)
//    //    {
//    //        return NotFound(new { message = ex.Message });
//    //    }
//    //}
//    //[HttpGet("get-all-with-admitcard-generated")]
//    //public async Task<IActionResult> GetAllWithAdmitCardGenerated()
//    //{
//    //    try
//    //    {
//    //        var examTimetables = await _examInterface.GetAllWithAdmitCardGeneratedAsync();

//    //        if (examTimetables == null || !examTimetables.Any())
//    //        {
//    //            return NotFound(new { message = "No exam timetables found with admit cards generated." });
//    //        }

//    //        var result = examTimetables.Select(e => e.ToGetExamDTO()).ToList();
//    //        return Ok(result);
//    //    }
//    //    catch (Exception ex)
//    //    {
//    //        return StatusCode(500, new { message = ex.Message });
//    //    }
//    //}




//    //[HttpGet("get-exams-with-results")]
//    //public async Task<IActionResult> GetExamsWithResults()
//    //{
//    //    var examsWithResults = await _examInterface.GetExamsWithResultsAsync();

//    //    if (examsWithResults == null || !examsWithResults.Any())
//    //    {
//    //        return NotFound(new { Message = "No exams with results found." });
//    //    }

//    //    var examDetailsDto = examsWithResults.Select(exam => exam.ToGetExamDTO()).ToList();

//    //    return Ok(examDetailsDto);
//    //}

//    //[HttpGet("GetStudentExamTimetablebystudentid/{studentId}/{academicyearId}/{schoolId}")]
//    //public async Task<IActionResult> GetStudentExamTimetable(int studentId,int academicyearId,int schoolId)
//    //{
//    //    var studentexam = await _examInterface.GetAsync(studentId,academicyearId,schoolId);

//    //    if (studentexam == null)
//    //    {
//    //        return NotFound(new { Message = "Exam timetable not found for the given student." });
//    //    }

//    //    var examDetailDto = ExamstudentnameMapper.ToExamsnamestudentList(studentexam);

//    //    return Ok(examDetailDto);
//    //}

//    //[HttpPost("create-examtimetable-by-teacher")]
//    //public async Task<IActionResult> createtimetablesbyteacher([FromBody] teachercreateexamdto exam)
//    //{
//    //    if (!ModelState.IsValid)
//    //    {
//    //        return BadRequest(ModelState);
//    //    }

//    //    try
//    //    {
//    //        var examTimeTable = await _examInterface.createexamsAsyncbyteacher(exam);

//    //        if (examTimeTable == null || !examTimeTable.Any())
//    //        {
//    //            return BadRequest(new { message = "Unable to create exam timetable due to missing or invalid class, division, or subject information." });
//    //        }

//    //        var result = examTimeTable.ToGetteacherexamdtolist(); // Map to List<GetExamDTO>
//    //        return Ok(result);
//    //    }
//    //    catch (KeyNotFoundException ex)
//    //    {
//    //        return NotFound(new { Message = ex.Message });
//    //    }

//    //}












//    //[HttpGet("getallexams-of-added-by-teacher/{teacherId}")]
//    //public async Task<IActionResult> GetAllexamsaddedbyteacher(string teacherId)
//    //{
//    //    try
//    //    {
//    //        var teacherexams = await _examInterface.GetteachercreatedexamsAsync(teacherId);
//    //        if (teacherexams == null)
//    //        {
//    //            return NotFound(new { Message = "Exam not found." });
//    //        }
//    //        //var examDetailsDto = TeacherexamdetailMapper.ToteacherExamDetailDto(teacherexams); // Use the mapper method

//    //        // Map each exam to the DTO using LINQ
//    //        var examDetailsDto = teacherexams.Select(TeacherexamdetailMapper.ToteacherExamDetailDto).ToList();

//    //        return Ok(examDetailsDto); // Return the list of mapped exam details

//    //    }
//    //    catch (KeyNotFoundException ex)
//    //    {
//    //        return NotFound(new { Message = ex.Message });
//    //    }
//    //}

//    //[HttpDelete("delete-examtimetables/{id:int}")]
//    //public async Task<IActionResult> DeleteClasstimetables(int id)
//    //{
//    //    var timetable = await _examInterface.examtimetabledeleteAsync(id);
//    //    if (timetable is null) return NotFound(new { message = "No Data Found" });
//    //    return Ok(new { message = "Examtimetable Deleted" });
//    //}

//    //[HttpPut("generate-admitcard/{examId}")]
//    //public async Task<IActionResult> GenerateAdmitCard(int examId)
//    //{
//    //    try
//    //    {
//    //        var result = await _examInterface.UpdateAdmitCardStatusAsync(examId, true);

//    //        if (!result)
//    //        {
//    //            return NotFound(new { message = "Exam timetable not found." });
//    //        }

//    //        return Ok(new { message = "Admit card generated successfully." });
//    //    }
//    //    catch (KeyNotFoundException ex)
//    //    {
//    //        return NotFound(new { message = ex.Message });
//    //    }
//    //}






