using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Repository;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Globalization;
using System.Net;
using SMSystem.Entity.ModelDTO.AllocateTeacherDTO;
using SMSystem.Entity.ModelDTO.AttendanceDTO.Mobile;
using DocumentFormat.OpenXml.Wordprocessing;
using Humanizer;

namespace SMSystem.Services.Repository
{
    public class AttendanceRepository : AttendanceInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly StudentInterface _studentInterface;
        private readonly DivisionInterface _division;
        private readonly ClassInterface _classes;

        public AttendanceRepository(ApplicationDbContext context, StudentInterface studentInterface, DivisionInterface division, ClassInterface classes)
        {
            _context = context;
            _studentInterface = studentInterface;
            _division = division;
            _classes = classes;

        }
        public async Task<Attendancelog> GetAttendancelogAsync(AttendanceDTO log)
        {
            // Validate school
            var school = await _context.Schools.FindAsync(log.schoolId);
            if (school == null) throw new KeyNotFoundException("School not found.");

            // Validate class
            var @class = await _context.Classes.FindAsync(log.classid);
            if (@class == null) throw new KeyNotFoundException("Class not found.");
            if (@class.SchoolId != log.schoolId)
                throw new KeyNotFoundException("Class does not belong to the specified school.");

            // Validate division
            var division = await _context.Divisions.FindAsync(log.divisionid);
            if (division == null) throw new KeyNotFoundException("Division not found.");
            if (division.ClassId != log.classid)
                throw new KeyNotFoundException("Division does not belong to the specified class.");
            // Validate academic year
            var academicYear = await _context.AcademicYear.FindAsync(log.academicyearId);
            if (academicYear == null)
            {
                throw new KeyNotFoundException("Academic year not found.");
            }

            if (!academicYear.IsCurrentlyActive)
            {
                throw new KeyNotFoundException("Cannot take attendance. Academic year is not active.");
            }

            // Check if Attendancelog already exists
            var logs = await _context.Attendancelogs
                .FirstOrDefaultAsync(a =>
                    a.ClassId == log.classid &&
                    a.DivisionId == log.divisionid &&
                    a.academicyearId == log.academicyearId &&
                    a.Attendancedate == log.Attendancedate);

            if (logs == null)
            {
                logs = new Attendancelog
                {
                    schoolId = log.schoolId,
                    academicyearId = log.academicyearId,
                    ClassId = log.classid,
                    DivisionId = log.divisionid,
                    Attendancedate = log.Attendancedate
                };

                await _context.Attendancelogs.AddAsync(logs);
                await _context.SaveChangesAsync();
            }

            // Load existing attendance records for this log
            var existingAttendance = await _context.attendances
                .Where(a => a.AttendancelogId == logs.AttendanceLogId)
                .ToListAsync();

            if (log.studentData != null && log.studentData.Any())
            {
                // Validate student IDs belong to the class/division
                var validStudentIds = await _context.Students
                    .Where(s => s.ClassId == log.classid && s.DivisionId == log.divisionid)
                    .Select(s => s.StudentId)
                    .ToListAsync();

                var invalidIds = log.studentData
                    .Where(s => !validStudentIds.Contains(s.studentid))
                    .Select(s => s.studentid)
                    .ToList();

                if (invalidIds.Any())
                {
                    throw new KeyNotFoundException($"Invalid student IDs for this class/division: {string.Join(", ", invalidIds)}");
                }

                // Find new absent students
                var newAbsentIds = log.studentData
                    .Where(s => s.AttendanceStatus == false)
                    .Select(s => s.studentid)
                    .ToHashSet();

                var existingAbsentIds = existingAttendance
                    .Select(a => a.studentid)
                    .ToHashSet();

                // Remove those now present
                var toRemove = existingAttendance
                    .Where(a => !newAbsentIds.Contains(a.studentid))
                    .ToList();

                if (toRemove.Any())
                {
                    _context.attendances.RemoveRange(toRemove);
                }

                // Add new absent records
                var toAdd = newAbsentIds
                    .Where(id => !existingAbsentIds.Contains(id))
                    .Select(id => new Attendance
                    {
                        AttendancelogId = logs.AttendanceLogId,
                        studentid = id,
                        AttendanceStatus = false
                    })
                    .ToList();

                if (toAdd.Any())
                {
                    _context.attendances.AddRange(toAdd);
                }

                await _context.SaveChangesAsync();
            }
            else
            {
                // All are present — remove all existing absent records
                if (existingAttendance.Any())
                {
                    _context.attendances.RemoveRange(existingAttendance);
                    await _context.SaveChangesAsync();
                }
            }

            return logs;
        }
        public async Task<AttendancePercentageDTO?> GetAttendancePercentageByClassTeacherAsync(
      string teacherId, int classId, int divisionId, int month, int year, int academicYearId)
        {
            //  Step 1: Check if teacher is allocated to the class/division
            var isTeacherAllocated = await _context.TeacherAllocations.AnyAsync(a =>
                a.TeacherId == teacherId &&
                a.ClassId == classId &&
                a.DivisionId == divisionId &&
                a.AcademicYearId == academicYearId);

            if (!isTeacherAllocated)
                return null; //  Teacher not allocated

            //  Step 2: Check if teacher is assigned as class teacher
            var classTeacherAssignment = await _context.Assignteachers
                .Include(a => a.Class)
                .Include(a => a.division)
                .FirstOrDefaultAsync(a =>
                    a.teacher_id == teacherId &&
                    a.class_id == classId &&
                    a.div_id == divisionId);

            if (classTeacherAssignment == null)
                return null; //  Not a class teacher for this class/division

            //  Step 3: Get students of the class/division
            var students = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
                .Select(s => new { s.StudentId, s.AdmissionDate })
                .ToListAsync();

            //  Step 4: Get attendance logs
            var logs = await _context.Attendancelogs
                .Where(l =>
                    l.ClassId == classId &&
                    l.DivisionId == divisionId &&
                    l.academicyearId == academicYearId &&
                    l.Attendancedate.Month == month &&
                    l.Attendancedate.Year == year &&
                    l.IsAttendanceMarked)
                .Include(l => l.Attendances)
                .ToListAsync();

            if (!logs.Any())
            {
                return new AttendancePercentageDTO
                {
                    ClassName = classTeacherAssignment.Class.Name,
                    DivisionName = classTeacherAssignment.division.Name,
                    AcademicYearId = academicYearId,
                    Month = month,
                    Year = year,
                    PresentPercentage = 0,
                    AbsentPercentage = 0
                };
            }

            int totalPresentCount = 0;
            int totalAbsentCount = 0;

            foreach (var log in logs)
            {
                var date = log.Attendancedate.ToDateTime(TimeOnly.MinValue);
                var eligibleStudentIds = students
                    .Where(s => s.AdmissionDate <= date)
                    .Select(s => s.StudentId)
                    .ToList();

                var absentStudentIds = log.Attendances?
                    .Where(a => !a.AttendanceStatus && eligibleStudentIds.Contains(a.studentid))
                    .Select(a => a.studentid)
                    .ToList() ?? new List<int>();

                int absentCount = absentStudentIds.Count;
                int presentCount = eligibleStudentIds.Count - absentCount;

                totalPresentCount += presentCount;
                totalAbsentCount += absentCount;
            }

            int totalExpected = totalPresentCount + totalAbsentCount;
            double presentPercent = totalExpected > 0 ? (totalPresentCount * 100.0) / totalExpected : 0;
            double absentPercent = totalExpected > 0 ? (totalAbsentCount * 100.0) / totalExpected : 0;

            return new AttendancePercentageDTO
            {
                ClassName = classTeacherAssignment.Class.Name,
                DivisionName = classTeacherAssignment.division.Name,
                AcademicYearId = academicYearId,
                Month = month,
                Year = year,
                PresentPercentage = Math.Round(presentPercent, 2),
                AbsentPercentage = Math.Round(absentPercent, 2)
            };
        }

