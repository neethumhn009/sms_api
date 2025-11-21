using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models;

public record class TimetableGene
{
    public int TimetableGeneId { get; set; }
    public string Title { get; set; }
    public int ClassId { get; set; }
    public int DivisionId { get; set; }
    public string? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int? SubjectId { get; set; }
    public string? SubjectName { get; set; }
    public string Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    [ForeignKey("Timetable")] 
    public int TimetableId { get; set; }
    public Timetable Timetable { get; set; }
}