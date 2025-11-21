namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableDayDto
{
    public List<TimetableEntryDto> Sessions { get; set; } = new List<TimetableEntryDto>();
}