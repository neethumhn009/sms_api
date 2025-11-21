using System;

namespace SMSystem.Entity.ModelDTO.RfidDTO
{
    public class StudentRfidResponse
    {
        public int Id { get; set; }
        public long RFIDNumber { get; set; }
        public int StudentId { get; set; }
        public string? AdmissionNumber { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public int DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public int? AcademicYearId { get; set; }
        public string? AcademicYear { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}