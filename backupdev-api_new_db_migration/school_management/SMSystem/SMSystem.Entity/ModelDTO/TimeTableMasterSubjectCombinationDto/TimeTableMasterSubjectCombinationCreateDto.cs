namespace SMSystem.Entity.ModelDTO.TimeTableMasterSubjectCombinationDto;

public class TimeTableMasterSubjectCombinationCreateDto
{
    public int Subject1Id { get; set; }
    public int Subject2Id { get; set; }
    public int AcademicStageId { get; set; }
    public int AcademicYearId { get; set; }
    public TimeTableMasterSubjectCombinationClassCreateDto[] Classes { get; set; }
}
