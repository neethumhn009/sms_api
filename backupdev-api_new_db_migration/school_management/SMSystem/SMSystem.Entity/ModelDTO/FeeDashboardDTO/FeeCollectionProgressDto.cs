using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeDashboardDTO
{
    public class FeeCollectionProgressDto
    {
        public string Label { get; set; } = string.Empty; // ClassName or CategoryName
        public decimal TotalFee { get; set; }
        public decimal Received { get; set; }
    }
}
