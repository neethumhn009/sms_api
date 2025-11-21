using SMSystem.Entity.ModelDTO.StreamDTO;

namespace SMSystem.Entity.ModelDTO.TimeTableMasterSubjectSplit;

public class TimeTableMasterSubjectSplitCreateDto
{
    public int? StreamId { get; set; }
    public int AcademicStageId { get; set; }
    public int AcademicYearId { get; set; }
    public int ClassId { get; set; }
    public int SchoolId { get; set; }
    public int Subject1Id { get; set; }
    public int Subject2Id { get; set; }
    public int? Subject3Id { get; set; }
}
