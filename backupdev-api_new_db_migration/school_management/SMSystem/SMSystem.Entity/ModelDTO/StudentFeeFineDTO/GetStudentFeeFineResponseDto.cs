using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeFineDTO
{
    public class GetStudentFeeFineResponseDto
    {
        public int Id { get; set; }
        public string FineName { get; set; } = string.Empty;
        public AdjustmentMode AdjustmentMode { get; set; }
        public string Mode { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? MaxLimit { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int? DayFromDue { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public int SchoolId { get; set; }
        public string School { get; set; } = string.Empty;
        public int AcademicYearId { get; set; }
        public string AcademicYear { get; set; } = string.Empty;

    }
}
