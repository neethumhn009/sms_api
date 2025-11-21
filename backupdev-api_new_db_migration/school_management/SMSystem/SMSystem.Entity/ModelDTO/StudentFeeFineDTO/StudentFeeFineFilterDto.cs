using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentFeeFineDTO
{
    public class StudentFeeFineFilterDto
    {
        public int SchoolId { get; set; }
        public int AcademicYearId { get; set; }
        public int? Id { get; set; }
        public AdjustmentMode? Mode { get; set; }
        public bool? IsActive { get; set; }
    }
}
