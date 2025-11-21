using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class CategoryFeeAssignmentRequest
    {
        public int Id { get; set; }
        public int FeeCategoryId { get; set; }
        public decimal Amount { get; set; }
        public int DueDay { get; set; }
    }
}
