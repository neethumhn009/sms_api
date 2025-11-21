using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExpenseDTO
{
    public class ExpenseResponse
    {
        public int Id { get; set; }
        public string? ExpenseId { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public ExpenseEntityType ExpenseEntity { get; set; }
        public string Entity { get; set; }
        public required string ExpenseName { get; set; }
        public DateOnly ExpenseDate { get; set; }   
        public string InvoiceNo { get; set; } = null!; 
        public string? Note { get; set; }
        public string? ReceiptFile { get; set; } 
        public List<ExpenseDetailResponse> ExpenseDetails { get; set; } = new();
    }
    public class ExpenseDetailResponse
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string? Description { get; set; }
        public ExpenseType ExpenseType { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public decimal? Tax { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
