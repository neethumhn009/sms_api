namespace SMSystem.Entity.Models;

public class TimetableMaster: ModelBase
{
    public long Id { get; set; }

    public int ClassId { get; set; }
    public Class Class { get; set; }

    public int DivisionId { get; set; }
    public Division Division { get; set; }

    public int TimetableId { get; set; }
    public Timetable Timetable { get; set; }

    public int DayOfWeek { get; set; }
    public int WeekOfYear { get; set; }
    public DateOnly Date { get; set; }

    public int? Period1SubjectId { get; set; }
    public string? Period1TeacherId { get; set; }

    public int? Period2SubjectId { get; set; }
    public string? Period2TeacherId { get; set; }

    public int? Period3SubjectId { get; set; }
    public string? Period3TeacherId { get; set; }

    public int? Period4SubjectId { get; set; }
    public string? Period4TeacherId { get; set; }

    public int? Period5SubjectId { get; set; }
    public string? Period5TeacherId { get; set; }

    public int? Period6SubjectId { get; set; }
    public string? Period6TeacherId { get; set; }

    public int? Period7SubjectId { get; set; }
    public string? Period7TeacherId { get; set; }

    public int? Period8SubjectId { get; set; }
    public string? Period8TeacherId { get; set; }

    public int? Period9SubjectId { get; set; }
    public string? Period9TeacherId { get; set; }

    public int? Period10SubjectId { get; set; }
    public string? Period10TeacherId { get; set; }
}