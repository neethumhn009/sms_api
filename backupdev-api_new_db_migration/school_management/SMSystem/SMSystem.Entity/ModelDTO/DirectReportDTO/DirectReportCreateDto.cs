using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.DirectReportDTO
{
    public class DirectReportCreateDto
    {
        public Guid? AdminId { get; set; }

        [Required]
        public Guid UserId { get; set; }        // employee/user id to link

        public string? Name { get; set; }        // optional display name

        public int? DepartmentId { get; set; }         // optional dept
        public int? DesignationId { get; set; }       // optional designation
    }
}