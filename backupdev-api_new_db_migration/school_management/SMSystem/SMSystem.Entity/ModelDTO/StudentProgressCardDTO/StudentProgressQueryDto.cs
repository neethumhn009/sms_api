using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentProgressCardDTO
{
    public class StudentProgressQueryDto
    {
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
        public int? AcademicYearId { get; set; }
        public string? StudentName { get; set; }
        public ProgressStatus? ProgressStatus { get; set; }
    }
}
