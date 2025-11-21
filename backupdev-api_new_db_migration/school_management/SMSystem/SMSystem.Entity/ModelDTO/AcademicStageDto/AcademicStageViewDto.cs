namespace SMSystem.Entity.ModelDTO.AcademicStageDto;

public class AcademicStageViewDto
{
    public int Id { get; set; }
    public string LevelId { get; set; }
    public string LevelName { get; set; }
    public int? SchoolId { get; set; }
    public string SchoolName { get; set; }
}
