using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcTemplateDTO
{
    public class GetSpcTemplateDto
    {
        public int TemplateId { get; set; }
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
        public DateTime CreatedDate { get; set; }

        public List<SpcClassTemplateDto>? ClassTemplates { get; set; }
        public List<SpcTemplateImageDto>? TemplateImages { get; set; }
    }

    public class SpcClassTemplateDto
    {
        public int? ClassId { get; set; }
        public int? AcademicYear { get; set; }
    }

    public class SpcTemplateImageDto
    {
        public string? AffLogo { get; set; }
    }
}

