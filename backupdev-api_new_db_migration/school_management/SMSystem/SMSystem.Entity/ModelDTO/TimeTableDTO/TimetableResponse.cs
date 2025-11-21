namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public Dictionary<string, List<TimetableEntryDto>> Timetable { get; set; }
}

