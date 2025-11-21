using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcTemplateDTO
{
    public class GetSpcTemplateDataDto
    {
        public int TemplateId { get; set; }
        public string TemplateTitle { get; set; } = null!;
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? SchoolLogo { get; set; }
        public string PrimaryText { get; set; } = null!;
        public string SecondaryText { get; set; } = null!;
        public string ReportTitle { get; set; } = null!;
        public string RankBadgeText { get; set; } = null!;
        public bool? Cognitive { get; set; }
        public bool? Competency { get; set; }
        public bool? Remarks { get; set; }
        public bool? Signature { get; set; }
        public string? FooterText { get; set; }
        public TemplateStatus? TemplateStatus { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedDate { get; set; }

        public List<SpcClassTemplateDataDto>? ClassTemplates { get; set; }
        public List<SpcTemplateImageDataDto>? TemplateImages { get; set; }
    }

    public class SpcClassTemplateDataDto
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public int? ClassId { get; set; }
        public string? Class { get; set; }
        public int? AcademicYearId { get; set; }
        public string? AcademicYear { get; set; }
        public string? AcademicYearOnly { get; set; }
    }

    public class SpcTemplateImageDataDto
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public string? AffLogo { get; set; }
    }
}