        public async Task<List<WeeklyAttendanceResponseDTO>> GetWeeklyAttendanceAsync(string teacherId,int month, int year, int academicYearId, int schoolId)
        {
            var firstDay = new DateTime(year, month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Step 1: Get assigned class/division for the teacher
            var assignedClass = await _context.Assignteachers
                .Where(a => a.teacher_id == teacherId && a.SchoolId == schoolId)
                .Select(a => new { a.class_id, a.div_id })
                .FirstOrDefaultAsync();

            if (assignedClass == null)
                return new List<WeeklyAttendanceResponseDTO>();

            // Step 2: Fetch  attendance logs
            var logs = await _context.Attendancelogs
          .Include(al => al.Class)
          .Include(al => al.Division)
          .Include(al => al.AcademicYear)
          .Include(al => al.Attendances)
          .Where(al =>
              al.Attendancedate >= DateOnly.FromDateTime(firstDay) &&
              al.Attendancedate <= DateOnly.FromDateTime(lastDay) &&
              al.Attendancedate <= today &&
              al.academicyearId == academicYearId &&
              al.schoolId == schoolId &&al.ClassId == assignedClass.class_id &&
            al.DivisionId == assignedClass.div_id)
          .ToListAsync();

            var grouped = logs
         .GroupBy(al => new
         {
             al.ClassId,
             al.DivisionId,
             ClassName = al.Class.Name,
             DivisionName = al.Division.Name,
             al.AcademicYear.AcademicYearId
         });

            var result = new List<WeeklyAttendanceResponseDTO>();
            foreach (var group in grouped)
            {
                var weeklyData = new List<WeeklyStatDTO>();
                for (int i = 0; i < 5; i++)
                {
                    var weekStart = firstDay.AddDays(i * 7);
                    var weekEnd = weekStart.AddDays(6);
                    if (weekStart > lastDay) break;
                    if (weekEnd > lastDay) weekEnd = lastDay;

                    var weekLogs = group
                        .Where(l => l.Attendancedate >= DateOnly.FromDateTime(weekStart) &&
                                    l.Attendancedate <= DateOnly.FromDateTime(weekEnd))
                        .ToList();

                    int totalAbsent = 0;
                    int totalPresent = 0;

                    foreach (var log in weekLogs)
                    {
                        var attendanceDate = log.Attendancedate;

                        // Students must be admitted on or before this date
                        var totalStudents = await _context.Students
                            .Where(s =>
                                s.ClassId == group.Key.ClassId &&
                                s.DivisionId == group.Key.DivisionId &&
                                s.AcademicYearId == academicYearId &&
                                s.SchoolId == schoolId &&
                                s.AdmissionDate <= attendanceDate.ToDateTime(TimeOnly.MinValue))
                            .CountAsync();

                        var absentCount = log.Attendances?.Count ?? 0;

                        totalAbsent += absentCount;
                        totalPresent += (totalStudents - absentCount);

                    }

                    weeklyData.Add(new WeeklyStatDTO
                    {
                        Week = $"Week {i + 1}",
                        PresentCount = totalPresent,
                        AbsentCount = totalAbsent
                    });
                }
            

            result.Add(new WeeklyAttendanceResponseDTO
            {  classId=group.Key.ClassId,
                ClassName = group.Key.ClassName,
                divisionId=group.Key.DivisionId,
                DivisionName = group.Key.DivisionName,
                AcademicYearId = group.Key.AcademicYearId,
                WeeklyAttendance = weeklyData
            });
        }

    return result;
}

}
}



