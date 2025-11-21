using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class PreviousattendanceMapper
    {
        //public static ClassAttendanceDTO ToClassAttendanceDTO(string className, List<Attendance> attendances, List<Student> allStudents)
        //{
        //    var groupedAttendances = attendances
        //        .GroupBy(a => a.Attendancedate)
        //        .ToDictionary(g => g.Key, g => g.ToList());

        //    // Get all dates for the last 7 days
        //    var dates = Enumerable.Range(1, 7)
        //        .Select(offset => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-offset))
        //        .OrderBy(d => d)
        //        .ToList();

        //    var groupedAttendanceDTOs = dates.Select(date => new AttendanceDateDTO
        //    {
        //        Date = date.ToString("yyyy-MM-dd"),
        //        Students = allStudents.Select(student => new PreviousstudentattendanceDTO
        //        {
        //            Id = student.StudentId.ToString(),
        //            RollNo = student.RollNo.ToString(),
        //            Name = $"{student.FirstName} {student.LastName}",
        //            Gender = student.Gender.ToString(),
        //            Status = groupedAttendances.TryGetValue(date, out var attendanceForDate) &&
        //                     attendanceForDate.Any(a => a.students.StudentId == student.StudentId)
        //                ? "Absent"
        //                : "Present"
        //        }).ToList()
        //    }).ToList();

        //    return new ClassAttendanceDTO
        //    {
        //        Class = className,
        //        Attendance = groupedAttendanceDTOs
        //    };
        //}

        ////public static ClassAttendanceDTO ToClassAttendanceDTO(string? className, string? divisionName,string academicyearName, List<Attendance> attendances, List<Student> allStudents, List<Attendancelog> attendanceLogs, List<DateOnly> attendanceDates)
        ////{
        ////    // Group attendances by date
        ////    var groupedAttendances = attendances
        ////        .GroupBy(a => a.Attendancedate)
        ////        .ToDictionary(g => g.Key, g => g.ToList());

        ////    // Get only the dates where attendance was marked
        ////    var markedDates = attendanceLogs
        ////        .Where(log => log.IsAttendanceMarked)
        ////        .Select(log => log.Attendancedate)
        ////        .OrderBy(d => d)
        ////        .ToList();

        ////    // Create DTOs for the marked dates and unmarked dates
        ////    var groupedAttendanceDTOs = attendanceDates.Select(date =>
        ////    {
        ////        if (markedDates.Contains(date))
        ////        {
        ////            return new AttendanceDateDTO
        ////            {
        ////                Date = date.ToString("yyyy-MM-dd"),
        ////                Students = allStudents.Select(student => new PreviousstudentattendanceDTO
        ////                {
        ////                    Id = student.StudentId.ToString(),
        ////                    RollNo = student.RollNo.ToString(),
        ////                    Name = $"{student.FirstName} {student.LastName}",
        ////                    Gender = student.Gender.ToString(),
        ////                    Status = groupedAttendances.TryGetValue(date, out var attendanceForDate) &&
        ////                             attendanceForDate.Any(a => a.studentid == student.StudentId)
        ////                        ? "Absent" // If the student is found in the attendance records, they are marked as "Absent"
        ////                        : "Present" // If there is no record, the student is marked as "Present"
        ////                }).ToList()
        ////            };
        ////        }
        ////        else
        ////        {
        ////            return new AttendanceDateDTO
        ////            {
        ////                Date = date.ToString("yyyy-MM-dd")
        ////                // No Students list, just the date
        ////            };
        ////        }
        ////    }).ToList();

        ////    return new ClassAttendanceDTO
        ////    {
        ////        Class = className ?? "Unknown Class",
        ////        Division = divisionName ?? "Unknown Division",
        ////        academicyearName= academicyearName,
        ////        Attendance = groupedAttendanceDTOs
        ////    };
        ////}

    }
}
