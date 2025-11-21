using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class CreateFeeAssignmentRequest
    {
        public required int AcademicYearId { get; set; }
        public required int SchoolId { get; set; }
        public required int ClassId { get; set; }
        public List<CreateStudentAssignmentDto> Students { get; set; } = new();
    }
    public class CreateStudentAssignmentDto
    {
        public int StudentId { get; set; }

        public List<CreateCategoryAssignmentDto> Categories { get; set; } = new();

    }
    public class CreateCategoryAssignmentDto
    {
        public int FeeCategoryId { get; set; }

    }

}