//        public async Task<List<Attendance>> GetAttendancesAsync(AttendanceDTO attendanceDto)
//        {
//            // Validate Class
//            var classExists = await _context.Classes.AnyAsync(c => c.ClassId == attendanceDto.classid);
//            if (!classExists)
//                throw new Exception($"Class does not exist.");

//            // Validate Division
//            var divisionExists = await _context.Divisions.AnyAsync(d => d.DivisionId == attendanceDto.divisionid);
//            if (!divisionExists)
//                throw new Exception($"Division does not exist.");

//            // Validate Academic Year
//            var academicYear = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == attendanceDto.academicyearId);
//            if (academicYear == null)
//                throw new Exception($"Academic Year does not exist.");
//            // Convert DateTime.Now.Date to DateOnly
//            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

//            // Restrict Future Dates
//            if (attendanceDto.Attendancedate > today)
//                throw new Exception("Attendance cannot be marked for future dates.");


//            // Ensure Attendance Date falls within the Academic Year
//            if (attendanceDto.Attendancedate < academicYear.StartDate || attendanceDto.Attendancedate > academicYear.EndDate)
//                throw new Exception($"Attendance date must be within the academic year {academicYear.StartDate:yyyy-MM-dd} to {academicYear.EndDate:yyyy-MM-dd}.");

//            // Validate School
//            var schoolExists = await _context.Schools.AnyAsync(s => s.Id == attendanceDto.schoolId);
//            if (!schoolExists)
//                throw new Exception($"School does not exist.");
//            // Retrieve all students for the specified class and division
//            var studentsInClass = await _context.Students
//                .Where(s => s.ClassId == attendanceDto.classid && s.DivisionId == attendanceDto.divisionid &&
//                    !s.IsDeleted) // Exclude deleted students
//                .ToListAsync();

//            // Ensure all students are included in the attendanceDto
//            var studentIdsInClass = studentsInClass.Select(s => s.StudentId).ToHashSet();
//            var studentIdsInAttendance = attendanceDto.studentData.Select(s => s.studentid).ToHashSet();

//            var missingStudentIds = studentIdsInClass.Except(studentIdsInAttendance).ToList();
//            if (missingStudentIds.Any())
//            {
//                var missingStudents = studentsInClass
//                    .Where(s => missingStudentIds.Contains(s.StudentId))
//                    .Select(s => $"{s.FirstName} {s.LastName} (ID: {s.StudentId})")
//                    .ToList();

//                throw new Exception($"Attendance of all students in the class should be taken. Missing Attendance of some students.");
//            }

//            // Check if attendance has already been marked for the given date
//            var isAttendanceMarked = await _context.Attendancelogs.AnyAsync(log =>
//                log.ClassId == attendanceDto.classid &&
//                log.DivisionId == attendanceDto.divisionid &&
//                log.Attendancedate == attendanceDto.Attendancedate &&
//                log.schoolId == attendanceDto.schoolId &&
//                log.academicyearId == attendanceDto.academicyearId &&
//                log.IsAttendanceMarked);

//            if (isAttendanceMarked)
//                throw new Exception($"Attendance for class on date {attendanceDto.Attendancedate:yyyy-MM-dd} has already been marked.");

//            // Check for duplicate student IDs in the input
//            var duplicateStudentIds = attendanceDto.studentData
//                .GroupBy(s => s.studentid)
//                .Where(g => g.Count() > 1)
//                .Select(g => g.Key)
//                .ToList();

//            if (duplicateStudentIds.Any())
//            {
//                throw new Exception($"Duplicate entries found for student IDs: {string.Join(", ", duplicateStudentIds)}. Attendance cannot be saved.");
//            }

//            // Check if AttendanceLog already exists
//            var existingLog = await _context.Attendancelogs.FirstOrDefaultAsync(log =>
//                log.ClassId == attendanceDto.classid &&
//                log.DivisionId == attendanceDto.divisionid &&
//                log.Attendancedate == attendanceDto.Attendancedate &&
//                log.schoolId == attendanceDto.schoolId &&
//                log.academicyearId == attendanceDto.academicyearId);

//            if (existingLog == null)
//            {
//                var attendanceLog = new Attendancelog
//                {
//                    ClassId = attendanceDto.classid,
//                    DivisionId = attendanceDto.divisionid,
//                    Attendancedate = attendanceDto.Attendancedate,
//                    schoolId = attendanceDto.schoolId,
//                    academicyearId = attendanceDto.academicyearId,
//                    IsAttendanceMarked = false
//                };

//                await _context.Attendancelogs.AddAsync(attendanceLog);
//                await _context.SaveChangesAsync();
//            }

//            // Process Student Attendance for Absent Students Only
//            var addedAttendances = new List<Attendance>();
//            foreach (var studentAttendance in attendanceDto.studentData)
//            {
//                var student = await _context.Students.FirstOrDefaultAsync(s =>
//                    s.StudentId == studentAttendance.studentid &&
//                    s.ClassId == attendanceDto.classid &&
//                    s.DivisionId == attendanceDto.divisionid);

//                if (student == null)
//                    throw new Exception($"Student with ID {studentAttendance.studentid} does not belong to the specified class and division.");

//                if (!studentAttendance.AttendanceStatus) // Only process absent students
//                {
//                    var existingAttendance = await _context.attendances.FirstOrDefaultAsync(a =>
//                        a.studentid == studentAttendance.studentid &&
//                        a.Attendancedate == attendanceDto.Attendancedate);

