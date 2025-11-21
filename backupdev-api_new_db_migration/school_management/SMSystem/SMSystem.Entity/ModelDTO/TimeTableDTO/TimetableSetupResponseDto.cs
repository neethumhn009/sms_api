namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

/// <summary>
/// Response DTO for timetable setup configuration
/// </summary>
public class TimetableSetupResponseDto
{
    public int Id { get; set; }
    public int SchoolId { get; set; }
    public int AcademicYearId { get; set; }
    public int? AcademicStageId { get; set; }
    public GeneralSettingsDto? GeneralSettings { get; set; }
    public TimetableConfigDto? TimetableConfig { get; set; }
    public List<BreakSetupDto>? Breaks { get; set; }
    public ConstraintsDto? Constraints { get; set; }
    public ValidationRulesDto? ValidationRules { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
