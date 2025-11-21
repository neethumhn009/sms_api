using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class StudentCategoryDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int? ClassId { get; set; }
        public string? ClassName { get; set; } = string.Empty;

        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; } = string.Empty;

        public int? FeeCategoryId { get; set; }
        public string? FeeCategoryName { get; set; } = string.Empty;

    }
}
