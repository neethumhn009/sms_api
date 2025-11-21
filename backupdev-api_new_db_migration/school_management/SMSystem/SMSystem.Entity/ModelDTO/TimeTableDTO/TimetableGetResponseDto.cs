namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableGetResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public TimetableDto Timetable { get; set; }
}

public class TimetableDto
{
    public TimetableDayDto Monday { get; set; } = new TimetableDayDto();
    public TimetableDayDto Tuesday { get; set; } = new TimetableDayDto();
    public TimetableDayDto Wednesday { get; set; } = new TimetableDayDto();
    public TimetableDayDto Thursday { get; set; } = new TimetableDayDto();
    public TimetableDayDto Friday { get; set; } = new TimetableDayDto();
}