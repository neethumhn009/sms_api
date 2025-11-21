namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableEntryDto
{
    public string Title { get; set; }
    public int? SubjectId { get; set; }
    public string? SubjectName { get; set; }
    public string? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}