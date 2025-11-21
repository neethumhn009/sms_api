using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeReportDTO
{
    public class EarningsReportDto
    {

        public List<ClassWiseCollectionDto> ClassWiseCollection { get; set; } = new();
        public List<EarningsBreakdownDto> EarningsBreakdown { get; set; } = new();
    }
    public class ClassWiseCollectionDto
    {
        public string ClassName { get; set; }
        public decimal Earnings { get; set; }
    }

    public class EarningsBreakdownDto
    {
        public string FeeCategoryName { get; set; }
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }
    }
}
