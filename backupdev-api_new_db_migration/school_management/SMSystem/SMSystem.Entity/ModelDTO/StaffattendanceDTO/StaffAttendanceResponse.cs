using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StaffAttendanceDTO
{
    public class StaffAttendanceResponse
    {
        public required string UserId { get; set; }
        public string? EmployeeId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public required string AttendanceStatus { get; set; }
        public StaffSwipeData? InSwipeData { get; set; } // taking first swipe as InSwipeData
        public StaffSwipeData? OutSwipeData { get; set; } // taking last swipe as OutSwipeData

    }

    public class StaffSwipeData
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public DateTime SwipeTime { get; set; }
        public SwipeType SwipeType { get; set; }
        public required AttendanceStatus Status { get; set; }
        public AtteandanceType AtteandanceType { get; set; }
        public string? Reason { get; set; }
    }
}
