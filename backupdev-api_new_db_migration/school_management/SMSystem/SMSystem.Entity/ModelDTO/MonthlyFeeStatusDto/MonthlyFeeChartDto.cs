using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Fees
{
    public class MonthlyFeeChartDto
    {
        // Labels like "Jan 2025", "Feb 2025", ...
        public string[] Labels { get; set; } = Array.Empty<string>();

        // Received amounts aligned with Labels
        public decimal[] ReceivedSeries { get; set; } = Array.Empty<decimal>();

        // Pending amounts aligned with Labels
        public decimal[] PendingSeries { get; set; } = Array.Empty<decimal>();

        // Optional: raw per-month rows
        public List<MonthlyFeeStatusDto>? Rows { get; set; }
    }
}