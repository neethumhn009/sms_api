namespace SMSystem.Entity.Models;

/// <summary>
/// A model class for TimeTableMasterSubjectSplit.
/// </summary>
public class TimeTableMasterSubjectSplit: ModelBase
{
    /// <summary>
    /// The primary key of the entity.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Represents the identifier of the stream associated with the subject combination.
    /// </summary>
    public int? StreamId { get; set; }

    /// <summary>
    /// Represents the stream associated with the subject combination in the timetable master.
    /// </summary>
    public StreamSchool? Stream { get; set; }
    
    /// <summary>
    /// A foreign key to the AcademicsStage entity.
    /// </summary>
    public int AcademicStageId { get; set; }
    
    /// <summary>
    /// A navigation property to the AcademicsStage entity.
    /// </summary>
    public AcademicsStage AcademicsStage { get; set; }
    
    /// <summary>
    /// A foreign key to the Class entity.
    /// </summary>
    public int ClassId { get; set; }
    
    /// <summary>
    /// A navigation property to the Class entity.
    /// </summary>
    public Class Class { get; set; }
    
    /// <summary>
    /// A foreign key to the School entity.
    /// </summary>
    public int SchoolId { get; set; }
    
    /// <summary>
    /// A navigation property to the School entity.
    /// </summary>
    public School School { get; set; }
    
    /// <summary>
    /// A foreign key to the Subject entity for Subject 1.
    /// </summary>
    public int Subject1Id { get; set; }
    
    /// <summary>
    /// A navigation property to the Subject entity for Subject 1.
    /// </summary>
    public Subject Subject1 { get; set; }
    
    /// <summary>
    /// A foreign key to the Subject entity for Subject 2.
    /// </summary>
    public int Subject2Id { get; set; }
    
    /// <summary>
    /// A navigation property to the Subject entity for Subject 2.
    /// </summary>
    public Subject Subject2 { get; set; }
    
    /// <summary>
    /// A foreign key to the Subject entity for Subject 3.
    /// </summary>
    public int? Subject3Id { get; set; }
    
    /// <summary>
    /// A navigation property to the Subject entity for Subject 3.
    /// </summary>
    public Subject? Subject3 { get; set; }

    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; }
}
