using System;
using Newtonsoft.Json;

namespace SMSystem.Entity.ModelDTO.RfidDTO
{
    public class StffRfidResponse
    {
        public int Id { get; set; }
        public long RFIDNumber { get; set; }
        public required string UserId { get; set; }
        public string? EmployeeId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}