using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models;

public class WeeklyPlanner : BaseTimeEntry
{
    [Key]
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public required string Topic { get; set; }
    
    [ForeignKey("Subject")]
    public int SubjectId { get; set; }

    [ForeignKey("Class")]
    public int ClassId { get; set; }

    [ForeignKey("Division")]
    public int DivisionId { get; set; }

    [ForeignKey("Teacher")]
    public required string TeacherId { get; set; }

    public Subject? Subject { get; set; }
    public Class? Class { get; set; }
    public Division? Division { get; set; }
    public Teacher? Tecaher { get; set; }


}
