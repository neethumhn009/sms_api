using SMSystem.Entity.ModelDTO.SpcTemplateDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcTemplateMapper
    {
        public static SpcTemplate ToCreateSpcTemplateDto(this CreateSpcTemplateDto dto)
        {
            return new SpcTemplate
            {
                TemplateTitle = dto.TemplateTitle,
                SchoolId = dto.SchoolId,
                PrimaryText = dto.PrimaryText,
                SecondaryText = dto.SecondaryText,
                ReportTitle = dto.ReportTitle,
                RankBadgeText = dto.RankBadgeText,
                Cognitive = dto.Cognitive,
                Competency = dto.Competency,
                Remarks = dto.Remarks,
                Signature = dto.Signature,
                FooterText = dto.FooterText,
                CreatedDate = DateTime.UtcNow,
                ClassTemplates = dto.ClassTemplates?.Select(c => new SpcClassTemplate { ClassId = c.ClassId,
                    AcademicYearId = c.AcademicYearId,
                }).ToList()
            };
        }

        public static GetSpcTemplateDto ToGetSpcTemplateDto(this SpcTemplate entity)
        {
            return new GetSpcTemplateDto
            {
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.TemplateTitle,
                SchoolId = entity.SchoolId,
                PrimaryText = entity.PrimaryText,
                SecondaryText = entity.SecondaryText,
                ReportTitle = entity.ReportTitle,
                RankBadgeText = entity.RankBadgeText,
                Cognitive = entity.Cognitive,
                Competency = entity.Competency,
                Remarks = entity.Remarks,
                Signature = entity.Signature,
                FooterText = entity.FooterText,
                CreatedDate = entity.CreatedDate,
                TemplateImages = entity.TemplateImages?.Select(i => new SpcTemplateImageDto
                {
                    AffLogo = i.AffLogo
                }).ToList(),
                ClassTemplates = entity.ClassTemplates?.Select(c => new SpcClassTemplateDto
                {
                    ClassId = c.ClassId,
                    AcademicYear = c.AcademicYearId,
                }).ToList()
            };
        }

        public static GetSpcTemplateDataDto ToGetSpcTemplateDataDto(this SpcTemplate entity)
        {
            return new GetSpcTemplateDataDto
            {
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.TemplateTitle,
                SchoolId = entity.SchoolId,
                SchoolName = entity.School?.SchoolName ?? string.Empty,
                Address = entity.School?.Address ?? string.Empty,
                City = entity.School?.City ?? string.Empty,
                SchoolLogo = entity.School.Logo,
                PrimaryText = entity.PrimaryText,
                SecondaryText = entity.SecondaryText,
                ReportTitle = entity.ReportTitle,
                RankBadgeText = entity.RankBadgeText,
                Cognitive = entity.Cognitive,
                Competency = entity.Competency,
                Remarks = entity.Remarks,
                Signature = entity.Signature,
                FooterText = entity.FooterText,
                TemplateStatus = entity.Status,
                Status = entity.Status.ToString(),
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate?.ToString("yyyy-MM-dd") ?? string.Empty,

                // Default to empty list if null
                TemplateImages = entity.TemplateImages?.Select(i => new SpcTemplateImageDataDto
                {
                    Id = i.Id,
                    TemplateId = i.TemplateId,
                    AffLogo = i.AffLogo
                }).ToList() ?? new List<SpcTemplateImageDataDto>(),

                // Default to empty list if null
                ClassTemplates = entity.ClassTemplates?.Select(c => new SpcClassTemplateDataDto
                {
                    Id = c.Id,
                    TemplateId = c.TemplateId,
                    ClassId = c.ClassId,
                    Class = c.Class?.Name ?? string.Empty,
                    AcademicYearId = c.AcademicYearId,
                    AcademicYear = (c.AcademicYear != null
                                    ? $"{c.AcademicYear.StartDate} - {c.AcademicYear.EndDate}"
                                    : string.Empty),
                    AcademicYearOnly = c.AcademicYear?.Description ?? string.Empty,
                }).ToList() ?? new List<SpcClassTemplateDataDto>()
            };
        }

        public static void ToUpdateSpcTemplateDto(UpdateSpcTemplateDto dto, SpcTemplate entity)
        {
            entity.TemplateTitle = dto.TemplateTitle;
            entity.SchoolId = dto.SchoolId;
            entity.PrimaryText = dto.PrimaryText;
            entity.SecondaryText = dto.SecondaryText;
            entity.ReportTitle = dto.ReportTitle;
            entity.RankBadgeText = dto.RankBadgeText;
            entity.Cognitive = dto.Cognitive;
            entity.Competency = dto.Competency;
            entity.Remarks = dto.Remarks;
            entity.Signature = dto.Signature;
            entity.FooterText = dto.FooterText;
            entity.ModifiedDate = DateTime.UtcNow;
        }
    }
}
