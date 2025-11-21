using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultRemarkDTO
{
    public class GetSpcResultRemarkDataDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public int ClassId { get; set; }
        public string? Class { get; set; }
        public string RemarkText { get; set; }
        public int DivisionId { get; set; }
        public string? Division { get; set; }
        public int AcademicYear { get; set; }
        public int TemplateId { get; set; }
        public string TemplateTitle { get; set; }

    }
}
