using SMSystem.Entity.ModelDTO.AcademicStageDto;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableViewDto
{
    public int Id { get; set; }
    public int? AcademicYearId { get; set; }
    public string AcademicYearName { get; set; }
    public int AcademicStageId { get; set; }
    public string AcademicStage { get; set; }
    public TimeTableTypes TimeTableType { get; set; }
    public string Version { get; set; }
    public TimetableStatus Status { get; set; }
    public List<TimetableMasterViewDto> TimetableMasters { get; set; }
    public TimetableSetupDto Configuration { get; set; }
}