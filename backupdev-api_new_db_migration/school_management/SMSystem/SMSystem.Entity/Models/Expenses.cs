using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Expenses
    {
        [Key]
        public int ExpensesId { get; set; }
        public string? SupplierName { get; set; }
        public int Amount { get; set; }
        public string? Status { get; set; }
        public DateOnly Date { get; set; }
        public string? Description { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }
        public School School { get; set; }

    }
}
