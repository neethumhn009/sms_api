using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeFineDTO
{
    public class CopyStudentFeeFineDto
    {
        public int SourceAcademicYearId { get; set; }
        public int TargetAcademicYearId { get; set; }
        public List<int> FineIds { get; set; } = new();
    }
}
