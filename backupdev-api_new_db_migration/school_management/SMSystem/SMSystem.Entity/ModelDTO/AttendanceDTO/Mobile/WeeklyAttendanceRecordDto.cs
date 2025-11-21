namespace SMSystem.Entity.ModelDTO.AttendanceDTO.Mobile;

public record class WeeklyAttendanceRecordDto
{
    public DateOnly AttendanceDate { get; set; }
    public string? Week {get;set;}
    // public string? Time { get; set; }
    // public int Progress { get; set; }
    public string? Status { get; set; }
}
public enum AttendanceStatus
{
    Present,
    Absent
}