//                    if (existingAttendance != null)
//                        throw new Exception($"Attendance already exists for student with ID {studentAttendance.studentid} on date {attendanceDto.Attendancedate}.");

//                    var attendance = new Attendance
//                    {
//                        classid = attendanceDto.classid,
//                        divisionid = attendanceDto.divisionid,
//                        Attendancedate = attendanceDto.Attendancedate,
//                        AttendanceStatus = studentAttendance.AttendanceStatus,
//                        studentid = studentAttendance.studentid,
//                        academicyearId = attendanceDto.academicyearId,
//                        schoolId = attendanceDto.schoolId
//                    };

//                    addedAttendances.Add(attendance);
//                }
//            }

//            // Mark Attendance Log as Complete if attendance is processed
//            if (addedAttendances.Any() || attendanceDto.studentData.All(s => s.AttendanceStatus))
//            {
//                var log = await _context.Attendancelogs.FirstOrDefaultAsync(log =>
//                    log.ClassId == attendanceDto.classid &&
//                    log.DivisionId == attendanceDto.divisionid &&
//                    log.Attendancedate == attendanceDto.Attendancedate &&
//                    log.schoolId == attendanceDto.schoolId &&
//                    log.academicyearId == attendanceDto.academicyearId);

//                if (log != null)
//                {
//                    log.IsAttendanceMarked = true;
//                    _context.Attendancelogs.Update(log);
//                }
//            }

//            // Save attendance records and log changes
//            if (addedAttendances.Any())
//                await _context.attendances.AddRangeAsync(addedAttendances);

//            await _context.SaveChangesAsync();
//            return addedAttendances;
//        }

//        public async Task<Attendance> UpdateAttendanceAsync(int attendanceid, Attendance attendance)
//        {
//            var existingattendance = await _context.attendances.FindAsync(attendanceid);
//            if (existingattendance is null)
//            {
//                return null;
//            }
//            existingattendance.AttendanceStatus = attendance.AttendanceStatus;

//            // Update other properties as needed

//            await _context.SaveChangesAsync();
//            return existingattendance;

//        }
//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceForDateRangeAsync(int classId, int divisionId, DateOnly startDate, DateOnly endDate, int academicyearId, int schoolId)
//        {
//            // Fetch attendance logs to check if attendance was marked during the provided date range
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.schoolId == schoolId && log.academicyearId == academicyearId && log.ClassId == classId && log.DivisionId == divisionId &&
//                              log.Attendancedate >= startDate && log.Attendancedate <= endDate)
//                .ToListAsync();

//            // Filter logs to get the dates where attendance was marked
//            var markedDates = attendanceLogs
//                .Where(log => log.academicyearId == academicyearId && log.schoolId == schoolId && log.IsAttendanceMarked)
//                .Select(log => log.Attendancedate)
//                .ToHashSet(); // Use HashSet for fast lookup

//            // Fetch attendance records for the provided date range
//            var attendances = await _context.attendances
//                .Include(a => a.students)
//                .Include(a => a.Classes)
//                .Include(a => a.Divisions)
//                .Include(a => a.school).Include(a => a.academicyear)
//                .Where(a => a.schoolId == schoolId && a.academicyearId == academicyearId && a.classid == classId && a.divisionid == divisionId &&
//                            a.Attendancedate >= startDate && a.Attendancedate <= endDate)
//                .ToListAsync();

//            // Fetch all students in the class
//            var allStudents = await _context.Students
//                .Where(s => s.SchoolId == schoolId && s.AcademicYearId == academicyearId && s.ClassId == classId && s.DivisionId == divisionId)
//                .ToListAsync();

//            // Generate the list of dates for the provided range
//            var dateRange = Enumerable.Range(0, (endDate.ToDateTime(new TimeOnly()) - startDate.ToDateTime(new TimeOnly())).Days + 1)
//                .Select(offset => startDate.AddDays(offset))
//                .OrderBy(d => d)
//                .ToList();

//            return (dateRange, attendances, allStudents, attendanceLogs);
//        }

//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceForTeacherLast7DaysAsync(string teacherId, int academicyearId, int schoolId)
//        {
//            var today = DateOnly.FromDateTime(DateTime.UtcNow);
//            var startDate = today.AddDays(-6); // Last 7 days including today

//            // Fetch attendance logs to check if attendance was marked
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.schoolId == schoolId && log.academicyearId == academicyearId && log.ClassId != null && log.DivisionId != null &&
//                              log.Attendancedate >= startDate &&
//                              log.Attendancedate <= today)
//                .ToListAsync();

//            // Filter logs to get the dates where attendance was marked
//            var markedDates = attendanceLogs
//                .Where(log => log.schoolId == schoolId && log.academicyearId == academicyearId && log.IsAttendanceMarked)
//                .Select(log => log.Attendancedate)
//                .ToHashSet(); // Use HashSet for fast lookup

//            // Fetch attendance records
//            var attendances = await _context.attendances
//                .Include(a => a.students)
//                .Include(a => a.Classes)
//                .Include(a => a.Divisions)
//                 .Include(a => a.school).Include(a => a.academicyear)
//                .Where(a =>
//                    _context.Assignteachers.Any(at => at.SchoolId == schoolId && at.teacher_id == teacherId &&
//                                                         at.class_id == a.classid &&
//                                                         at.div_id == a.divisionid) &&
//                    markedDates.Contains(a.Attendancedate))
//                .ToListAsync();

//            // Get the class ID from the attendance records (assuming all records are for the same class)
//            var classId = attendances.FirstOrDefault()?.classid;
//            var schoolsId = attendances.FirstOrDefault()?.schoolId;
//            var academicsId = attendances.FirstOrDefault()?.academicyearId;

