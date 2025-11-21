using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultRemarkDTO
{
    public class GetSpcResultRemarkDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string TeacherId { get; set; } = null!;
        public int ClassId { get; set; }
        public string RemarkText { get; set; } = null!;
        public int DivisionId { get; set; }
        public int AcademicYear { get; set; }
        public int TemplateId { get; set; }
    }
}
