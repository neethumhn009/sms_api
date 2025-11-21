//using SMSystem.Entity.ModelDTO.AttendanceDTO;
//using SMSystem.Entity.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SMSystem.Services.Mappers
//{
//    public static class studentattendancesummaryMapper
//    {
//        public static studentattendancesummarydto ToStudentAttendanceSummaryDTO(
//    Student student,
//    AcademicYear academicyear,
//    List<Attendance> attendances,
//    List<Attendancelog> attendanceLogs,
//    List<DateOnly> attendanceDates)
//        {
//            // Group attendances by date
//            var groupedAttendances = attendances
//                .GroupBy(a => a.Attendancedate)
//                .ToDictionary(g => g.Key, g => g.ToList());

//            // Create DTOs for each date in the range
//            var attendanceDetails = attendanceDates.Select(date =>
//            {
//                // Get logs for this date
//                var logsForDate = attendanceLogs.Where(log => log.Attendancedate == date).ToList();

//                // Check if attendance was marked for the student's class/division
//                bool isAttendanceMarkedForStudentClass = logsForDate.Any(log =>
//                    log.ClassId == student.ClassId &&
//                    log.DivisionId == student.DivisionId &&
//                    log.IsAttendanceMarked);

//                if (isAttendanceMarkedForStudentClass)
//                {
//                    // Check if student was absent on this date
//                    var isStudentAbsent = groupedAttendances.TryGetValue(date, out var attendanceForDate) &&
//                                          attendanceForDate.Any(a =>
//                                              a.studentid == student.StudentId &&
//                                              a.academicyearId == academicyear.AcademicYearId);

//                    string attendanceStatus = isStudentAbsent ? "Absent" : "Present";

//                    return new AttendanceDetailsDTO
//                    {
//                        Date = date.ToString("yyyy-MM-dd"),
//                        Status = attendanceStatus
//                    };
//                }
//                else
//                {
//                    // Attendance was not marked for this student's class/division
//                    return new AttendanceDetailsDTO
//                    {
//                        Date = date.ToString("yyyy-MM-dd"),
//                        Status = "Not Marked"
//                    };
//                }
//            }).ToList();

//            // Return the final DTO containing student info and attendance details
//            return new studentattendancesummarydto
//            {
//                academicyearname = $"{academicyear.StartDate.Year}-{academicyear.EndDate.Year}",
//                StudentId = student.StudentId.ToString(),
//                RollNo = student.RollNo.ToString(),
//                Name = $"{student.FirstName} {student.LastName}",
//                Gender = student.Gender.ToString(),
//                AttendanceDetails = attendanceDetails
//            };
//        }

//    }
//}
