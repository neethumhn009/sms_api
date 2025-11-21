using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    /// <summary>
    /// DTO for assigning teachers to subjects across multiple academic stages
    /// Supports multi-select: select academic stage -> select its subjects -> repeat
    /// </summary>
    public class TeacherAssignmentDto
    {
        /// <summary>
        /// Teacher ID (User ID) for the assignment - REQUIRED
        /// </summary>
        [Required(ErrorMessage = "Teacher ID is required")]
        [StringLength(450, ErrorMessage = "Teacher ID cannot exceed 450 characters")]
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// List of stage-subject assignments where each stage has its own subjects
        /// This matches the UI flow: select stage -> select its subjects -> repeat
        /// </summary>
        [Required(ErrorMessage = "At least one stage assignment is required")]
        [MinLength(1, ErrorMessage = "Teacher must be assigned to at least one academic stage")]
        public List<StageSubjectAssignment> StageAssignments { get; set; } = new List<StageSubjectAssignment>();

        /// <summary>
        /// Validates if the assignment has valid data
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(TeacherId)
                   && StageAssignments != null
                   && StageAssignments.Any()
                   && StageAssignments.All(sa => sa.IsValid());
        }
    }

    /// <summary>
    /// Represents a single academic stage with its assigned subjects
    /// </summary>
    public class StageSubjectAssignment
    {
        /// <summary>
        /// Academic stage/level for this assignment
        /// </summary>
        [Required(ErrorMessage = "Academic Stage ID is required")]
        public int AcademicStageId { get; set; }

        /// <summary>
        /// List of subject IDs for this academic stage
        /// All subjects must belong to the specified academic stage
        /// </summary>
        [Required(ErrorMessage = "At least one subject must be assigned to the stage")]
        [MinLength(1, ErrorMessage = "Each academic stage must have at least one subject")]
        public List<int> SubjectIds { get; set; } = new List<int>();

        /// <summary>
        /// Validates if this stage assignment has valid data
        /// </summary>
        public bool IsValid()
        {
            return AcademicStageId > 0
                   && SubjectIds != null
                   && SubjectIds.Any()
                   && SubjectIds.All(id => id > 0);
        }
    }
}