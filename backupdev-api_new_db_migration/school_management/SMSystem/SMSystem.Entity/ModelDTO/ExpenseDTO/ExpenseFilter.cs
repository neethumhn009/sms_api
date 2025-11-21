using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExpenseDTO
{
    public class ExpenseFilter
    {
        public int? Id { get; set; }
        public int? AcademicYearId { get; set; }
        public int? CategoryId { get; set; }
        public ExpenseType? ExpenseStatus { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }
}
