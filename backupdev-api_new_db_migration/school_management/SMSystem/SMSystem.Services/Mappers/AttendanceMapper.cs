using Microsoft.CodeAnalysis.CSharp.Syntax;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Mappers
{
    public static class AttendanceMapper
    {
        //public static GetattendanceDTO ToGetattendanceDTO(this Attendance attDTO)
        //{
        //    return new GetattendanceDTO
        //    {   schoolId=attDTO.schoolId,
        //        academicyearId = attDTO.academicyearId,
        //        attendanceId = attDTO.attendanceId,
        //        Attendancedate = attDTO.Attendancedate,
        //        AttendanceStatus = attDTO.AttendanceStatus,
        //        studentid = attDTO.studentid,
        //        classid=attDTO.classid,
        //        divisionid=attDTO.divisionid,
        //        studentName = attDTO.students != null
        //                  ? $"{attDTO.students.FirstName} {(string.IsNullOrWhiteSpace(attDTO.students.MiddelName) ? "" : attDTO.students.MiddelName + " ")}{attDTO.students.LastName}"
        //                  : null,

        //        className = attDTO.Classes != null ? attDTO.Classes.Name : null,
        //        divisionName = attDTO.Divisions != null ? attDTO.Divisions.Name : null,
        //        RollNo=attDTO.students !=null ? attDTO.students.RollNo : 0,
        //    };
        //}
        //public static Attendance ToCreateattendanceDTO(this CreateattendanceDTO attendance)
        //{
        //    return new Attendance
        //    {  academicyearId=attendance.academicyearId,
        //       schoolId=attendance.schoolId,
        //        Attendancedate = attendance.Attendancedate,
        //        AttendanceStatus = attendance.AttendanceStatus,
        //        studentid = attendance.studentid,
        //        classid = attendance.classid,
        //        divisionid = attendance.divisionid,
        //    };
        //}
        //public static Attendance ToUpdateattendanceDTO(this UpdateattendanceDTO attendanceup)
        //{
        //    return new Attendance
        //    {
        //        //academicyearId= attendanceup.academicyearId,
        //        //schoolId=attendanceup.schoolId,

        //        AttendanceStatus = attendanceup.AttendanceStatus,
                
        //    };
        //}
        //public static AttendanceDTO ToAttendanceDTO(IEnumerable<Attendance> attendances)
        //{
        //    var groupedAttendances = attendances
        //        .GroupBy(a => new {a.academicyearId,a.schoolId, a.classid, a.divisionid, a.Attendancedate })
        //        .Select(g => new AttendanceDTO
        //        {
        //            classid = g.Key.classid,
        //            divisionid = g.Key.divisionid,
        //            academicyearId = g.Key.academicyearId,

        //            Attendancedate = g.Key.Attendancedate,
        //            studentData = g.Select(a => new StudentAttendanceDTO
        //            {
        //                studentid = a.studentid,
        //                AttendanceStatus = a.AttendanceStatus

        //            }).ToList()
        //        }).ToList();

        //    return groupedAttendances.FirstOrDefault();
        //}
    }
}
