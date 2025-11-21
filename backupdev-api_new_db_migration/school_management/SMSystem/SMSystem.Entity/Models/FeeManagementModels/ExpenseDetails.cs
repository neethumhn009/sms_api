using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class ExpenseDetails : BaseEntity
    {
        public int ExpenseId { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public ExpenseType ExpenseType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Tax { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [ForeignKey(nameof(ExpenseId))]
        public virtual Expense Expense { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public virtual ExpenseCategory ExpenseCategory { get; set; }
    }
}
