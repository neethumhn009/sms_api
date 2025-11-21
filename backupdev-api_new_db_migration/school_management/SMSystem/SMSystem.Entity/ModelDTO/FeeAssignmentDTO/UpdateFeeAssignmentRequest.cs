using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class UpdateFeeAssignmentRequest
    {
        public int Id { get; set; }
        public required int AcademicYearId { get; set; }
        public required int SchoolId { get; set; }
        public required int ClassId { get; set; }
        public List<UpdateStudentAssignmentDto> Students { get; set; } = new();
    }
    public class UpdateStudentAssignmentDto
    {
        public int Id { get; set; } // StudentFeeAssignment.Id
        public int StudentId { get; set; }
        public List<UpdateCategoriesAssignmentDto> UpdateCategories { get; set; } = new();

    }
    public class UpdateCategoriesAssignmentDto
    {
        public int Id { get; set; } 
        public required int FeeCategoryId { get; set; }

    }
}
