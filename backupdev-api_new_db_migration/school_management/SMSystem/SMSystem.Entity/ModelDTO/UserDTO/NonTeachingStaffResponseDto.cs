using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    /// <summary>
    /// Data Transfer Object for non-teaching staff list response
    /// Used to display comprehensive non-teaching staff information excluding academic-specific data
    /// </summary>
    public class NonTeachingStaffResponseDto
    {
        /// <summary>
        /// Unique identifier for the staff member
        /// </summary>
        public string StaffId { get; set; } = string.Empty;

        /// <summary>
        /// Serial number for display purposes
        /// </summary>
        public int SlNo { get; set; }

        /// <summary>
        /// Full name of the staff member (FirstName + MiddleName + LastName)
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Date when the staff member joined the organization
        /// </summary>
        public DateTime? DateOfJoining { get; set; }

        /// <summary>
        /// Date when the staff member was born
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Department the staff member belongs to
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Designation/Job title of the staff member
        /// </summary>
        public string Designation { get; set; } = string.Empty;

        /// <summary>
        /// Mobile number of the staff member
        /// </summary>
        public string MobileNumber { get; set; } = string.Empty;

        /// <summary>
        /// Email address of the staff member
        /// </summary>
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Employee ID or Staff ID
        /// </summary>
        public string? EmployeeId { get; set; }

        /// <summary>
        /// Current status of the staff member (Active/Inactive)
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Work location if assigned
        /// </summary>
        public string? WorkLocation { get; set; }

        /// <summary>
        /// Job type (Full-time, Part-time, Contract, etc.)
        /// </summary>
        public string JobType { get; set; } = string.Empty;


        /// <summary>
        /// Company type if applicable
        /// </summary>
        public CompanyType? CompanyType { get; set; }

        /// <summary>
        /// Profile image path
        /// </summary>
        public string? ProfileImage { get; set; }

        /// <summary>
        /// Primary role of the staff member
        /// </summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>
        /// All roles assigned to the staff member
        /// </summary>
        public List<string> Roles { get; set; } = new List<string>();
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Response wrapper for non-teaching staff list
    /// </summary>
    public class NonTeachingStaffListResponseDto
    {
        /// <summary>
        /// Total count of non-teaching staff
        /// </summary>
        // public int TotalCount { get; set; }

        /// <summary>
        /// List of non-teaching staff members
        /// </summary>
        public List<NonTeachingStaffResponseDto> NonTeachingStaff { get; set; } = new List<NonTeachingStaffResponseDto>();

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