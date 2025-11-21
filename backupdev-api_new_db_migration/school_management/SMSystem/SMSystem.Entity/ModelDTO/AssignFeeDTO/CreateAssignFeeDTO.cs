using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignFeeDTO
{
    public class CreateAssignFeeDTO
    {
        public decimal FeeAmount { get; set; }
        public DateOnly DueDate { get; set; }
        public string OtherFeeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public int FeeTypeId { get; set; }
        public decimal? ExtraFee { get; set; }
        public decimal? LateCharge { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? GSTPercentage { get; set; }
    }
}
