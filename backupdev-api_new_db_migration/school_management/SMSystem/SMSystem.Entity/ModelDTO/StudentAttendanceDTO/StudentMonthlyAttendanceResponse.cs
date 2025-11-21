namespace SMSystem.Entity.ModelDTO.StudentAttendanceDTO
{
    public class StudentMonthlyAttendanceResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int? RollNo { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? AdmissionNumber { get; set; }

        /// <summary>
        /// Complete list of attendance for all days in the month
        /// </summary>
        public List<StudentDayAttendanceStatus> MonthlyAttendance { get; set; } = new List<StudentDayAttendanceStatus>();
    }

    public class StudentDayAttendanceStatus
    {
        /// <summary>
        /// Attendance status: Present, Absent, Holiday
        /// </summary>
        public string? Status { get; set; }
        
        /// <summary>
        /// Date of attendance
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// Indicates if the date is a holiday
        /// </summary>
        public bool IsHoliday { get; set; }
    }
}