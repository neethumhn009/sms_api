using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class GetFeeAssignmentDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; }
        public int SchoolId { get; set; }
        public string School { get; set; }
        public int ClassId { get; set; }
        public string? Class { get; set; }

        public List<GetStudentFeeAssignmentDto> AssignedStudents { get; set; } = new();
    }

    public class GetStudentFeeAssignmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public bool IsApproved { get; set; }
        public decimal TotalAmount { get; set; }

        public List<GetCategoryFeeAssignmentDto> CategoryAssignments { get; set; } = new();
    }
    public class GetCategoryFeeAssignmentDto
    {
        public int Id { get; set; }
        public int FeeCategoryId { get; set; }
        public string FeeCategoryName { get; set; }
        public decimal Amount { get; set; }
    }
}

