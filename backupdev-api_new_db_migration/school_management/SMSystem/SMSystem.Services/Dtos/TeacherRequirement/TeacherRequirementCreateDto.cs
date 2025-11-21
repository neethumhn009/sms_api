using System.ComponentModel.DataAnnotations;

namespace SMSystem.Services.Dtos.TeacherRequirement;

/// <summary>
/// DTO used when creating a new <see cref="TeacherRequirement"/>.
/// Contains the required identifiers and configuration for a teacher
/// requirement record. Validation attributes are provided for common
/// server-side checks.
/// </summary>
public class TeacherRequirementCreateDto
{
    /// <summary>
    /// Academic year identifier (required).
    /// </summary>
    [Required]
    public int AcademicYearId { get; set; }

    /// <summary>
    /// Academic stage identifier (required).
    /// </summary>
    [Required]
    public int AcademicStageId { get; set; }

    /// <summary>
    /// Subject identifier (required).
    /// </summary>
    [Required]
    public int SubjectId { get; set; }

    /// <summary>
    /// Teacher identifier. Optional because a requirement may be created before assignment.
    /// </summary>
    public string TeacherId { get; set; }

    /// <summary>
    /// Class identifier for which the requirement applies (required).
    /// </summary>
    [Required]
    public int ClassId { get; set; }

    /// <summary>
    /// Division identifier for which the requirement applies (required).
    /// </summary>
    [Required]
    public int DivisionId { get; set; }

    /// <summary>
    /// Number of teaching periods required per week. Must be zero or positive.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int RequiredPeriodsPerWeek { get; set; }

    /// <summary>
    /// Indicates whether this teacher requirement is currently active. Defaults to true.
    /// </summary>
    public bool IsActive { get; set; } = true;
}