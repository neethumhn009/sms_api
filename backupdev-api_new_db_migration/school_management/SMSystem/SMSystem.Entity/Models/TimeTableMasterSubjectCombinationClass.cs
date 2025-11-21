namespace SMSystem.Entity.Models;

/// <summary>
/// A model class for TimeTableMasterSubjectCombinationClass.
/// </summary>
public class TimeTableMasterSubjectCombinationClass: ModelBase
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public Class Class { get; set; }
    public int? DivisionId { get; set; }
    public Division? Division { get; set; }
    public int TimeTableMasterSubjectCombinationId { get; set; }
    public TimetableMasterSubjectCombination TimetableMasterSubjectCombination { get; set; }
}
