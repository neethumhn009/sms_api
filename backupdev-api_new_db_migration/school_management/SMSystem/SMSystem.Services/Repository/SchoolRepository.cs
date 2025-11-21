using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Diagnostics;

namespace SMSystem.Services.Repository
{

    public class SchoolRepository : ISchool
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<SchoolRepository> _logger;
        private static readonly TimeSpan CacheExpiry = TimeSpan.FromMinutes(5);

        public SchoolRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<SchoolRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<School?> DeleteSchool(int Id)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("Starting school deletion process for SchoolId: {SchoolId}", Id);
            
            try
            {
                var result = await _context.Schools.FirstOrDefaultAsync(s => s.Id == Id);
                if (result == null)
                {
                    _logger.LogWarning("School not found for deletion - SchoolId: {SchoolId}", Id);
                    return null;
                }

                _logger.LogInformation("Deleting school - SchoolId: {SchoolId}, SchoolName: {SchoolName}", Id, result.SchoolName);
                
                // Use transaction for database operations
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.Remove(result);
                    await _context.SaveChangesAsync();
                    
                    // Commit transaction first
                    await transaction.CommitAsync();
                    
                    _logger.LogDebug("Database transaction committed successfully for school deletion - SchoolId: {SchoolId}", Id);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }

                // Invalidate cache AFTER successful transaction
                InvalidateSchoolCache(Id);
                
                stopwatch.Stop();
                _logger.LogInformation("School deleted successfully - SchoolId: {SchoolId}, ExecutionTime: {ElapsedMs}ms", Id, stopwatch.ElapsedMilliseconds);
                
                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error deleting school - SchoolId: {SchoolId}, ExecutionTime: {ElapsedMs}ms", Id, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }

        public async Task<School?> GetSchoolDetails(int Id)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogDebug("Retrieving school details for SchoolId: {SchoolId}", Id);
            
