using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExpenseCategoryDTO
{
    public class ExpenseCategoryFilter
    {
        public int? Id { get; set; }
        public int? AcademicYearId { get; set; }
        public string? CategoryName { get; set; }
        public bool? IsActive { get; set; }
    }
}
