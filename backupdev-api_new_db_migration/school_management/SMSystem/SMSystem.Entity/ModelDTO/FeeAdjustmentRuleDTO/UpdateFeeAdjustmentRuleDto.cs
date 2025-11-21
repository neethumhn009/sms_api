using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO
{
    public class UpdateFeeAdjustmentRuleDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public required string AdjustmentName { get; set; }
        public int AdjustmentTypeId { get; set; }
        public AdjustmentMode Mode { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
    }
}
