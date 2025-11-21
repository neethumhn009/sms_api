using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models.FeeManagementModels
{
    public class StudentFeeFine : BaseEntity
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public required string FineName { get; set; } = string.Empty;
        public AdjustmentMode Mode { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Amount { get; set; } = 0m;
        [Range(0, 100)]
        public decimal? Percentage { get; set; } = 0m;
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaxLimit { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int DayFromDue { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(SchoolId))]
        public virtual School School { get; set; }

        [ForeignKey(nameof(AcademicYearId))]
        public virtual AcademicYear AcademicYear { get; set; }
        public virtual ICollection<StudentFeeAssignmentRuleFine> StudentFeeAssignmentRuleFines { get; set; }
= new List<StudentFeeAssignmentRuleFine>();
    }
}
