using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcTemplateDTO
{
    public class UpdateSpcTemplateDto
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

        public List<UpdateSpcTemplateImageDto>? TemplateImages { get; set; }
        public List<UpdateSpcClassTemplateDto>? ClassTemplates { get; set; }
    }

    public class UpdateSpcTemplateImageDto
    {
        public int Id { get; set; } // 0 for new
        public string? ExistingPath { get; set; } 
        public IFormFile? File { get; set; } 
    }

    public class UpdateSpcClassTemplateDto
    {
        public int Id { get; set; } // 0 for new, existing ID for update/delete
        public int? ClassId { get; set; } 
        public int? AcademicYearId { get; set; } 
    }
}

