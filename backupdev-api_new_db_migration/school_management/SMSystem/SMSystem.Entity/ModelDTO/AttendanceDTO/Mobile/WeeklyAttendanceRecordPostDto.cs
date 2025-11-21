using System;

namespace SMSystem.Entity.ModelDTO.AttendanceDTO.Mobile;

public record class WeeklyAttendanceRecordPostDto
{
    public int studentId { get; set; }
    public int academicyearId { get; set; }
    public DateOnly startDate { get; set; }
    public DateOnly EndDate { get; set; }
}
