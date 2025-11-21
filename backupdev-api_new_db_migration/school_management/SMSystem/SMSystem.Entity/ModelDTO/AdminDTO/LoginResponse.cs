using System;

namespace SMSystem.Entity.ModelDTO.AdminDTO
{
    public class LoginResponse
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public int? AcademicYearId { get; set; }
        public required string AcademicYear { get; set; }
        public required string Token { get; set; }
        public required int SchoolId { get; set; }
        public required string FirstName { get; set; }
        public string MiddleName { get; set; }
        public required string LastName { get; set; }
        public string? Mobile { get; set; }
        public bool IsFirstLogin { get; set; }
        public List<string>? Roles { get; set; }
        public string? ProfileImage { get; set; }
        public bool IsClassTeacher { get; set; }
        public object? ClassTeacher 
        { 
            get
            {
                return classTeacher == null ? null : new
                {
                    classId = classTeacher?.class_id,
                    ClassName = classTeacher?.Class?.Name,
                    divisionId = classTeacher?.div_id,
                    DivisionName = classTeacher?.division?.Name
                };
            }
        }

        private dynamic? classTeacher; // Assuming this is set elsewhere in your code
    }
}