using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcResultRemarkDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class SpcResultRemarkRepository : ISpcResultRemarkInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ISpcTemplateInterface _spcTemplateInterface;
        private readonly ILogger<SpcResultRemarkRepository> _logger;

        public SpcResultRemarkRepository (ApplicationDbContext context,
            ISpcTemplateInterface spcTemplateInterface,ILogger<SpcResultRemarkRepository> logger)
        {
            _context = context;
            _spcTemplateInterface = spcTemplateInterface;
            _logger = logger;
        }
        public async Task<SpcStudentProgressResultRemark> CreateRemarkAsync(SpcStudentProgressResultRemark entity)
        {
            var template = await _spcTemplateInterface.GetSpcTemplateByIdAsync(entity.TemplateId);
            if (template == null || template.Remarks != true)
            {
                throw new InvalidOperationException("Remarks section is not enabled in this template.");
            }

            await _context.SpcStudentProgressResultRemarks.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<List<SpcStudentProgressResultRemark>> GetRemarksAsync(int studentId, int academicYearId)
        {
            try
            {
                var remarks = await _context.SpcStudentProgressResultRemarks
                                            .Include(r => r.Teacher)
                                            .Include(r => r.Student)
                                            .Include(r => r.SpcTemplate)
                                            .Include(r => r.Class)
                                            .Include(r => r.Division)
                                            .Where(r => r.StudentId == studentId && r.AcademicYear == academicYearId && !r.IsDeleted)  
                                            .ToListAsync();

                _logger.LogInformation("Fetched {Count} remarks for student ID {StudentId}.", remarks.Count, studentId);
                return remarks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching remarks for student ID {StudentId}", studentId);
                throw; 
            }
        }

        public async Task<SpcStudentProgressResultRemark> UpdateRemarkAsync(UpdateSpcResultRemarkDto dto)
        {
            try
            {
                // 1️⃣ Check if published
                bool isPublished = await _context.SpcStudentProgressResultPublications
                    .AnyAsync(p => p.RemarkResultId == dto.Id);

                if (isPublished)
                {
                    _logger.LogWarning("Attempted update for published remark ID {Id}.", dto.Id);
                    throw new InvalidOperationException("This remark has already been published and cannot be updated.");
                }

                var existing = await _context.SpcStudentProgressResultRemarks
                                             .FirstOrDefaultAsync(r => r.Id == dto.Id);

                if (existing == null)
                {
                    _logger.LogWarning("Remark with ID {Id} not found for update.", dto.Id);
                    return null;
                }

                SpcResultRemarkMapper.ToUpdateSpcResultRemarkDto(dto, existing);

                _context.SpcStudentProgressResultRemarks.Update(existing);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated remark for student ID {StudentId}.", dto.StudentId);
                return existing;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex.Message);
                throw; // Controller will handle BadRequest
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating remark with ID {Id}.", dto.Id);
                throw;
            }
        }

        public async Task<bool> DeleteRemarkAsync(int id)
        {
            try
            {
                var entity = await _context.SpcStudentProgressResultRemarks
                                           .FirstOrDefaultAsync(r => r.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("Remark with ID {Id} not found for deletion.", id);
                    return false;
                }

                entity.IsDeleted = true;

                _context.SpcStudentProgressResultRemarks.Update(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while marking remark ID {Id} as deleted.", id);
                throw;
            }
        }
        public Task<bool> ExistsAsync(int studentId, int yearId)
        {
            return _context.SpcStudentProgressResultRemarks
                .AnyAsync(x => x.StudentId == studentId && x.AcademicYear == yearId && !x.IsDeleted);
        }
    }
}
