using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.DepartmentDTO
{
    public class CreateDTO
    {
        public int schoolId { get; set; }
        [Required]
        [RegularExpression(@"^D\d{1,3}$", ErrorMessage = "DepartmentId must start with 'D' followed by 1 to 3 digits (e.g., D1, D01, D123).")]
        public string? depId { get; set; }
        [Required]
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\-_]*$",
    ErrorMessage = "DepartmentName must contain at least one letter and cannot be only numbers or special characters.")]
        public string DepartmentName { get; set; }
    }
    public class GetDto
    {
        public int DepartmentId { get; set; }
        public string depId { get; set; }
        public string DepartmentName { get; set; }
        public int SchoolId { get; set; }
    }
    public class UpdateDepartmentNameDTO
    {
        public string depId { get; set; }

        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\-_]*$",
            ErrorMessage = "DepartmentName must contain at least one letter and cannot be only numbers or special characters.")]

        public string DepartmentName { get; set; }
    }
    public class exportdeptDTO
    {
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
    }

}
