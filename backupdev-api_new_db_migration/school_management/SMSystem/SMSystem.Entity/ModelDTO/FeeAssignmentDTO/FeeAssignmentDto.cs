using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class FeeAssignmentDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public string? AcademicYear {  get; set; }
        public int SchoolId { get; set; }
        public string? School { get; set; }
        public int ClassId { get; set; }
        public string? Class { get; set; }
        public List<StudentFeeAssignmentDto> AssignedStudents { get; set; }
    }
    public class StudentFeeAssignmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public List<CategoryFeeAssignmentDto> AssignedCategories { get; set; }
    }
    public class CategoryFeeAssignmentDto
    {
        public int Id { get; set; }
        public int FeeCategoryId { get; set; }
        public string FeeCategoryName { get; set; }

    }
}
