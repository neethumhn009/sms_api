using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class ExpenseCategory : BaseEntity
    {
        [MaxLength(20)]
        public required string CategoryName { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public required int AcademicYearId { get; set; }
        public required int SchoolId { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; }

        [ForeignKey(nameof(AcademicYearId))]
        public virtual AcademicYear AcademicYear { get; set; }
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
