using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.DirectReportDTO
{
    /// <summary>
    /// DTO for admin to impersonate a user and assign direct reports with automatic reporting manager assignment
    /// </summary>
    public class AdminImpersonateDirectReportDto
    {
        [Required]
        public Guid AdminId { get; set; }              // Admin performing the action
        
        [Required]
        public Guid ImpersonatedManagerId { get; set; } // Employee being impersonated (becomes manager)
        
        [Required]
        public List<Guid> EmployeeIds { get; set; }    // Employees to assign under impersonated manager
        
        [Required]
        public ManagerType ManagerType { get; set; }   // Primary or Secondary manager type
        
        public int? DepartmentId { get; set; }         // Optional department assignment
        public int? DesignationId { get; set; }        // Optional designation assignment
    }
}