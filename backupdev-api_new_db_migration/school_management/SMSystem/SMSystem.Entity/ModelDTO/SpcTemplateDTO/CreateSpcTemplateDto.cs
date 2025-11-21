using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcTemplateDTO
{
    public class CreateSpcTemplateDto
    {
        public string TemplateTitle { get; set; } = null!;
        public int SchoolId { get; set; }
        public string PrimaryText { get; set; } = null!;
        public string SecondaryText { get; set; } = null!;
        public string ReportTitle { get; set; } = null!;
        public string RankBadgeText { get; set; } = null!;
        public bool? Cognitive { get; set; }
        public bool? Competency { get; set; }
        public bool? Remarks { get; set; }
        public bool? Signature { get; set; }
        public string? FooterText { get; set; }

        public List<CreateSpcClassTemplateDto> ClassTemplates { get; set; } 
        public List<IFormFile>? AffLogos { get; set; }
    }
    public class CreateSpcClassTemplateDto
    {
        public int? ClassId { get; set; }
        public int? AcademicYearId { get; set; }
    }

}
