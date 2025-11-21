namespace SMSystem.Services.Dtos.TeacherRequirement;

/// <summary>
/// Flattened DTO used for viewing teacher requirement records in a single
/// projection. Contains identifier fields plus human-friendly display names
/// for related entities to avoid navigation property traversal in views/APIs.
/// </summary>
public class TeacherRequirementFlatViewDto
{
    /// <summary>
    /// Primary key identifier for the teacher requirement.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Academic year identifier.
    /// </summary>
    public int AcademicYearId { get; set; }

    /// <summary>
    /// Display name or label of the academic year (e.g., "2024-2025").
    /// </summary>
    public string? AcademicYearName { get; set; }

    /// <summary>
    /// Academic stage identifier.
    /// </summary>
    public int AcademicStageId { get; set; }

    /// <summary>
    /// Display name of the academic stage (e.g., "Senior", "Junior").
    /// </summary>
    public string? AcademicStageName { get; set; }

    /// <summary>
    /// Subject identifier.
    /// </summary>
    public int SubjectId { get; set; }

    /// <summary>
    /// Display name of the subject (e.g., "Mathematics").
    /// </summary>
    public string? SubjectName { get; set; }

    /// <summary>
    /// Teacher identifier (if assigned).
    /// </summary>
    public string TeacherId { get; set; }

    /// <summary>
    /// Full name or display name of the assigned teacher.
    /// </summary>
    public string? TeacherName { get; set; }

    /// <summary>
    /// Class identifier for which the requirement applies.
    /// </summary>
    public int ClassId { get; set; }

    /// <summary>
    /// Display name of the class (e.g., "Grade 10").
    /// </summary>
    public string? ClassName { get; set; }

    /// <summary>
    /// Division identifier for which the requirement applies.
    /// </summary>
    public int DivisionId { get; set; }

    /// <summary>
    /// Display name of the division (e.g., "A", "B").
    /// </summary>
    public string? DivisionName { get; set; }

    /// <summary>
    /// Number of teaching periods required per week.
    /// </summary>
    public int RequiredPeriodsPerWeek { get; set; }

    /// <summary>
    /// Indicates whether this teacher requirement is currently active.
    /// </summary>
    public bool IsActive { get; set; }
}