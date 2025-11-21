namespace SMSystem.Entity.Models.Shared
{
    /// <summary>
    /// Type of assignment operation
    /// </summary>
    public enum AssignmentType
    {
        /// <summary>
        /// Assign teacher to subjects only
        /// </summary>
        SubjectAssignment = 1,

        /// <summary>
        /// Assign teacher as class teacher only
        /// </summary>
        ClassTeacherAssignment = 2,

        /// <summary>
        /// Assign teacher to both subjects and as class teacher
        /// </summary>
        BothAssignments = 3
    }
}