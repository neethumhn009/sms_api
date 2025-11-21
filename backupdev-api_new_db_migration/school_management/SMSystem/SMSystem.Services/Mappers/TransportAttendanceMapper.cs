using SMSystem.Entity.ModelDTO.TransportAttendanceDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class TransportAttendanceMapper
    {
        public static GetTransportAttendanceDTO ToGetattendanceDTO(this TransportAttendance attDTO)
        {
            return new GetTransportAttendanceDTO
            {
                attendanceId = attDTO.AttendanceId,
                Attendancedate = attDTO.Attendancedate,
                AttendanceStatus = attDTO.Attendance,
                studentid = attDTO.studentid,
                classid = attDTO.classid,
                divisionid = attDTO.divisionid,
                BusId = attDTO.BusId,
                studentName = attDTO.students != null
                          ? $"{attDTO.students.FirstName} {(string.IsNullOrWhiteSpace(attDTO.students.MiddelName) ? "" : attDTO.students.MiddelName + " ")}{attDTO.students.LastName}"
                          : null,

                className = attDTO.Classes != null ? attDTO.Classes.Name : null,
                divisionName = attDTO.Divisions != null ? attDTO.Divisions.Name : null,
                RollNo = attDTO.students != null ? attDTO.students.RollNo : 0,
                RouteName = attDTO.BusRoutes != null ? attDTO.BusRoutes.RouteName : null,
                LocationName = attDTO.PickupPoint != null ? attDTO.PickupPoint.BoardingPointName : null,
            };
        }
        public static TransportAttendance ToCreateattendanceDTO(this CreateTransportAttendanceDTO attendance)
        {
            return new TransportAttendance
            {
                Attendancedate = attendance.Attendancedate,
                Attendance = attendance.AttendanceStatus,
                studentid = attendance.studentid,
                classid = attendance.classid,
                divisionid = attendance.divisionid,
                BusId = attendance.BusId,
                RouteId = attendance.RouteId,
                PickupId = attendance.PickupId,
            };
        }
    }
}
