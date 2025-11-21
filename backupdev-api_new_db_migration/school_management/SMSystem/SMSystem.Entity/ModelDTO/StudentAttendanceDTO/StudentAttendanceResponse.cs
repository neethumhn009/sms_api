

using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentAttendanceDTO
{
    public class StudentAttendanceResponse
    {

        public int StudentId { get; set; }
        public string? StudentAdmission { get; set; }
        public int RollNo { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public int ClassId { get; set; }
        public required string ClassName { get; set; }
        public int DivisionId { get; set; }
        public required string DivisionName { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public StudentSwipeData? StudentSwipeData { get; set; }
        /// <summary>
        /// Indicates if the date is a holiday
        /// </summary>
        public bool IsHoliday { get; set; } = false;

    }

    public class StudentSwipeData
    {
        public int Id { get; set; }
        public SwipeType SwipeType { get; set; }
        // public AttendanceStatus AttendanceStatus { get; set; }
        public DateTime SwipeTime { get; set; }
        public AtteandanceType AtteandanceType { get; set; }
        public string? Reason { get; set; }


    }
}