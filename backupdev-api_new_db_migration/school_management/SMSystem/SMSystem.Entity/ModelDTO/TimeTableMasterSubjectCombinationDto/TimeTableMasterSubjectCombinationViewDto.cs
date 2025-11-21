using SMSystem.Entity.ModelDTO.AcademicStageDto;
using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;

namespace SMSystem.Entity.ModelDTO.TimeTableMasterSubjectCombinationDto;

public class TimeTableMasterSubjectCombinationViewDto
{
    public int Id { get; set; }
    public int SchoolId { get; set; }
    public int Subject1Id { get; set; }
    public int Subject2Id { get; set; }
    public GetSubjectDTO Subject1 { get; set; }
    public GetSubjectDTO Subject2 { get; set; }
    public AcademicStageViewDto? AcademicStage { get; set; }
    public GetAcademicYearDTO AcademicYear { get; set; }
    public TimeTableMasterSubjectCombinationClassViewDto[] Classes { get; set; }
}