            try
            {
                var result = await _context.Schools.FirstOrDefaultAsync(s => s.Id == Id);
                stopwatch.Stop();
                
                if (result == null)
                {
                    _logger.LogWarning("School not found - SchoolId: {SchoolId}, ExecutionTime: {ElapsedMs}ms", Id, stopwatch.ElapsedMilliseconds);
                    return null;
                }

                _logger.LogInformation("School details retrieved successfully - SchoolId: {SchoolId}, SchoolName: {SchoolName}, ExecutionTime: {ElapsedMs}ms", 
                    Id, result.SchoolName, stopwatch.ElapsedMilliseconds);
                
                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error retrieving school details - SchoolId: {SchoolId}, ExecutionTime: {ElapsedMs}ms", Id, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }

        public async Task<School> RegisterSchoolAsync(School school)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("Starting school registration process for SchoolName: {SchoolName}", school?.SchoolName);
            
            try
            {
                if (school == null)
                {
                    _logger.LogError("School registration failed - null school object provided");
                    throw new ArgumentNullException(nameof(school));
                }
                
                // Use transaction for database operations only
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    await _context.Schools.AddAsync(school);
                    await _context.SaveChangesAsync();
                    
                    // Commit transaction first
                    await transaction.CommitAsync();
                    
                    _logger.LogDebug("Database transaction committed successfully for SchoolId: {SchoolId}", school.Id);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }

                // Cache operations AFTER successful transaction
                var registerdSchool = await _context.Schools.FindAsync(school.Id);
                if (registerdSchool == null)
                {
                    _logger.LogError("School registration failed - unable to retrieve registered school with Id: {SchoolId}", school.Id);
                    return null!;
                }

                // Cache the new school as existing - safe to do after transaction
                var cacheKey = $"school_exists_{school.Id}";
                _cache.Set(cacheKey, true, CacheExpiry);
                _logger.LogDebug("School cached after successful registration - SchoolId: {SchoolId}, CacheKey: {CacheKey}", school.Id, cacheKey);
                
                stopwatch.Stop();
                _logger.LogInformation("School registered successfully - SchoolId: {SchoolId}, SchoolName: {SchoolName}, ExecutionTime: {ElapsedMs}ms", 
                    registerdSchool.Id, registerdSchool.SchoolName, stopwatch.ElapsedMilliseconds);

                return registerdSchool;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error registering school - SchoolName: {SchoolName}, ExecutionTime: {ElapsedMs}ms", school?.SchoolName, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }

        public async Task<ApiResult<bool>> SchoolExistsAsync(int Id)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogDebug("Checking school existence for SchoolId: {SchoolId}", Id);

            try
            {
                // Check cache first for ultra-fast response
                var cacheKey = $"school_exists_{Id}";
                if (_cache.TryGetValue(cacheKey, out bool cachedExists))
                {
                    stopwatch.Stop();
                    _logger.LogDebug("School existence check served from cache - SchoolId: {SchoolId}, Exists: {Exists}, ExecutionTime: {ElapsedMs}ms", 
                        Id, cachedExists, stopwatch.ElapsedMilliseconds);
                    
                    return new ApiResult<bool>
                    {
                        Success = true,
                        Message = cachedExists ? "School exists (cached)" : "School not found (cached)",
                        Data = cachedExists,
                        StatusCode = "200"
                    };
                }

                _logger.LogDebug("Cache miss - executing database query for SchoolId: {SchoolId}", Id);
                
                // Optimized query - only select the ID field and use AsNoTracking for maximum performance
                var exists = await _context.Schools
                    .AsNoTracking()
                    .Where(s => s.Id == Id)
                    .Select(s => s.Id)
                    .AnyAsync();

                // Cache the result for 5 minutes
                _cache.Set(cacheKey, exists, CacheExpiry);

                stopwatch.Stop();
                
                _logger.LogInformation("School existence check completed - SchoolId: {SchoolId}, Exists: {Exists}, ExecutionTime: {ElapsedMs}ms, Source: Database", 
                    Id, exists, stopwatch.ElapsedMilliseconds);

                return new ApiResult<bool>
                {
                    Success = true,
                    Message = exists ? $"School exists (query: {stopwatch.ElapsedMilliseconds}ms)" : $"School not found (query: {stopwatch.ElapsedMilliseconds}ms)",
                    Data = exists,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error checking school existence - SchoolId: {SchoolId}, ExecutionTime: {ElapsedMs}ms", Id, stopwatch.ElapsedMilliseconds);
                
                return new ApiResult<bool>
                {
                    Success = false,
                    Message = $"Error checking school existence (query: {stopwatch.ElapsedMilliseconds}ms)",
                    Data = false,
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        public async Task<School?> UpdateSchool(int Id, School school)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("Starting school update process for SchoolId: {SchoolId}", Id);
            
            try
            {
                var existingSchool = await _context.Schools.FirstOrDefaultAsync(s => s.Id == Id);
                if (existingSchool == null)
                {
                    _logger.LogWarning("School not found for update - SchoolId: {SchoolId}", Id);
                    return null;
                }
                
                _logger.LogDebug("Updating school details - SchoolId: {SchoolId}, CurrentName: {CurrentName}, NewName: {NewName}", 
                    Id, existingSchool.SchoolName, school.SchoolName);

            existingSchool.SchoolName = school.SchoolName;
            existingSchool.Email = school.Email;
            existingSchool.MobileNumber = school.MobileNumber;
            existingSchool.City = school.City;
            existingSchool.State = school.State;
            existingSchool.Address = school.Address;
            existingSchool.Weekends = school.Weekends;
            existingSchool.country = school.country;
            existingSchool.PinCode = school.PinCode;
            existingSchool.Logo = school.Logo ?? existingSchool.Logo;
            existingSchool.AdmissionNumberPrefix = school.AdmissionNumberPrefix;
            existingSchool.AdmissionStartingNumber = school.AdmissionStartingNumber;
            existingSchool.StudentPrefix = school.StudentPrefix;
            existingSchool.TeacherPrefix = school.TeacherPrefix;
            existingSchool.StaffPrefix = school.StaffPrefix;
            existingSchool.NumberOfDigit = school.NumberOfDigit;
            existingSchool.StudentStartingNumber = school.StudentStartingNumber;
            existingSchool.TeacherStartingNumber = school.TeacherStartingNumber;
            existingSchool.StaffStartingNumber = school.StaffStartingNumber;
            existingSchool.GeoMethod = school.GeoMethod;
            existingSchool.Latitude = school.Latitude;
            existingSchool.Longitude = school.Longitude;
            existingSchool.country = school.country;
            existingSchool.PinCode = school.PinCode;
            existingSchool.Weekends = school.Weekends;
            existingSchool.principalEmail = school.principalEmail;
            existingSchool.principalphone = school.principalphone;
            existingSchool.principalname = school.principalname;
            existingSchool.principallastname = school.principallastname;
            existingSchool.schoolfound = school.schoolfound;
            existingSchool.schooltype = school.schooltype;
            existingSchool.curriculum = school.curriculum;
            existingSchool.currentenrollment = school.currentenrollment;
            existingSchool.schoolwebsite = school.schoolwebsite;
            existingSchool.lowestgradeoffered = school.lowestgradeoffered;
            existingSchool.highestgradeoffered = school.highestgradeoffered;
            existingSchool.studentcapacity = school.studentcapacity;
            existingSchool.Numberofteachers = school.Numberofteachers;

                // Use transaction for database operations ONLY
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    await _context.SaveChangesAsync();
                    
                    // Commit transaction first
                    await transaction.CommitAsync();
                    
                    _logger.LogDebug("Database transaction committed successfully for school update - SchoolId: {SchoolId}", Id);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    _logger.LogError("Transaction rolled back for school update - SchoolId: {SchoolId}", Id);
                    throw;
                }

                // Cache operations AFTER successful transaction
                InvalidateSchoolCache(Id);
                
                stopwatch.Stop();
                _logger.LogInformation("School updated successfully - SchoolId: {SchoolId}, SchoolName: {SchoolName}, ExecutionTime: {ElapsedMs}ms", 
                    Id, existingSchool.SchoolName, stopwatch.ElapsedMilliseconds);

                return existingSchool;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error updating school - SchoolId: {SchoolId}, ExecutionTime: {ElapsedMs}ms", Id, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }

        /// <summary>
        /// Invalidates the cache for a specific school
        /// </summary>
        private void InvalidateSchoolCache(int schoolId)
        {
            var cacheKey = $"school_exists_{schoolId}";
            _cache.Remove(cacheKey);
            _logger.LogDebug("Cache invalidated for SchoolId: {SchoolId}, CacheKey: {CacheKey}", schoolId, cacheKey);
        }

    }
}


