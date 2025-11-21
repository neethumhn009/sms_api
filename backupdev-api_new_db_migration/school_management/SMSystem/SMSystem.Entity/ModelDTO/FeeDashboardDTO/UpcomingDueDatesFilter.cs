using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeDashboardDTO
{
    public class UpcomingDueDatesFilter
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public string? CategoryName { get; set; }
        public int? ClassId { get; set; }
        public int? Status { get; set; }
        public int? FromDate { get; set; }
        public int? ToDate { get; set; }
    }
}
