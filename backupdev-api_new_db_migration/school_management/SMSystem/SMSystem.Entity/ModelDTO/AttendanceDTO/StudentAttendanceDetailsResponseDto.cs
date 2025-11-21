using System;
using System.Collections.Generic;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO
{
    /// <summary>
    /// DTO for student attendance details response containing student info and attendance records
    /// </summary>
    public class StudentAttendanceDetailsResponseDto
    {
        /// <summary>
        /// Student identifier
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// Student roll number
        /// </summary>
        public int? RollNo { get; set; }

        /// <summary>
        /// Full name of the student
        /// </summary>
        public string StudentName { get; set; } = string.Empty;

        /// <summary>
        /// Student admission number with prefix
        /// </summary>
        public string AdmissionNumber { get; set; } = string.Empty;

        /// <summary>
        /// Academic year information
        /// </summary>
        public string AcademicYear { get; set; } = string.Empty;

        /// <summary>
        /// Class name
        /// </summary>
        public string ClassName { get; set; } = string.Empty;

        /// <summary>
        /// Division/Section name
        /// </summary>
        public string DivisionName { get; set; } = string.Empty;

        /// <summary>
        /// Date range start for the attendance details
        /// </summary>
        public DateOnly StartDate { get; set; }

        /// <summary>
        /// Date range end for the attendance details
        /// </summary>
        public DateOnly EndDate { get; set; }

        /// <summary>
        /// Total number of days in the date range
        /// </summary>
        public int TotalDays { get; set; }

        /// <summary>
        /// Number of days the student was present
        /// </summary>
        public int PresentDays { get; set; }

        /// <summary>
        /// Number of days the student was absent
        /// </summary>
        public int AbsentDays { get; set; }

        /// <summary>
        /// Number of holidays in the date range
        /// </summary>
        public int HolidayDays { get; set; }

        /// <summary>
        /// Number of days not marked (future dates)
        /// </summary>
        public int NotMarkedDays { get; set; }

        /// <summary>
        /// Number of days marked as NA (before admission)
        /// </summary>
        public int NotApplicableDays { get; set; }

        /// <summary>
        /// Attendance percentage (Present days / (Total days - Holidays - NA days) * 100)
        /// </summary>
        public decimal AttendancePercentage { get; set; }

        /// <summary>
        /// List of daily attendance records
        /// </summary>
        public List<DailyAttendanceDetailsDto> AttendanceRecords { get; set; } = new List<DailyAttendanceDetailsDto>();
    }

    /// <summary>
    /// DTO for individual day attendance details
    /// </summary>
    public class DailyAttendanceDetailsDto
    {
        /// <summary>
        /// Date of attendance
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Day of the week (Monday, Tuesday, etc.)
        /// </summary>
        public string DayOfWeek { get; set; } = string.Empty;

        /// <summary>
        /// Attendance status (Present, Absent, Holiday, NotMarked, NA)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Indicates if this date is a holiday
        /// </summary>
        public bool IsHoliday { get; set; }

        /// <summary>
        /// Indicates if this date is a weekend
        /// </summary>
        public bool IsWeekend { get; set; }

        /// <summary>
        /// Swipe time if attendance record exists
        /// </summary>
        public DateTime? SwipeTime { get; set; }

        /// <summary>
        /// Type of attendance entry (Manual, RFID, etc.)
        /// </summary>
        public string AttendanceType { get; set; } = string.Empty;

        /// <summary>
        /// Reason for absence or manual entry
        /// </summary>
        public string? Reason { get; set; }

        /// <summary>
        /// Holiday name if applicable
        /// </summary>
        public string? HolidayName { get; set; }
    }
}