//            // Fetch all students in the class
//            var allStudents = await _context.Students
//        .Where(s => s.SchoolId == schoolsId && s.AcademicYearId == academicsId && s.ClassId == classId)
//        .ToListAsync();

//            // Generate a list of the last 7 days including today
//            var last7Days = Enumerable.Range(0, 7)
//                .Select(offset => today.AddDays(-offset))
//                .OrderBy(d => d)
//                .ToList();

//            return (last7Days, attendances, allStudents, attendanceLogs);
//        }
//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceByDateClassDivisionAsync(DateOnly date, int classId, int divisionId, int academicyearId, int schoolId)
//        {
//            // Calculate the start date (7 days before the given date)
//            var startDate = date.AddDays(-7);

//            // Fetch attendance logs to check if attendance was marked within the last 7 days
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.schoolId == schoolId && log.academicyearId == academicyearId && log.ClassId == classId && log.DivisionId == divisionId &&
//                              log.Attendancedate >= startDate && log.Attendancedate <= date)
//                .ToListAsync();

//            // Fetch attendance records for the class and division within the last 7 days
//            var attendances = await _context.attendances
//                .Include(a => a.students)
//                .Include(a => a.Classes)
//                .Include(a => a.Divisions)
//                 .Include(a => a.school).Include(a => a.academicyear)
//                .Where(a => a.schoolId == schoolId && a.academicyearId == academicyearId && a.classid == classId && a.divisionid == divisionId &&
//                            a.Attendancedate >= startDate && a.Attendancedate <= date)
//                .ToListAsync();
//            var classesId = attendances.FirstOrDefault()?.classid;
//            var schoolsId = attendances.FirstOrDefault()?.schoolId;
//            var academicsId = attendances.FirstOrDefault()?.academicyearId;

//            // Fetch all students in the class and division
//            var allStudents = await _context.Students
//                .Where(s => s.SchoolId == schoolsId && s.AcademicYearId == academicsId && s.ClassId == classId && s.DivisionId == divisionId)
//                .ToListAsync();

//            var last7Days = Enumerable.Range(0, 7)
//                   .Select(offset => date.AddDays(-offset))
//                   .OrderBy(d => d)
//                   .ToList();



//            return (last7Days, attendances, allStudents, attendanceLogs);
//        }
//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetMonthlyAttendancesAsync(int classId, int divisionId, int month, int year, int schoolId, int academicYearId)
//        {
//            // Get the start and end date of the month in DateOnly format
//            var today = DateOnly.FromDateTime(DateTime.UtcNow); // Current UTC date
//            var startDate = new DateOnly(today.Year, today.Month, 1); // First day of the current month in UTC
//            var endDate = startDate.AddMonths(1).AddDays(-1); // Last day of the current month

//            // Generate a list of all dates in the month
//            var allDates = Enumerable.Range(0, endDate.Day)
//                                     .Select(day => startDate.AddDays(day))
//                                     .ToList();

//            // Fetch all attendance logs for the given month (using DateOnly for the comparisons)
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.academicyearId == academicYearId && log.schoolId == schoolId
//                             && log.ClassId == classId && log.DivisionId == divisionId
//                             && log.Attendancedate >= startDate  // Compare DateOnly values
//                             && log.Attendancedate <= endDate)  // Compare DateOnly values
//                .ToListAsync();

//            // Fetch all attendance records for the given month (using DateOnly for the comparisons)
//            var attendances = await _context.attendances
//                .Where(a => a.schoolId == schoolId && a.academicyearId == academicYearId && a.classid == classId && a.divisionid == divisionId
//                            && a.Attendancedate >= startDate  // Compare DateOnly values
//                            && a.Attendancedate <= endDate)   // Compare DateOnly values
//                .ToListAsync();

//            // Fetch all students in the class
//            var allStudents = await _context.Students
//                .Where(s => s.SchoolId == schoolId && s.ClassId == classId && s.DivisionId == divisionId)
//                .ToListAsync();

//            // Extract the dates from the attendance logs for when attendance was marked
//            var markedDates = attendanceLogs.Select(log => log.Attendancedate).ToList();

//            // Return the list of dates in the month, attendance records, students, and logs
//            return (allDates, attendances, allStudents, attendanceLogs);
//        }

//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Student> AllStudents, List<Attendancelog> AttendanceLogs)> GetAttendanceForCurrentWeekAsync(int classId, int divisionId, int academicYearId, int schoolId)
//        {
//            // Calculate the start and end date of the current week (assuming the week starts on Monday)
//            var today = DateOnly.FromDateTime(DateTime.UtcNow);
//            var dayOfWeek = (int)today.DayOfWeek;
//            var startOfWeek = today.AddDays(-(dayOfWeek == 0 ? 6 : dayOfWeek - 1)); // Sunday = 0, Monday = 1, ..., Saturday = 6
//            var endOfWeek = startOfWeek.AddDays(6); // End of the week is Saturday

//            // Fetch attendance logs to check if attendance was marked during the week
//            var attendanceLogs = await _context.Attendancelogs
//       .Where(log => log.academicyearId == academicYearId && log.schoolId == schoolId && log.ClassId == classId && log.DivisionId == divisionId &&
//                     log.Attendancedate >= startOfWeek && log.Attendancedate <= endOfWeek)
//       .ToListAsync();

//            // Filter logs to get the dates where attendance was marked
//            var markedDates = attendanceLogs
//                .Where(log => log.academicyearId == academicYearId && log.schoolId == schoolId && log.IsAttendanceMarked)
//                .Select(log => log.Attendancedate)
//                .ToHashSet(); // Use HashSet for fast lookup

