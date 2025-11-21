using SMSystem.Entity.ModelDTO.TeacherDTO;

namespace SMSystem.Entity.ModelDTO.ClassDTO;

public record class GetClassWithDivision
{

    public int ClassId { get; set; }
    public string? Name { get; set; }
    public string? Stream { get; set; }
    public int? Id { get; set; }
    public string? AcademicStageName { get; set; }

    public string? LevelId { get; set; }   // from AcademicsStage.levelId
    public string? LevelName { get; set; } // from AcademicsStage.levelName

    public List<GetDivisionWithClassTeacher>? Divisions { get; set; }
}

public record class GetDivisionWithClassTeacher(
    int DivisionId,
    string? DivisionName,
    string? Locaion,
    int? Capacity,
    string? RoomNumber,
    List<TeacherInfoDto>? ClassTeacher
);