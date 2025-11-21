using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.ReportingManagerDTO
{
    /// <summary>
    /// DTO for admin to directly assign reporting manager to employees
    /// </summary>
    public class AdminDirectAssignReportingManagerDto
    {
        [Required]
        public Guid AdminId { get; set; }              // Admin performing the action
        
        [Required]
        public Guid ManagerId { get; set; }            // Manager to assign
        
        [Required]
        public List<Guid> EmployeeIds { get; set; }    // Employees to assign under manager
        
        [Required]
        public ManagerType ManagerType { get; set; }   // Primary or Secondary manager type
    }
}