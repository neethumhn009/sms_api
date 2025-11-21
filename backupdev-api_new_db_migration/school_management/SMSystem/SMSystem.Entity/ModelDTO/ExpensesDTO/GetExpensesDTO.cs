using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExpensesDTO
{
    public class GetExpensesDTO
    {
        public int ExpensesId { get; set; }
       
        public string? SupplierName { get; set; }
        public int Amount { get; set; }
        public string? Status { get; set; }
        public DateOnly Date { get; set; }
        public GetAcademicYearDTO AcademicYear { get; set; }
        public string? Description { get; set; }
    }
}
