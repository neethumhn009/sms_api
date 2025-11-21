using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.WeeklyPlannerDTO;

public record class UpdateWeeklyPlanDto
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