//            // Fetch attendance records for the week
//            var attendances = await _context.attendances
//                .Include(a => a.students)
//                .Include(a => a.Classes)
//                .Include(a => a.Divisions)
//                .Include(a => a.school).Include(a => a.academicyear)
//                .Where(a => a.schoolId == schoolId && a.academicyearId == academicYearId && a.classid == classId && a.divisionid == divisionId && a.Attendancedate >= startOfWeek && a.Attendancedate <= endOfWeek)
//                .ToListAsync();

//            // Fetch all students in the class
//            var allStudents = await _context.Students
//                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
//                .ToListAsync();

//            // Generate the list of dates for the current week
//            var weekDates = Enumerable.Range(0, 7)
//                .Select(dayOffset => startOfWeek.AddDays(dayOffset))
//                .OrderBy(d => d)
//                .ToList();

//            return (weekDates, attendances, allStudents, attendanceLogs);
//        }
//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Attendancelog> AttendanceLogs)> GetAttendanceForCurrentWeekByStudentAsync(int studentId, int academicyearId, int schoolId)
//        {
//            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
//            var startDate = currentDate.AddDays(-7);

//            // Fetch attendance logs to check if attendance was marked within the last 7 days (no need for StudentId here)
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.academicyearId == academicyearId && log.schoolId == schoolId && log.Attendancedate >= startDate && log.Attendancedate <= currentDate)
//                .ToListAsync();

//            // Fetch attendance records for the student within the last 7 days
//            var attendances = await _context.attendances
//                .Where(a => a.schoolId == schoolId && a.academicyearId == academicyearId && a.studentid == studentId &&
//                            a.Attendancedate >= startDate && a.Attendancedate <= currentDate)
//                .ToListAsync();

//            // Generate the last 7 days as a list of DateOnly
//            var last7Days = Enumerable.Range(0, 7)
//                .Select(offset => currentDate.AddDays(-offset))
//                .OrderBy(d => d)
//                .ToList();

//            return (last7Days, attendances, attendanceLogs);
//        }

//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Attendancelog> AttendanceLogs)> GetMonthlyAttendanceByStudentAsync(int studentId, int month, int year, int academicyearId, int schoolId)
//        {
//            var startDate = new DateOnly(year, month, 1);
//            var endDate = startDate.AddMonths(1).AddDays(-1);
//            var allDates = Enumerable.Range(0, endDate.Day)
//                                     .Select(day => startDate.AddDays(day))
//                                     .ToList();
//            // Fetch all attendance logs for the month (even if no absentees)
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.academicyearId == academicyearId && log.schoolId == schoolId &&
//                              log.Attendancedate.Month == month && log.Attendancedate.Year == year)
//                .ToListAsync();
//            var attendances = await _context.attendances
//              .Where(a => a.schoolId == schoolId && a.academicyearId == academicyearId && a.studentid == studentId &&
//                          a.Attendancedate.Month == month && a.Attendancedate.Year == year)
//              .ToListAsync();
//            var markedDates = attendanceLogs.Select(log => log.Attendancedate).ToList();

//            // Return both the marked dates and the attendance records
//            return (allDates, attendances, attendanceLogs);

//        }

//        public async Task<AttendanceResponseDTO> GetAttendanceAsync(int classId, int divisionId, int schoolId, int academicYearId, int month, int year)
//        {
//            // Calculate start and end dates for the month
//            var startDate = new DateTime(year, month, 1);
//            var endDate = startDate.AddMonths(1).AddDays(-1);

//            // Fetch attendance logs for the month
//            var attendanceLogData = await _context.Attendancelogs
//                .Where(al => al.ClassId == classId && al.schoolId == schoolId &&
//                             al.DivisionId == divisionId &&
//                             al.academicyearId == academicYearId &&
//                             al.Attendancedate >= DateOnly.FromDateTime(startDate) &&
//                             al.Attendancedate <= DateOnly.FromDateTime(endDate))
//                .ToListAsync();

//            // Fetch all students in the class and division
//            var allStudentsInClass = await _context.Students
//                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
//                .ToListAsync();

//            // Prepare the response
//            var attendanceByDate = new List<AttendanceDayDTO>();

//            // Loop through each day of the month
//            for (var date = startDate; date <= endDate; date = date.AddDays(1))
//            {
//                var logEntry = attendanceLogData.FirstOrDefault(al => al.Attendancedate == DateOnly.FromDateTime(date));

//                if (logEntry != null && logEntry.IsAttendanceMarked)
//                {
//                    // Check if attendance entries exist for the day
//                    var attendanceData = await _context.attendances
//                        .Where(a => a.classid == classId && a.schoolId == schoolId &&
//                                    a.divisionid == divisionId &&
//                                    a.academicyearId == academicYearId &&
//                                    a.Attendancedate == DateOnly.FromDateTime(date))
//                        .ToListAsync();

//                    // If no entries exist, assume all students are present
//                    var studentsForDate = allStudentsInClass.Select(student =>
//                    {
//                        var attendanceForDay = attendanceData.FirstOrDefault(a => a.studentid == student.StudentId);

//                        return new StudentsAttendanceDTO
//                        {
//                            Id = student.StudentId,
//                            RollNo = student.RollNo,
//                            Name = $"{student.FirstName} {student.LastName}",
//                            Gender = student.Gender.ToString(),
//                            Status = attendanceForDay != null && !attendanceForDay.AttendanceStatus ? "Absent" : "Present"
//                        };
//                    }).ToList();

