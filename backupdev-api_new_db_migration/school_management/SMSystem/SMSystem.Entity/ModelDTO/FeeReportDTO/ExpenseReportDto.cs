using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeReportDTO
{
    public class ExpenseReportDto
    {
        public List<ExpenseDto> Expenses { get; set; } = new();
        public List<CategoryBreakdownDto> CategoryBreakdown { get; set; } = new();
    }

    public class ExpenseDto
    {
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
    }

    public class CategoryBreakdownDto
    {
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public decimal Percentage { get; set; }
    }
}
