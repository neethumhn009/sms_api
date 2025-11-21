using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    /// <summary>
    /// Class assignment details for teaching staff
    /// </summary>
    public class AssignedClassInfo
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Subject handling details for teaching staff
    /// </summary>
    public class SubjectHandlingInfo
    {
        public int AcademicStageId { get; set; }
        public string AcademicStageName { get; set; } = string.Empty;
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data Transfer Object for teaching staff list response matching the table structure
    /// Used to display comprehensive teaching staff information including class assignments and subjects
    /// </summary>
    public class TeachingStaffResponseDto
    {
        /// <summary>
        /// Unique identifier for the teacher
        /// </summary>
        public string TeacherId { get; set; } = string.Empty;
        public int AcademicStageId { get; set; }
        public string AcademicStage { get; set; } = string.Empty;

        /// <summary>
        /// Full name of the teacher (FirstName + MiddleName + LastName)
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Date when the teacher joined the school
        /// </summary>
        public DateTime? DateOfJoining { get; set; }
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Class for which the teacher is assigned as class teacher (if any)
        /// Format: "ClassName Division" (e.g., "1C", "7C, 1D, 2C")
        /// </summary>
        public int ClassTeacherClassId { get; set; }
        public string ClassTeacherClassName { get; set; } = string.Empty;
        public int ClassTeacherDivisionId { get; set; }
        public string ClassTeacherDivisionName { get; set; } = string.Empty;

        /// <summary>
        /// Count of classes assigned to the teacher as class teacher
        /// </summary>
        public int AssignedClassesCount { get; set; }

        /// <summary>
        /// Detailed list of classes where teacher is assigned as class teacher
        /// </summary>
        public List<AssignedClassInfo> AssignedClasses { get; set; } = new List<AssignedClassInfo>();

        /// <summary>
        /// List of class IDs (for backward compatibility)
        /// </summary>
        // public List<string> AssignedClassIds { get; set; } = new List<string>();

        /// <summary>
        /// Count of subjects the teacher is handling
        /// </summary>
        public int SubjectsHandlingCount { get; set; }

        /// <summary>
        /// Detailed list of subjects the teacher is handling
        /// </summary>
        public List<SubjectHandlingInfo> SubjectsHandling { get; set; } = new List<SubjectHandlingInfo>();

        /// <summary>
        /// Mobile number of the teacher
        /// </summary>
        public string MobileNumber { get; set; } = string.Empty;

        /// <summary>
        /// Email address of the teacher
        /// </summary>
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Employee ID or Staff ID
        /// </summary>
        public string? EmployeeId { get; set; }

        /// <summary>
        /// Current status of the teacher (Active/Inactive)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Department name if assigned
        /// </summary>
        public string? Department { get; set; }

        /// <summary>
        /// Designation name if assigned
        /// </summary>
        public string? Designation { get; set; }
        public string JobType { get; set; } = string.Empty;
        /// <summary>
        /// Profile image path
        /// </summary>
        public string? ProfileImage { get; set; }
    }

    /// <summary>
    /// Response wrapper for teaching staff list
    /// </summary>
    public class TeachingStaffListResponseDto
    {
        /// <summary>
        /// Total count of teaching staff
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// List of teaching staff members
        /// </summary>
        public List<TeachingStaffResponseDto> TeachingStaff { get; set; } = new List<TeachingStaffResponseDto>();

        /// <summary>
        /// Success indicator
        /// </summary>
        public bool Success { get; set; } = true;

        /// <summary>
        /// Response message
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}