//                    attendanceByDate.Add(new AttendanceDayDTO
//                    {
//                        Date = date.ToString("yyyy-MM-dd"),
//                        Students = studentsForDate
//                    });
//                }
//                else
//                {
//                    // Attendance not marked for this day
//                    attendanceByDate.Add(new AttendanceDayDTO
//                    {
//                        Date = date.ToString("yyyy-MM-dd"),
//                        Students = new List<StudentsAttendanceDTO>()
//                    });
//                }
//            }

//            // Return the final response
//            return new AttendanceResponseDTO
//            {
//                Class = classId.ToString(),
//                Division = divisionId.ToString(),
//                AcademicYearName = $"{year}-{year + 1}",
//                Attendance = attendanceByDate
//            };
//        }




//        public async Task<AttendanceSummaryDTO> GetAttendanceSchool(int schoolId, int academicYearId, int? classId = null, int? divisionId = null)
//        {
//            var today = DateOnly.FromDateTime(DateTime.Today);

//            // Step 1: Get total students based on schoolId, academicYearId, and optional classId and divisionId
//            var totalStudentsQuery = _context.Students
//                .Where(s => s.SchoolId == schoolId && !s.IsDeleted &&
//                            s.AcademicYearId == academicYearId &&
//                            (classId == null || s.ClassId == classId) &&
//                            (divisionId == null || s.DivisionId == divisionId));

//            var totalStudents = await totalStudentsQuery.ToListAsync();
//            var totalStudentsCount = totalStudents.Count;

//            // Step 2: Get the attendance logs for the day (if any)
//            var attendanceLogsQuery = _context.Attendancelogs
//                .Where(al => al.schoolId == schoolId &&
//                             al.academicyearId == academicYearId &&
//                             al.Attendancedate == today &&
//                             al.IsAttendanceMarked);

//            if (classId.HasValue)
//                attendanceLogsQuery = attendanceLogsQuery.Where(al => al.ClassId == classId);

//            if (divisionId.HasValue)
//                attendanceLogsQuery = attendanceLogsQuery.Where(al => al.DivisionId == divisionId);

//            var attendanceLogs = await attendanceLogsQuery.ToListAsync();

//            // If no attendance is marked, return total students but with zero for others
//            if (!attendanceLogs.Any())
//            {
//                return new AttendanceSummaryDTO
//                {
//                    TotalStudents = totalStudentsCount,
//                    PresentStudents = 0,
//                    AbsentStudents = 0,
//                    AttendancePercentage = 0,
//                    ClassId = classId,
//                    DivisionId = divisionId
//                };
//            }

//            // Step 3: Prepare the result to include attendance for each class/division
//            var totalPresentStudents = 0;
//            var totalAbsentStudents = 0;

//            // Loop through each class and division to calculate attendance
//            var classesAndDivisions = totalStudents
//                .GroupBy(s => new { s.ClassId, s.DivisionId })
//                .Select(g => new { g.Key.ClassId, g.Key.DivisionId })
//                .ToList();

//            foreach (var classDivision in classesAndDivisions)
//            {
//                // Filter students for the current class and division
//                var classDivisionStudents = totalStudents
//                    .Where(s => s.ClassId == classDivision.ClassId && s.DivisionId == classDivision.DivisionId)
//                    .ToList();

//                var classTotalStudents = classDivisionStudents.Count;

//                // Get the attendance logs for the current class and division
//                var currentClassDivisionLogs = attendanceLogs
//                    .Where(al => al.ClassId == classDivision.ClassId && al.DivisionId == classDivision.DivisionId)
//                    .ToList();

//                if (currentClassDivisionLogs.Any())
//                {
//                    // Get attendance records for the current class/division
//                    var attendanceRecords = await _context.attendances
//                        .Where(a => a.schoolId == schoolId &&
//                                    a.academicyearId == academicYearId &&
//                                    a.Attendancedate == today &&
//                                    a.classid == classDivision.ClassId &&
//                                    a.divisionid == classDivision.DivisionId)
//                        .ToListAsync();

//                    var absentStudentsCount = attendanceRecords.Count(a => !a.AttendanceStatus);
//                    var presentStudentsCount = classTotalStudents - absentStudentsCount;

//                    totalPresentStudents += presentStudentsCount;
//                    totalAbsentStudents += absentStudentsCount;
//                }
//            }

//            var attendancePercentage = totalStudentsCount > 0
//                ? (double)totalPresentStudents / totalStudentsCount * 100
//                : 0;

//            return new AttendanceSummaryDTO
//            {
//                TotalStudents = totalStudentsCount,
//                PresentStudents = totalPresentStudents,
//                AbsentStudents = totalAbsentStudents,
//                AttendancePercentage = Math.Round(attendancePercentage, 2),
//                ClassId = classId,
//                DivisionId = divisionId
//            };
//        }
//        public async Task<StudentAttendanceMonthlyDTO> GetStudentAttendanceMonthlycountAsync(int studentId, int year, int month)
//        {
//            // Get start and end dates of the month
//            var startDate = new DateTime(year, month, 1);
//            var endDate = startDate.AddMonths(1).AddDays(-1);

//            // Step 1: Get the student's class, division, school, and academic year
//            var student = await _context.Students
//                .FirstOrDefaultAsync(s => s.StudentId == studentId && !s.IsDeleted);

//            if (student == null)
//            {
//                throw new Exception("Student not found.");
//            }

//            var classId = student.ClassId;
//            var divisionId = student.DivisionId;
//            var schoolId = student.SchoolId;
//            var academicYearId = student.AcademicYearId;

