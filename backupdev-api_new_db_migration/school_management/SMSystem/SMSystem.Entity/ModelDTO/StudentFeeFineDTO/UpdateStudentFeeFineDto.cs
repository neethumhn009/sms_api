using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeFineDTO
{
    public class UpdateStudentFeeFineDto
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string FineName { get; set; } = string.Empty;
        public AdjustmentMode Mode { get; set; }
        public decimal? Amount { get; set; }
        [Range(0, 100)]
        public int? Percentage { get; set; }
        public decimal? MaxLimit { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int DayFromDue { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
