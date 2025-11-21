using System;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentAttendanceDTO
{
    public class CreateStudentAttendanceRequest
    {
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public required string Reason { get; set; }
    }
}