using System;

namespace SMSystem.Entity.ModelDTO.DirectReportDTO
{
    public class DirectReportUpdateDto
    {
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }
    }
}