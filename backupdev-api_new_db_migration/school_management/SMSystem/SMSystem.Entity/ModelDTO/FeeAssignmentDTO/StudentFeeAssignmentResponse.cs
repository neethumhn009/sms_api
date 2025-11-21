using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeeAssignmentDTO
{
    public class StudentFeeAssignmentResponse
    {
        public int Id { get; set; }
        public int FeeAssignmentId { get; set; }
        public int StudentId { get; set; }
    }
}
