namespace SMSystem.Entity.Models;

/// <summary>
/// Represents a teacher requirement for a particular subject within a specific
/// academic year, stage, class and division. Used to track how many periods
/// per week are required and which teacher is assigned.
/// </summary>
public class TeacherRequirement: ModelBase
{
    /// <summary>
    /// Primary key identifier for the teacher requirement.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Foreign key referencing the school for this requirement.
    /// </summary>
    public int SchoolId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="School"/>.
    /// </summary>
    public School? School { get; set; }

    /// <summary>
    /// Foreign key referencing the academic year for this requirement.
    /// </summary>
    public int AcademicYearId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="AcademicYear"/>.
    /// </summary>
    public AcademicYear AcademicYear { get; set; }

    /// <summary>
    /// Foreign key referencing the academic stage for this requirement.
    /// </summary>
    public int AcademicStageId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="AcademicsStage"/>.
    /// </summary>
    public AcademicsStage AcademicsStage { get; set; }

    /// <summary>
    /// Foreign key referencing the subject required.
    /// </summary>
    public int SubjectId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="Subject"/>.
    /// </summary>
    public Subject Subject { get; set; }

    /// <summary>
    /// Foreign key referencing the assigned teacher.
    /// </summary>
    public string TeacherId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="Teacher"/>.
    /// </summary>
    public Teacher Teacher  { get; set; }

    /// <summary>
    /// Foreign key referencing the class for which the requirement applies.
    /// </summary>
    public int ClassId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="Class"/>.
    /// </summary>
    public Class Class { get; set; }

    /// <summary>
    /// Foreign key referencing the division for which the requirement applies.
    /// </summary>
    public int DivisionId { get; set; }

    /// <summary>
    /// Navigation property for the related <see cref="Division"/>.
    /// </summary>
    public Division Division { get; set; }

    /// <summary>
    /// Number of teaching periods required per week for this subject/teacher assignment.
    /// </summary>
    public int RequiredPeriodsPerWeek { get; set; }

    /// <summary>
    /// Indicates whether this teacher requirement is currently active.
    /// </summary>
    public bool IsActive { get; set; }
}