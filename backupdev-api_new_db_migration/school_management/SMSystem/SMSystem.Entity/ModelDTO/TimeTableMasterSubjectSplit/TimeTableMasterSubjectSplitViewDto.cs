using SMSystem.Entity.ModelDTO.AcademicStageDto;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.SchoolDTO;
using SMSystem.Entity.ModelDTO.StreamDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;

namespace SMSystem.Entity.ModelDTO.TimeTableMasterSubjectSplit;

public class TimeTableMasterSubjectSplitViewDto
{
    public int Id { get; set; }
    public GetStreamDTO? Stream { get; set; }
    public AcademicStageViewDto AcademicStage { get; set; }
    public GetClassDTO Class { get; set; }
    public GetSchoolDTO School { get; set; }
    public GetSubjectDTO Subject1 { get; set; }
    public GetSubjectDTO Subject2 { get; set; }
    public GetSubjectDTO? Subject3 { get; set; }
}
