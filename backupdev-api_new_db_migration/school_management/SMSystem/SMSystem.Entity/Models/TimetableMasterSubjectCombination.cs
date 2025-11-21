namespace SMSystem.Entity.Models;

/// <summary>
/// A model class for TimetableMasterSubjectCombination.
/// </summary>
public class TimetableMasterSubjectCombination: ModelBase
{
    public int Id { get; set; }

    public int Subject1Id { get; set; }
    public Subject Subject1 { get; set; }

    public int Subject2Id { get; set; }
    public Subject Subject2 { get; set; }

    public int AcademicsStageId { get; set; }
    public AcademicsStage AcademicsStage { get; set; }

    public int SchoolId { get; set; }
    public School School { get; set; }
    
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; }
    public virtual List<TimeTableMasterSubjectCombinationClass> Classes { get; set; } 
}
