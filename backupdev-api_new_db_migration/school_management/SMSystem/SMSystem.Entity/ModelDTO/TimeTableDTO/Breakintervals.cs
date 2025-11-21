namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public record BreakIntervals
{
    public string Title { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
};