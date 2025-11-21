
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.UserDTO
{
    public class BulkUserImportDto
    {
        public int RowNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender? Gender { get; set; } 
        public DateTime DateOfJoining { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }
        public string? JobTitle { get; set; }
        public string? WorkLocation { get; set; }
        public JobType? EmployeeType { get; set; }
        public CompanyType? CompanyType { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}