using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO;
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
    public class SpcResultCompetencyRepository : ISpcResultCompetencyInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpcResultCompetencyRepository> _logger;

        public SpcResultCompetencyRepository(ApplicationDbContext context, ILogger<SpcResultCompetencyRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SpcStudentProgressResultCompetency> CreateResultAsync(SpcStudentProgressResultCompetency entity)
        {
            await _context.SpcStudentProgressResultCompetencies.AddAsync(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Competency result created for student {StudentId}", entity.StudentId);
            return entity;
        }

        public async Task<List<SpcStudentProgressResultCompetency>> GetResultsAsync(int studentId, int academicYearId)
        {
            try
            {
                var results = await _context.SpcStudentProgressResultCompetencies
                                            .Include(r => r.Student)
                                            .Include(r => r.Teacher)
                                            .Include(r => r.Class)
                                            .Include(r => r.Division)
                                            .Include(r => r.SpcStudentProgressResultCompetencyItems)
                                            .ThenInclude(re => re.Entries)
                                            .ThenInclude(re => re.Grade)
                                            .Include(r => r.SpcStudentProgressResultCompetencyItems)
                                            .ThenInclude(re => re.Entries)
                                            .ThenInclude(re => re.Term)
                                            .Include(r => r.SpcStudentProgressResultCompetencyItems)
                                            .ThenInclude(re => re.Item)
                                            .ThenInclude(i => i.SubSection)
                                            .ThenInclude(sc => sc.Section)
                                            .Where(r => r.StudentId == studentId && r.AcademicYear == academicYearId && !r.IsDeleted)
                                            .ToListAsync();

                _logger.LogInformation("Fetched {Count} competency results for student ID {StudentId}.", results.Count, studentId);
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching competency results for student ID {StudentId}.", studentId);
                throw;
            }
        }

        public async Task<SpcStudentProgressResultCompetency?> UpdateResultAsync(UpdateSpcResultCompetencyDto dto)
        {
            try
            {
                // 1️⃣ Check if published
                bool isPublished = await _context.SpcStudentProgressResultPublications
                    .AnyAsync(p => p.CompetencyResultId == dto.Id);

                if (isPublished)
                {
                    _logger.LogWarning("Attempted update for published competency result ID {Id}.", dto.Id);
                    throw new InvalidOperationException("This competency result has already been published and cannot be updated.");
                }

                var existing = await _context.SpcStudentProgressResultCompetencies
                    .Include(r => r.SpcStudentProgressResultCompetencyItems)
                        .ThenInclude(i => i.Entries)
                    .FirstOrDefaultAsync(r => r.Id == dto.Id && !r.IsDeleted);

                if (existing == null)
                {
                    _logger.LogWarning("Competency result with ID {Id} not found for update.", dto.Id);
                    return null;
                }

                // Update top-level fields
                SpcResultCompetencyMapper.ToUpdateDto(dto, existing);

                // ---- Fix 1: Track updated items by ItemId (not DB Id) ----
                var updatedItemIds = new HashSet<int>(dto.CompetencyEntries.Select(x => x.ItemId));

                foreach (var itemDto in dto.CompetencyEntries)
                {
                    var existingItem = existing.SpcStudentProgressResultCompetencyItems
                        .FirstOrDefault(i => i.ItemId == itemDto.ItemId);

                    if (existingItem == null)
                    {
                        // New item
                        existingItem = new SpcStudentProgressResultCompetencyItem
                        {
                            ItemId = itemDto.ItemId,
                            Entries = itemDto.TermGrades.Select(tg => new SpcStudentProgressResultCompetencyEntry
                            {
                                TermId = tg.TermId,
                                GradeId = tg.GradeId
                            }).ToList()
                        };
                        existing.SpcStudentProgressResultCompetencyItems.Add(existingItem);
                    }
                    else
                    {
                        // Update existing item
                        existingItem.ItemId = itemDto.ItemId;

                        // ---- Fix 2: Track updated entries by TermId ----
                        var updatedTermIds = new HashSet<int>(itemDto.TermGrades.Select(tg => tg.TermId));

                        foreach (var entryDto in itemDto.TermGrades)
                        {
                            var existingEntry = existingItem.Entries
                                .FirstOrDefault(e => e.Id == entryDto.Id && entryDto.Id > 0)
                                ?? existingItem.Entries.FirstOrDefault(e => e.TermId == entryDto.TermId);

                            if (existingEntry != null)
                            {
                                // Update existing entry
                                existingEntry.TermId = entryDto.TermId;
                                existingEntry.GradeId = entryDto.GradeId;
                            }
                            else
                            {
                                // New entry
                                existingItem.Entries.Add(new SpcStudentProgressResultCompetencyEntry
                                {
                                    TermId = entryDto.TermId,
                                    GradeId = entryDto.GradeId
                                });
                            }
                        }

                        // Remove entries not in payload
                        var entriesToRemove = existingItem.Entries
                            .Where(e => !updatedTermIds.Contains(e.TermId))
                            .ToList();

                        foreach (var entry in entriesToRemove)
                        {
                            _context.SpcStudentProgressResultCompetencyEntries.Remove(entry);
                        }
                    }
                }

                // Remove items not in payload
                var itemsToRemove = existing.SpcStudentProgressResultCompetencyItems
                    .Where(i => !updatedItemIds.Contains(i.ItemId))
                    .ToList();

                foreach (var item in itemsToRemove)
                {
                    _context.SpcStudentProgressResultCompetencyItems.Remove(item);
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Updated competency result for student ID {StudentId}.", dto.StudentId);

                return existing;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating competency result with ID {Id}.", dto.Id);
                throw;
            }
        }




        public async Task<bool> DeleteResultAsync(int id)
        {
            try
            {
                var entity = await _context.SpcStudentProgressResultCompetencies
                                           .FirstOrDefaultAsync(r => r.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("Competency result with ID {Id} not found for deletion.", id);
                    return false;
                }

                entity.IsDeleted = true;

                _context.SpcStudentProgressResultCompetencies.Update(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Marked competency result with ID {Id} as deleted.", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while marking competency result ID {Id} as deleted.", id);
                throw;
            }
        }
        public Task<bool> ExistsAsync(int studentId, int yearId)
        {
            return _context.SpcStudentProgressResultCompetencies
                .AnyAsync(x => x.StudentId == studentId && x.AcademicYear == yearId && !x.IsDeleted);
        }
    }
}
