using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.OtherFeeAssignmentDTO
{
    public class OtherFeeAssignmentResponse
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public List<OtherFeeAssignmentItemResponse> FeeAssignments { get; set; } = new();
    }

    public class OtherFeeAssignmentItemResponse
    {
        public int Id { get; set; }
        public int OtherFeeId { get; set; }
        public int CategoryFeeAssignmentId { get; set; }
        public List<int> Months { get; set; } = new();
    }
}
