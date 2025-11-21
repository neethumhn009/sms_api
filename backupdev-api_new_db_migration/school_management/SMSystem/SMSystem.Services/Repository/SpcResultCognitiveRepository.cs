using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO;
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
    public class SpcResultCognitiveRepository : ISpcResultCognitiveInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcResultCognitiveRepository> _logger;


        public SpcResultCognitiveRepository(ApplicationDbContext context,
            ILogger<SpcResultCognitiveRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SpcStudentProgressResultCognitive> CreateResultAsync(SpcStudentProgressResultCognitive entity)
        {
            try
            {
                await _context.SpcStudentProgressResultCognitives.AddAsync(entity);
                await _context.SaveChangesAsync();

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating cognitive result for StudentId: {StudentId}", entity.StudentId);
                throw; 
            }
        }
        public async Task<List<SpcStudentProgressResultCognitive>> GetResultsAsync(int studentId, int academicYearId)
        {
            try
            {
                var results = await _context.SpcStudentProgressResultCognitives
                                            .Include(r => r.Student)
                                            .Include(r => r.Teacher)
                                            .Include(r => r.Class)
                                            .Include(r => r.Division)
                                            .Include(r => r.SpcStudentProgressResultCognitiveEntries)
                                            .ThenInclude(re => re.SpcCognitivePerformanceLevel)
                                            .Include(r => r.SpcStudentProgressResultCognitiveEntries)
                                            .ThenInclude(re => re.SpcCognitiveSectionItem)
                                            .Include(r => r.SpcStudentProgressResultCognitiveEntries)
                                            .ThenInclude(re => re.SpcCognitiveSectionItem)
                                            .ThenInclude(item => item.SpcCognitiveSection)
                                            .Where(r => r.StudentId == studentId && r.AcademicYear == academicYearId && !r.IsDeleted)
                                            .ToListAsync();

                _logger.LogInformation("Fetched {Count} cognitive results for student ID {StudentId}.", results.Count, studentId);
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching cognitive results for student ID {StudentId}.", studentId);
                throw;
            }
        }

        public async Task<SpcStudentProgressResultCognitive?> UpdateResultAsync(UpdateSpcResultCognitiveDto dto)
        {
            try
            {
                // 1️⃣ Check if it's already published
                bool isPublished = await _context.SpcStudentProgressResultPublications
                    .AnyAsync(p => p.CognitiveResultId == dto.Id);

                if (isPublished)
                {
                    _logger.LogWarning("Attempted update for published cognitive result ID {Id}.", dto.Id);
                    throw new InvalidOperationException("This cognitive result has already been published and cannot be updated.");
                }

                var existing = await _context.SpcStudentProgressResultCognitives
                    .Include(r => r.SpcStudentProgressResultCognitiveEntries) // Include entries
                    .FirstOrDefaultAsync(r => r.Id == dto.Id && !r.IsDeleted);

                if (existing == null)
                {
                    _logger.LogWarning("Cognitive result with ID {Id} not found for update.", dto.Id);
                    return null;
                }

                // Update top-level fields
                SpcResultCognitiveMapper.ToUpdateSpcResultCognitiveDto(dto, existing);

                // Handle entry updates
                if (dto.CognitiveEntries != null && dto.CognitiveEntries.Count > 0)
                {
                    var updatedEntryIds = new HashSet<int>();

                    foreach (var dtoEntry in dto.CognitiveEntries)
                    {
                        if (dtoEntry.Id == 0)
                        {
                            // New entry
                            existing.SpcStudentProgressResultCognitiveEntries.Add(new SpcStudentProgressResultCognitiveEntry
                            {
                                ItemId = dtoEntry.ItemId,
                                LevelId = dtoEntry.LevelId
                            });
                        }
                        else
                        {
                            // Update existing entry
                            var existingEntry = existing.SpcStudentProgressResultCognitiveEntries
                                .FirstOrDefault(e => e.Id == dtoEntry.Id);

                            if (existingEntry != null)
                            {
                                existingEntry.ItemId = dtoEntry.ItemId;
                                existingEntry.LevelId = dtoEntry.LevelId;
                                updatedEntryIds.Add(existingEntry.Id);
                            }
                        }
                    }

                    // Remove entries not in DTO
                    var entriesToRemove = existing.SpcStudentProgressResultCognitiveEntries
                        .Where(e => !updatedEntryIds.Contains(e.Id) && e.Id != 0)
                        .ToList();

                    foreach (var entry in entriesToRemove)
                    {
                        _context.SpcStudentProgressResultCognitiveEntries.Remove(entry);
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated cognitive result for student ID {StudentId}.", dto.StudentId);
                return existing;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex.Message);
                throw; // Will be handled in controller
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating cognitive result with ID {Id}.", dto.Id);
                throw;
            }
        }


        public async Task<bool> DeleteResultAsync(int id)
        {
            try
            {
                var entity = await _context.SpcStudentProgressResultCognitives
                                           .FirstOrDefaultAsync(r => r.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("Cognitive result with ID {Id} not found for deletion.", id);
                    return false;
                }

                entity.IsDeleted = true;

                _context.SpcStudentProgressResultCognitives.Update(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Marked cognitive result with ID {Id} as deleted.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while marking cognitive result ID {Id} as deleted.", id);
                throw;
            }
        }
        public Task<bool> ExistsAsync(int studentId, int yearId)
        {
            return _context.SpcStudentProgressResultCognitives
                .AnyAsync(x => x.StudentId == studentId && x.AcademicYear == yearId && !x.IsDeleted);
        }

    }
}
