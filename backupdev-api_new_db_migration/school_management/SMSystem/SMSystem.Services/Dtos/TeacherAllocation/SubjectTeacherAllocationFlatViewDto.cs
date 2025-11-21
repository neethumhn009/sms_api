namespace SMSystem.Services.Dtos.TeacherAllocation;

public class SubjectTeacherAllocationFlatViewDto
{
    public int AllocationId { get; set; }
    public string TeacherId { get; set; }
    public string TeacherFirstName { get; set; }
    public string TeacherMiddleName { get; set; }
    public string TeacherLastName { get; set; }
    public int AcademicYearId { get; set; }
    public int SchoolId { get; set; }
    public int ClassId { get; set; }
    public string ClassName { get; set; }
    public int DivisionId { get; set; }
    public string DivisionName { get; set; }
    public int? AcademicStageId { get; set; }
    public string AcademicStageName { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public string SubjectTypeName { get; set; }
    public int? RequiredPeriodsPerWeek { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsUnpaid { get; set; }
}