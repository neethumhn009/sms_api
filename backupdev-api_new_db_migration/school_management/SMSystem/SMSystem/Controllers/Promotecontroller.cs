using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.promotiondto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Promotecontroller : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly promoteinterface _promoteinterface;
        private readonly StudentInterface _StudentInterface;
        private readonly IFileService _fileService;
        private readonly UserManager<Applicationuser> _userManager;

        public Promotecontroller(ApplicationDbContext context, promoteinterface promoteinterface, IFileService fileService, StudentInterface StudentInterface)
        {
            _context = context;
            _promoteinterface = promoteinterface;
            _fileService = fileService;
            _StudentInterface = StudentInterface;
        }
        [HttpGet("GetpromotedStudentsBySchoolAndAcademicYear")]
        public async Task<IActionResult> GetStudentsBySchoolAndAcademicYear(int schoolId, int academicYearId)
        {
            var students = await _promoteinterface.GetStudentsBySchoolAndAcademicYearWithPromotionAsync(schoolId, academicYearId);

            if (students == null || !students.Any())
                return NotFound("No students found for the provided school and academic year.");

            // Preload required data for performance
            var attendanceLogs = await _context.Attendancelogs
                .Where(a => a.schoolId == schoolId &&
                            a.academicyearId == academicYearId
                            )
                .ToListAsync();

            var attendanceRecords = await _context.attendances
                .Where(a => a.AttendancelogId.HasValue)
                .ToListAsync();

            var latestPromotions = await _context.promotion
                .GroupBy(p => p.studentId)
                .Select(g => g.OrderByDescending(p => p.Id).FirstOrDefault())
                .ToListAsync();

            var classNames = await _context.Classes.ToDictionaryAsync(c => c.ClassId, c => c.Name);
            var divisionNames = await _context.Divisions.ToDictionaryAsync(d => d.DivisionId, d => d.Name);

            var studentDTOs = students.Select(s =>
            {
                var student = _context.Students
                    .Include(st => st.Class)
                    .Include(st => st.Division)
                    .FirstOrDefault(st => st.StudentId == s.StudentId);

                var latestPromotion = _context.promotion
                    .Where(p => p.studentId == s.StudentId)
                    .OrderByDescending(p => p.Id)
                    .FirstOrDefault();

                double attendancePercentage = CalculateAttendancePercentage(
                    student,
                    attendanceLogs,
                    attendanceRecords
                );
                var promotion = latestPromotions.FirstOrDefault(p => p.studentId == s.StudentId);

                return new getpromotestudentsdto
                {
                    StudentId = s.StudentId,
                    FullName = $"{s.FirstName} {s.MiddelName ?? ""} {s.LastName}".Trim(),
                    CurrentClass = s.ClassId.HasValue && classNames.ContainsKey(s.ClassId.Value)
                        ? classNames[s.ClassId.Value]
                        : "Unknown",
                    CurrentDivision = s.DivisionId.HasValue && divisionNames.ContainsKey(s.DivisionId.Value)
                        ? divisionNames[s.DivisionId.Value]
                        : "Unknown",
                    PromotedClass = promotion != null && promotion.ToClassId.HasValue && classNames.ContainsKey(promotion.ToClassId.Value)
                        ? classNames[promotion.ToClassId.Value]
                        : "N/A",
                    PromotedDivision = promotion != null && promotion.ToDivisionId.HasValue && divisionNames.ContainsKey(promotion.ToDivisionId.Value)
                        ? divisionNames[promotion.ToDivisionId.Value]
                        : "N/A",
                    AttendancePercentage = Math.Round(attendancePercentage, 2)
                };
            }).ToList();

            return Ok(studentDTOs);
        }

        [HttpGet("Getstudentby-academicyear-class-division")]
        public async Task<IActionResult> GetStudents(int academicYearId, int classId, int divisionId, int examId)
        {
            try
            {
                var students = await _promoteinterface.GetStudentsByAcademicYearClassDivisionAsync(academicYearId, classId, divisionId);

                if (students == null || !students.Any())
                {
                    return Ok(new { message = "No students found." });
                }
                // Fetch student result data for the given exam
                var results = await _context.results
                    .Include(r => r.studentsresults)
                    .ThenInclude(sr => sr.students)
                    .Include(r => r.subjects)
                    .Where(r => r.examtypeId == examId &&
                                r.academicYearId == academicYearId &&
                                r.classId == classId &&
                                r.divisionId == divisionId)
                    .ToListAsync();

                // Fetch grade boundaries
                var gradeMarks = await _context.GradeMark.ToListAsync();

                // Fetch ExamSubject data (for total maximum marks)
                var examSubjects = await _context.examsubjects
                    .Where(es => es.examId == examId)
                    .Include(es => es.subjects)
                    .ToListAsync();

                var logs = await _context.Attendancelogs
                    .Where(l => l.academicyearId == academicYearId && l.ClassId == classId && l.DivisionId == divisionId)
                    .ToListAsync();

                var attendanceRecords = await _context.attendances
                    .Where(a => a.AttendancelogId.HasValue)
                    .ToListAsync();

                var currentAcademicYear = await _context.AcademicYear
                    .FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);

                int? targetAcademicYearId = null;
                string targetAcademicYearRange = "Unknown";

                if (currentAcademicYear != null)
                {
                    var nextAcademicYear = await _context.AcademicYear
                        .Where(a => a.SchoolId == currentAcademicYear.SchoolId && a.StartDate > currentAcademicYear.StartDate)
                        .OrderBy(a => a.StartDate)
                        .FirstOrDefaultAsync();

                    if (nextAcademicYear != null)
                    {
                        targetAcademicYearId = nextAcademicYear.AcademicYearId;
                        targetAcademicYearRange = $"{nextAcademicYear.StartDate:dd-MM-yyyy} to {nextAcademicYear.EndDate:dd-MM-yyyy}";
                    }
                }
                // 🔹 Find the lowest grade name in this exam
                var lowestGrade = gradeMarks
                    .OrderBy(g => g.PercentageFrom)
                    .FirstOrDefault()?.GradeName ?? "N/A";

                var studentDTOs = students.Select(s =>
                {
                    double attendancePercentage = CalculateAttendancePercentageclass(s, logs, attendanceRecords);
                    string targetClassName = CalculateNextClass(s.Class?.Name ?? string.Empty);

                    int? targetClassId = _context.Classes
                        .Where(c => c.Name != null && c.Name.ToUpper() == targetClassName.ToUpper())
                        .Select(c => (int?)c.ClassId)
                        .FirstOrDefault();

                    // Fetch this student's results for the given exam
                    var studentResults = results
                        .SelectMany(r => r.studentsresults)
                        .Where(sr => sr.studentid == s.StudentId)
                        .ToList();

                    // 🧠 Check if student has no written and no practical marks (absent or missing)
                    bool noWrittenMarks = studentResults.All(sr => string.IsNullOrEmpty(sr.WrittenMarks));
                    bool noPracticalMarks = studentResults.All(sr => string.IsNullOrEmpty(sr.PracticalMarks));

                    int totalObtained = studentResults.Sum(sr =>
                        ParseMarks(sr.WrittenMarks) +
                        ParseMarks(sr.PracticalMarks) +
                        ParseMarks(sr.InternalMarks) +
                        ParseMarks(sr.VivaMarks));

                    int totalMaxMarks = examSubjects.Sum(es => es.ExamTotalMarks ?? 0);

                    double percentage = totalMaxMarks == 0 ? 0 : (totalObtained * 100.0) / totalMaxMarks;

                    string overallGrade = GetOverallGrade(totalObtained, totalMaxMarks, gradeMarks);
                    string status;

                    // 🧩 Logic for absent or failed
                    if (noWrittenMarks && noPracticalMarks)
                    {
                        overallGrade = lowestGrade;  // Show lowest grade
                        status = "Failed";
                    }
                    else if (overallGrade == lowestGrade)
                    {
                        status = "Failed";
                    }
                    else
                    {
                        status = "Passed";
                    }

                    return new getpromotestudentsdto
                    {
                        StudentId = s.StudentId,
                        FullName = $"{s.FirstName} {s.MiddelName ?? ""} {s.LastName}".Trim(),
                        AdmissionNumber = $"{s.AdmissionPrefix} {s.AdmissionNumber}",
                        CurrentClass = s.Class?.Name ?? "Unknown",
                        CurrentDivision = s.Division?.Name ?? "Unknown",
                        //PromotedClass = "Unknown", 
                        //PromotedDivision = "Unknown",
                        AttendancePercentage = attendancePercentage,
                        TargetClassId = targetClassId ?? 0,
                        TargetClassName = targetClassName,
                        TargetAcademicYearId = targetAcademicYearId ?? 0,
                        TargetAcademicYearRange = targetAcademicYearRange,
                        // 🔹 NEW FIELDS
                        TotalMarks = totalObtained,
                        TotalMaxMarks = totalMaxMarks,
                        Percentage = Math.Round(percentage, 2),
                        OverallGrade = overallGrade,
                        Status = status
                    };
                }).ToList();

                return Ok(studentDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }
        [HttpGet("Get-Students-To-promote")]
        public async Task<IActionResult> PromoteStudents([FromQuery] List<int> studentIds)
        {
            if (studentIds == null || !studentIds.Any())
                return BadRequest("Please provide a list of student IDs.");

            var students = await _promoteinterface.GetStudentsByIdsAsync(studentIds);
            if (students == null || !students.Any())
                return NotFound("No students found for the provided IDs.");

            var academicYear = students.First().AcademicYear;
            var currentAcademicYearId = academicYear.AcademicYearId;
            string academicYearName = $"{academicYear.StartDate.Year}-{academicYear.EndDate.Year}";

            string currentClassName = students.First().Class?.Name ?? "N/A";
            string currentdivisionName = students.First().Division?.Name ?? "N/A";
            int currentClassId = students.First().ClassId.Value;
            int currentDivisionId = students.First().DivisionId.Value;

            string nextClassName = CalculateNextClass(currentClassName);

            // Get promoted class id
            int promotedClassId = await _context.Classes
                .Where(c => c.Name == nextClassName)
                .Select(c => c.ClassId)
                .FirstOrDefaultAsync();

            // Preload attendance logs
            var attendanceLogs = await _context.Attendancelogs
                .Where(a => a.schoolId == students.First().SchoolId &&
                            a.academicyearId == currentAcademicYearId &&
                            a.IsAttendanceMarked)
                .ToListAsync();

            // Preload attendance records
            var attendanceRecords = await _context.attendances
                .Where(a => a.AttendancelogId.HasValue)
                .ToListAsync();

            // Prepare student DTOs with attendance percentage
            var studentDTOs = students.Select(s =>
            {
                var logIdsForStudent = attendanceLogs
                    .Where(log => log.ClassId == s.ClassId && log.DivisionId == s.DivisionId)
                    .Select(log => log.AttendanceLogId)
                    .ToList();

                int totalDays = logIdsForStudent.Count;
                int presentDays = attendanceRecords
                    .Where(a => a.studentid == s.StudentId &&
                                a.AttendanceStatus == true &&
                                a.AttendancelogId.HasValue &&
                                logIdsForStudent.Contains(a.AttendancelogId.Value))
                    .Count();

                double attendancePercentage = totalDays > 0
                    ? (presentDays * 100.0) / totalDays
                    : 0;

                var dto = s.ToStudentPromotionDetailDTO();
                dto.AttendancePercentage = Math.Round(attendancePercentage, 2);

                return dto;
            }).ToList();

            var response = new PromotionclassDTO
            {
                FromAcademicYearId = currentAcademicYearId,
                FromAcademicYearName = academicYearName,
                CurrentClass = currentClassName,
                CurrentDivision = currentdivisionName,
                PromotedClass = nextClassName,
                PromotedClassId = promotedClassId,
                Students = studentDTOs
            };

            return Ok(response);
        }///// Helper method to calculate the next class based on the current class name.
        /// This method attempts to extract the numeric portion of the class name and increments it.
        /// </summary>
        private string CalculateNextClass(string currentClassName)
        {
            currentClassName = currentClassName.Trim().ToUpper();

            if (currentClassName == "LKG")
                return "UKG";
            if (currentClassName == "UKG")
                return "1";

            // Try to extract any digit from the string (e.g., "Grade1", "Class 1")
            var numberMatch = System.Text.RegularExpressions.Regex.Match(currentClassName, @"\d+");

            if (numberMatch.Success && int.TryParse(numberMatch.Value, out int classNumber))
            {
                return (classNumber + 1).ToString();
            }

            return "Next Class";
        }


        [HttpPost("promote-students")]
        public async Task<IActionResult> PromoteStudents([FromBody] Addpromotiondto dto)
        {
            try
            {
                var promotions = await _promoteinterface.PromoteStudentsAsync(dto);

                if (promotions.Count == 0)
                {
                    return NotFound(new { Message = "No students were promoted." });
                }

                var promotionDetails = new List<GetClasspromotion>();

                foreach (var promotion in promotions)
                {
                    var student = await _context.Students.FindAsync(promotion.studentId);
                    if (student != null)
                    {
                        promotionDetails.Add(classpromoteMapper.ToPromotionResponseDTO(promotion, student));
                    }
                }

                return Ok(new { PromotionDetails = promotionDetails });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        private double CalculateAttendancePercentage(Student student, List<Attendancelog> attendanceLogs, List<Attendance> attendanceRecords)
        {
            if (student.ClassId == null || student.DivisionId == null)
                return 0;

            var admissionDate = student.AdmissionDate?.Date ?? DateTime.MinValue;

            // All logs for student's class & division
            var logsForStudent = attendanceLogs
                .Where(log => log.ClassId == student.ClassId && log.DivisionId == student.DivisionId)
                .ToList();

            int totalDays = logsForStudent.Count;
            int presentDays = 0;

            foreach (var log in logsForStudent)
            {
                var logDate = log.Attendancedate.ToDateTime(TimeOnly.MinValue).Date;

                // If attendance log date is before admission, student was absent (not yet enrolled)
                if (logDate < admissionDate)
                    continue;

                // Check if student is marked absent
                var attendanceRecord = attendanceRecords.FirstOrDefault(a =>
                    a.studentid == student.StudentId && a.AttendancelogId == log.AttendanceLogId);

                bool isAbsent = attendanceRecord != null && attendanceRecord.AttendanceStatus == false;

                if (!isAbsent)
                    presentDays++;
            }

            return totalDays > 0 ? Math.Round((presentDays * 100.0) / totalDays, 2) : 0;
        }
        private double CalculateAttendancePercentageclass(Student student, List<Attendancelog> logs, List<Attendance> attendanceRecords)
        {
            if (student.ClassId == null || student.DivisionId == null)
                return 0;

            var admissionDate = student.AdmissionDate?.Date ?? DateTime.MinValue;

            // Only consider logs after or on the student's admission date
            var relevantLogs = logs
                .Where(log =>
                    log.ClassId == student.ClassId &&
                    log.DivisionId == student.DivisionId
                    )
                .ToList();

            int totalDays = relevantLogs.Count;
            int presentDays = 0;

            foreach (var log in relevantLogs)
            {
                var logDate = log.Attendancedate.ToDateTime(TimeOnly.MinValue).Date;

                // If attendance log date is before admission, student was absent (not yet enrolled)
                if (logDate < admissionDate)
                    continue;

                // Check if student is marked absent
                var attendanceRecord = attendanceRecords.FirstOrDefault(a =>
                    a.studentid == student.StudentId && a.AttendancelogId == log.AttendanceLogId);

                bool isAbsent = attendanceRecord != null && attendanceRecord.AttendanceStatus == false;

                if (!isAbsent)
                    presentDays++;
            }

            return totalDays > 0 ? Math.Round((presentDays * 100.0) / totalDays, 2) : 0;

        }

        private static int ParseMarks(string marks)
        {
            return decimal.TryParse(marks, out var result) ? (int)Math.Round(result) : 0;
        }

        private static string GetOverallGrade(int obtainedMarks, int maxMarks, IEnumerable<GradeMark> gradeMarks)
        {
            if (maxMarks == 0) return "N/A";

            var percentage = (obtainedMarks * 100.0) / maxMarks;

            var matchingGrade = gradeMarks
                .FirstOrDefault(g => percentage >= g.PercentageFrom && percentage <= g.PercentageUpto);

            return matchingGrade?.GradeName ?? "N/A";
        }

    }
}
