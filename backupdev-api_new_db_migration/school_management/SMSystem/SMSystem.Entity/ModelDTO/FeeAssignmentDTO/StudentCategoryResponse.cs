using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class StudentCategoryResponse
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public FeeCategoryFrequency FeeFrequency { get; set; }
        public string? Frequency { get; set; }
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
    }
}
