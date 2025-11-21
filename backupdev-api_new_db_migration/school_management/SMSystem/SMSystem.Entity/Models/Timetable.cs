using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models;

public enum TimeTableTypes
{
    Manual = 1,
    Automatic = 2,
}

public enum TimetableStatus
{
    Draft = 1,
    Published = 2,
}

public class  Timetable : BaseTimeEntry
{
    [Key] public int Id { get; set; }
    // [ForeignKey("Class")] public int ClassId { get; set; }
    // public Class? Class { get; set; }
    //
    // [ForeignKey("Division")] public int DivisionId { get; set; }
    // public Division? Division { get; set; }

    [ForeignKey("AcademicYear")]
    public int AcademicYearId { get; set; }
    public AcademicYear? AcademicYear { get; set; }

    public int AcademicStageId { get; set; }
    public AcademicsStage? AcademicStage { get; set; }

    public int SchoolId { get; set; }
    public School School { get; set; }

    public List<TimetableGene> Genes { get; set; } = new List<TimetableGene>();

    public List<TimetableMaster> TimetableMasters { get; set; }

    [DefaultValue(1)]
    public TimeTableTypes TimeTableType { get; set; }

    [StringLength(100)]
    public string Version { get; set; }

    public TimetableStatus Status { get; set; }

    /// <summary>
    /// Configuration or the input parameters used to generate the timetable stored as a JSON string.
    /// </summary>
    public string Configuration { get; set; }
}
public enum DaysOfWeek
{
    Monday = 1,
    Tuesday = 2,
    Wednesday = 3,
    Thursday = 4,
    Friday = 5,
    Saturday = 6,
    Sunday = 7
}
public class TimetableSlot
{
    public int Id { get; set; }
    public DaysOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public DateOnly Date { get; set; }
    public int TimetableId { get; set; }
    public Timetable Timetable { get; set; }
    public int WeekOfYear { get; set; }
    public int ClassId { get; set; }
    public Class Class { get; set; }
    public int DivisionId { get; set; }
    public Division Division { get; set; }
}