using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableRequestDto
{
    [Required]
    [IntegerValidator(MinValue = 1)]
    public int ClassId { get; set; }

    [Required]
    [IntegerValidator(MinValue = 1)]
    public int DivisionId { get; set; }

    [Required] public required List<string> TeacherIds { get; set; }
    [Required] required public List<int> SubjectIds { get; set; }
    [Required] required public List<string> Days { get; set; }
    [Required] public TimeSpan StartTime { get; set; }
    [Required] public TimeSpan EndTime { get; set; }
    [Required] public int SessionDuration { get; set; }
    public List<BreakIntervals>? Breaks { get; set; }
    [Required] public int TotalSessions { get; set; }
}