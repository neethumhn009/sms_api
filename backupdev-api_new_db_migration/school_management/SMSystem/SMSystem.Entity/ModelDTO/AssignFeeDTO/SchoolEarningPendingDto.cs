using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignFeeDTO
{
    public class SchoolEarningPendingDto
    {
        public int Month { get; set; }
        public decimal Earnings { get; set; }
        public decimal Pendings { get; set; }
    }

}
