using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace SMSystem.Entity.ModelDTO.WeeklyPlannerDTO;

public record class CreateWeeklyPlanDto
{
    [Required]
    public DateOnly Date { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    [Required]
    public required string Topic { get; set; }
    [Required]
    public int SubjectId { get; set; }
    [Required]
    public int ClassId { get; set; }
    [Required]
    public int DivisionId { get; set; }
}
