using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExpenseCategoryDTO
{
    public class UpdateExpenseCategoryRequest
    {
        public int Id { get; set; }
        public required string CategoryName { get; set; }
        public string? Description { get; set; } = string.Empty;
        public required int AcademicYearId { get; set; }
        public required int SchoolId { get; set; }
        public bool IsActive { get; set; }
    }

}
