namespace SMSystem.Entity.ModelDTO.WeeklyPlannerDTO;

public record class GetWeeklyPlanDto
(
    int Id,
    string Topic,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int SubjectId,
    string SubjecName,
    int classId,
    string ClassName,
    int DivisionId,
    string DivisionName

);
