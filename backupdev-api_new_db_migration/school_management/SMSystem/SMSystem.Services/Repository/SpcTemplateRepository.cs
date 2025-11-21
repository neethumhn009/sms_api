using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcTemplateDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class SpcTemplateRepository : ISpcTemplateInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly ILogger<SpcTemplateRepository> _logger;

        public SpcTemplateRepository(ApplicationDbContext context,
            ILogger<SpcTemplateRepository> logger,
            IFileService fileService)
        {
            _context = context;
            _logger = logger;
            _fileService = fileService;
        }
        public async Task<SpcTemplate> CreateSpcTemplateAsync(SpcTemplate spcTemplate)
        {
            try
            {
                spcTemplate.Status = TemplateStatus.Draft;
                await _context.SpcTemplates.AddAsync(spcTemplate);
                await _context.SaveChangesAsync();

                _logger.LogInformation("SPC Template created successfully with ID: {TemplateId}", spcTemplate.TemplateId);

                return spcTemplate;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while saving SPC Template: {TemplateTitle}", spcTemplate.TemplateTitle);
                throw; 
            }
        }

        public async Task<GetSpcTemplateDataDto> GetSpcTemplateByIdAsync(int templateId)
        {
            var template = await _context.SpcTemplates
                .Include(t => t.School)
                .Include(t => t.TemplateImages)
                .Include(t => t.ClassTemplates)
                    .ThenInclude(ct => ct.Class)
                .Include(t => t.ClassTemplates)
                    .ThenInclude(ct => ct.AcademicYear)
                .FirstOrDefaultAsync(t => t.TemplateId == templateId && !t.IsDeleted);

            if (template == null)
            {
                _logger.LogWarning("Template with ID {TemplateId} not found.", templateId);
                throw new KeyNotFoundException($"Template with ID {templateId} not found.");
            }

            _logger.LogInformation("Template with ID {TemplateId} retrieved successfully.", templateId);
            return template.ToGetSpcTemplateDataDto();
        }

        public async Task<List<GetSpcTemplateDataDto>> GetTemplatesBySchoolIdAsync(int schoolId, int? classId, int? academicYearId, TemplateStatus? status)
        {
            try
            {
                // Start with base query by school and not deleted
                var query = _context.SpcTemplates
                    .Where(t => t.SchoolId == schoolId && !t.IsDeleted);

                if (status.HasValue)
                {
                    query = query.Where(t => t.Status == status.Value);
                }

                // Apply classId filter if provided
                if (classId.HasValue)
                {
                    query = query.Where(t => t.ClassTemplates.Any(ct => ct.ClassId == classId.Value));
                }

                // Apply academicYearId filter if provided
                if (academicYearId.HasValue)
                {
                    query = query.Where(t => t.ClassTemplates.Any(ct => ct.AcademicYearId == academicYearId.Value));
                }

                // Include related entities
                var templates = await query
                    .Include(t => t.School)
                    .Include(t => t.TemplateImages)
                    .Include(t => t.ClassTemplates)
                        .ThenInclude(ct => ct.Class)
                    .Include(t => t.ClassTemplates)
                        .ThenInclude(ct => ct.AcademicYear)
                    .ToListAsync();

                _logger.LogInformation("Fetched {Count} templates for SchoolId {SchoolId}, ClassId {ClassId}, AcademicYearId {AcademicYearId}",
                    templates.Count, schoolId, classId, academicYearId);

                return templates.Select(t => t.ToGetSpcTemplateDataDto()).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch templates for SchoolId {SchoolId}, ClassId {ClassId}, AcademicYearId {AcademicYearId}",
                    schoolId, classId, academicYearId);
                throw;
            }
        }



        public async Task<SpcTemplate> UpdateTemplateAsync(UpdateSpcTemplateDto dto)
        {
            var entity = await _context.SpcTemplates
                .Include(t => t.TemplateImages)
                .Include(t => t.ClassTemplates)
                .FirstOrDefaultAsync(t => t.TemplateId == dto.TemplateId);

            if (entity == null)
            {
                _logger.LogError("Failed to fetch template for TemplateId {TemplateId}", dto.TemplateId);
                throw new Exception("Template not found");
            }

            SpcTemplateMapper.ToUpdateSpcTemplateDto(dto, entity);

            string[] allowed = [".jpg", ".jpeg", ".png"];
            string folder = $"template-logos/{dto.TemplateTitle}";

            foreach (var imgDto in dto.TemplateImages ?? new())
            {
                if (imgDto.Id == 0 && imgDto.File != null)
                {
                    string saved = await _fileService.SaveFileAsync(imgDto.File, allowed, folder);
                    entity.TemplateImages ??= new List<SpcTemplateImage>();
                    entity.TemplateImages.Add(new SpcTemplateImage
                    {
                        TemplateId = entity.TemplateId,
                        AffLogo = $"/Uploads/{folder}/{saved}"
                    });
                }
                else if (imgDto.Id != 0)
                {
                    var existing = entity.TemplateImages?.FirstOrDefault(x => x.Id == imgDto.Id);
                    if (existing != null)
                    {
                        if (imgDto.File != null)
                        {
                            if (!string.IsNullOrEmpty(existing.AffLogo))
                                await _fileService.DeleteFileAsync(existing.AffLogo);

                            string saved = await _fileService.SaveFileAsync(imgDto.File, allowed, folder);
                            existing.AffLogo = $"/Uploads/{folder}/{saved}";
                        }
                        else if (string.IsNullOrEmpty(imgDto.ExistingPath))
                        {
                            if (!string.IsNullOrEmpty(existing.AffLogo))
                                await _fileService.DeleteFileAsync(existing.AffLogo);
                            _context.SpcTemplateImages.Remove(existing);
                        }
                    }
                }
            }

            foreach (var classDto in dto.ClassTemplates ?? new())
            {
                if (classDto.Id == 0 && classDto.ClassId > 0 && classDto.AcademicYearId > 0)
                {
                    entity.ClassTemplates ??= new List<SpcClassTemplate>();
                    entity.ClassTemplates.Add(new SpcClassTemplate
                    {
                        TemplateId = entity.TemplateId,
                        ClassId = classDto.ClassId,
                        AcademicYearId = classDto.AcademicYearId
                    });
                }
                else if (classDto.Id != 0)
                {
                    var existingClass = entity.ClassTemplates?.FirstOrDefault(c => c.Id == classDto.Id);
                    if (existingClass != null)
                    {
                        if (classDto.ClassId == 0 && classDto.AcademicYearId == 0)
                        {
                            _context.SpcClassTemplates.Remove(existingClass);
                        }
                        else
                        {
                            existingClass.ClassId = classDto.ClassId;
                            existingClass.AcademicYearId = classDto.AcademicYearId;
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteTemplateAsync(int templateId)
        {
            var template = await _context.SpcTemplates
            .Include(t => t.TemplateImages)
            .Include(t => t.ClassTemplates)
            .FirstOrDefaultAsync(t => t.TemplateId == templateId);

            if (template == null)
                throw new KeyNotFoundException($"Template with ID {templateId} not found.");

            template.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> PublishTemplateAsync(int templateId)
        {
            var template = await _context.SpcTemplates
                .FirstOrDefaultAsync(t => t.TemplateId == templateId && !t.IsDeleted);

            if (template == null)
                return null; // Not found

            if (template.Status == TemplateStatus.Published)
                return "Already Published";

            template.Status = TemplateStatus.Published;
            template.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "Published";
        }



    }
}

