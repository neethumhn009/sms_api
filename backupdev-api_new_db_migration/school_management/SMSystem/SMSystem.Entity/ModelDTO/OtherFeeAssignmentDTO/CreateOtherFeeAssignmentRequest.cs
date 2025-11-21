using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.OtherFeeAssignmentDTO
{
    public class CreateOtherFeeAssignmentRequest
    {
        public int AcademicYearId { get; set; }
        public int SchoolId { get; set; }
        public decimal Amount { get; set; }
        public List<OtherFeeAssignmentItemRequest> FeeAssignments { get; set; } = new();
    }

    public class OtherFeeAssignmentItemRequest
    {
        public int CategoryFeeAssignmentId { get; set; }
        public List<int> Months { get; set; } = new();
    }
}