//            // Step 2: Get total days attendance was marked for the class/division
//            var attendanceMarkedDays = await _context.Attendancelogs
//                .Where(al => al.schoolId == schoolId &&
//                             al.academicyearId == academicYearId &&
//                             al.ClassId == classId &&
//                             al.DivisionId == divisionId &&
//                             al.Attendancedate >= DateOnly.FromDateTime(startDate) &&
//                             al.Attendancedate <= DateOnly.FromDateTime(endDate) &&
//                             al.IsAttendanceMarked)
//                .Select(al => al.Attendancedate)
//                .ToListAsync();

//            var totalDaysMarked = attendanceMarkedDays.Count;

//            if (totalDaysMarked == 0)
//            {
//                // No attendance was marked for this student in the given month
//                return new StudentAttendanceMonthlyDTO
//                {
//                    StudentId = studentId,
//                    Year = year,
//                    Month = month,
//                    PresentCount = 0,
//                    AbsentCount = 0
//                };
//            }

//            // Step 3: Get the student's absent days from the Attendance table
//            var absentDays = await _context.attendances
//                .Where(a => a.studentid == studentId &&
//                            a.Attendancedate >= DateOnly.FromDateTime(startDate) &&
//                            a.Attendancedate <= DateOnly.FromDateTime(endDate))
//                .Select(a => a.Attendancedate)
//                .ToListAsync();

//            var absentCount = absentDays.Count;

//            // Calculate the present count
//            var presentCount = totalDaysMarked - absentCount;

//            // Step 4: Return the attendance summary
//            return new StudentAttendanceMonthlyDTO
//            {
//                StudentId = studentId,
//                Year = year,
//                Month = month,
//                PresentCount = presentCount,
//                AbsentCount = absentCount
//            };
//        }


//        //======================================================================================================= Mobile API ===================================================================================================================================================================
//        public async Task<List<WeeklyAttendanceRecordDto>> MGetStudentAttendancesByWeeklyAsync(
//                        int studentId, int academicyearId, int schoolId, DateOnly startDate, DateOnly endDate)
//        {
//            // Debugging: Log input parameters
//            var startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
//            var endDateTime = endDate.ToDateTime(TimeOnly.MinValue);

//            // Step 1: Fetch attendance logs
//            var markedDates = await _context.Attendancelogs
//                                .Where(log => log.academicyearId == academicyearId && log.schoolId == schoolId &&
//                                            log.Attendancedate >= startDate && log.Attendancedate <= endDate)
//                                .ToListAsync();

//            // Step 2: Fetch absences
//            var absents = await _context.attendances
//                .Where(a => a.studentid == studentId &&
//                            a.Attendancedate >= startDate &&
//                            a.Attendancedate <= endDate)
//                .Select(a => a.Attendancedate)
//                .ToListAsync();

//            // Step 3: Combine results
//            var weeklyAttendance = markedDates.Select(date => new WeeklyAttendanceRecordDto
//            {
//                AttendanceDate = date.Attendancedate,
//                Week = date.Attendancedate.DayOfWeek.ToString(),
//                // Time = date.Attendancedate.ToString("hh:mm tt"), 
//                Status = absents.Contains(date.Attendancedate) ? "Absent" : "Present",
//                // Progress = absents.Contains(date.Attendancedate) ? 0 : 50 // Assuming 50% progress for present and 0% for absent
//            }).OrderBy(w => w.AttendanceDate).ToList();

//            return weeklyAttendance;
//        }

//        public async Task<List<WeeklyAttendanceRecordDto>> MGetStudentAttendancesByMonthlyAsync(int studentId, int academicyearId, int schoolId, string month, string year)
//        {


//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.academicyearId == academicyearId && log.schoolId == schoolId &&
//                              log.Attendancedate.Month.ToString() == month && log.Attendancedate.Year.ToString() == year)
//                .ToListAsync();

//            var absents = await _context.attendances
//                                        .Where(a => a.studentid == studentId && a.Attendancedate.Month.ToString() == month && a.Attendancedate.Year.ToString() == year)
//                                        .Select(a => a.Attendancedate)
//                                        .ToListAsync();

//            var weeklyAttendance = attendanceLogs.Select(date => new WeeklyAttendanceRecordDto
//            {
//                AttendanceDate = date.Attendancedate,
//                Week = date.Attendancedate.DayOfWeek.ToString(),
//                Status = absents.Contains(date.Attendancedate) ? "Absent" : "Present",

//            }).OrderBy(w => w.AttendanceDate).ToList();

//            return weeklyAttendance;

//        }

//        public async Task<(List<DateOnly> Dates, List<Attendance> Attendances, List<Attendancelog> AttendanceLogs)> GetAttendanceByDateRangeAsync(int studentId, int academicyearId, int schoolId, DateOnly startDate, DateOnly endDate)
//        {
//            // Validate date range
//            if (startDate > endDate)
//            {
//                throw new ArgumentException("Start date must be less than or equal to end date.");
//            }

//            // Fetch attendance logs for the specified date range
//            var attendanceLogs = await _context.Attendancelogs
//                .Where(log => log.academicyearId == academicyearId && log.schoolId == schoolId &&
//                              log.Attendancedate >= startDate && log.Attendancedate <= endDate)
//                .ToListAsync();

//            // Fetch attendance records for the student within the specified date range
//            var attendances = await _context.attendances
//                .Where(a => a.schoolId == schoolId && a.academicyearId == academicyearId && a.studentid == studentId &&
//                            a.Attendancedate >= startDate && a.Attendancedate <= endDate)
//                .ToListAsync();

//            // Generate the list of dates within the range
//            var datesInRange = Enumerable.Range(0, (endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).Days + 1)
//                .Select(offset => startDate.AddDays(offset))
//                .ToList();

//            return (datesInRange, attendances, attendanceLogs);
//        }

//    }
//}

