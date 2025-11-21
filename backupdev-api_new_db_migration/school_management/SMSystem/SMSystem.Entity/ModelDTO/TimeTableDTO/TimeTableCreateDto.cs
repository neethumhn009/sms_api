using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimeTableCreateDto
{
    public int ConfigurationId { get; set; }
    public int ClassId { get; set; }
    public int DivisionId { get; set; }
    public int AcademicYearId { get; set; }
    public List<TimeTableSlotsCreateDto> Slots { get; set; }
}

public class TimeTableSlotsCreateDto
{
    public int? SubjectId { get; set; }
    public string? TeacherId { get; set; }
    /// <summary>
    /// The day of the week for the timetable slot starting at 1. Example: 1 = Monday, 2 = Tuesday, etc.
    /// </summary>
    public DaysOfWeek DayOfWeek { get; set; }
    /// <summary>
    /// The period number (e.g., 1 for Period 1, 2 for Period 2, etc.)
    /// </summary>
    public int PeriodNumber { get; set; }
}