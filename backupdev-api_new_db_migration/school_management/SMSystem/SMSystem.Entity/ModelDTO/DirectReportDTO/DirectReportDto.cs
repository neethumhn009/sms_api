using System;

namespace SMSystem.Entity.ModelDTO.DirectReportDTO
{
    public class DirectReportDto
    {
        public int Id { get; set; }
        public Guid? UserId { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public required string ManagerId { get; set; }
        public required string Manager { get; set; }

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }

    }
}