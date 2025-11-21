using System;
using System.Collections.Generic;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    /// <summary>
    /// Simplified DTO for student attendance details response - basic format only
    /// </summary>
    public class StudentAttendanceDetailsSimpleResponseDto
    {
        /// <summary>
        /// Academic year information
        /// </summary>
        public string academicyearname { get; set; } = string.Empty;

        /// <summary>
        /// Student identifier
        /// </summary>
        public int studentId { get; set; }

        /// <summary>
        /// Student roll number
        /// </summary>
        public int? rollNo { get; set; }

        /// <summary>
        /// Student name
        /// </summary>
        public string name { get; set; } = string.Empty;

        /// <summary>
        /// Student gender (0 = Male, 1 = Female, etc.)
        /// </summary>
        public int gender { get; set; }

        /// <summary>
        /// List of daily attendance records - simplified format
        /// </summary>
        public List<SimpleAttendanceDetailsDto> attendanceDetails { get; set; } = new List<SimpleAttendanceDetailsDto>();
    }

    /// <summary>
    /// Simplified DTO for individual day attendance - basic format only
    /// </summary>
    public class SimpleAttendanceDetailsDto
    {
        /// <summary>
        /// Date of attendance
        /// </summary>
        public DateOnly date { get; set; }

        /// <summary>
        /// Attendance status (Present, Absent, Holiday, NotMarked, NA)
        /// </summary>
        public string status { get; set; } = string.Empty;
    }
}