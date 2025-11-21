using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExpenseDTO
{
    public class CreateExpenseRequest
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public ExpenseEntityType ExpenseEntity {  get; set; }
        public required string ExpenseName { get; set; }
        public DateOnly ExpenseDate { get; set; }
        public required string InvoiceNo { get; set; }
        public string? Note { get; set; }
        public IFormFile? ReceiptFile { get; set; }

        // 👇 Added ExpenseDetails array
        public List<CreateExpenseDetailRequest> ExpenseDetails { get; set; } = new();
    }
    public class CreateExpenseDetailRequest
    {
        public int CategoryId { get; set; }
        public string? Description { get; set; }
        public ExpenseType ExpenseType { get; set; }
        public decimal Amount { get; set; }
        public decimal? Tax { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
