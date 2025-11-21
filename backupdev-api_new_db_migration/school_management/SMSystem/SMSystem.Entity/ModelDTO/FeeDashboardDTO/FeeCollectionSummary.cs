using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeDashboardDTO
{
    public class FeeCollectionSummary
    {
        public string FeeCategory { get; set; }
        public decimal TotalFee { get; set; }
        public decimal Received { get; set; }
        public decimal CollectionProgressPercent { get; set; }
        public decimal Pending { get; set; }
        public int NumberOfStudents { get; set; }
    }
}
