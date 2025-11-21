using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO
{
    public class FeeAdjustmentRuleDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string AdjustmentName { get; set; } = string.Empty;
        public int AdjustmentTypeId { get; set; }
        public AdjustmentMode AdjustmentMode { get; set; }
        public string Mode { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
    }
}
