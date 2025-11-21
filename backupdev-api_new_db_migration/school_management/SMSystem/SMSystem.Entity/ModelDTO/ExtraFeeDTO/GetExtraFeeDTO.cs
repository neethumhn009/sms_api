using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExtraFeeDTO
{
    public class GetExtraFeeDTO
    {
        public int ExtraFeeId { get; set; }
        public string? FeeName { get; set; }
        public decimal FeeAmount { get; set; }
        public string? Description { get; set; }
        public int FeeTypeId { get; set; }
    }
}
