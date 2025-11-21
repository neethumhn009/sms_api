using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class Expense : BaseEntity
    {
        public string? ExpenseId { get; set; }
        public ExpenseEntityType EntityType { get; set; }
        public required string ExpenseName { get; set; }
        public int AcademicYearId { get; set; }
        public int SchoolId { get; set; }
        public DateOnly ExpenseDate {  get; set; }
        public required string InvoiceNo { get; set; }
        public string? Note { get; set; }
        public string? ReceiptFile { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; }
        [ForeignKey(nameof(AcademicYearId))]
        public virtual AcademicYear AcademicYear { get; set; }

        public virtual ICollection<ExpenseDetails> ExpenseDetails { get; set; } = new List<ExpenseDetails>();


    }
}
