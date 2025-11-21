using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeReportDTO
{
    public class ReportTileDto
    {
        public MetricDto TotalEarnings { get; set; }
        public MetricDto TotalExpenses { get; set; }
        public MetricDto NetProfit { get; set; }
        public MetricDto CurrentBalance { get; set; }
    }

    public class MetricDto
    {
        public decimal? Amount { get; set; }
        public decimal PercentageChange { get; set; }
    }
}
