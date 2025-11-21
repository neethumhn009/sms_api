using DocumentFormat.OpenXml.Office2016.Excel;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO
{
    public class GetFeeAdjustmentRuleDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public string School {  get; set; } = string.Empty;
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; } = string.Empty;
        public string AdjustmentName { get; set; } = string.Empty;
        public int AdjustmentTypeId { get; set; }
        public FeeAdjustType Type { get; set; }
        public string? AdjustType {  get; set; } 
        public string AdjustmentType { get; set; } = string.Empty;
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
