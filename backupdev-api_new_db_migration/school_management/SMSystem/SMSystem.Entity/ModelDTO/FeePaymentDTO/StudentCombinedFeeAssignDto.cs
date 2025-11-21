using SMSystem.Entity.ModelDTO.FeeAssignmentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.FeePaymentDTO
{
    public class StudentCombinedFeeAssignDto
    {
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }

        public List<StudentFeeAssignmentDto> FeeAssignments { get; set; } = new();
    }
}
