using SMSystem.Services.Interfaces;
using SMSystem.Entity.DatabaseContext;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.Security;
using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Services.Repository.Utility;
using System.Linq;
using SMSystem.Services.Service.Utility;

namespace SMSystem.Services.Repository
{
    public class ParentRepository : IParentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ILogger<ParentRepository> _logger;
        private readonly IMemoryCache _cache;
        private readonly StudentHelper _studentHelper;

        public ParentRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager, IMemoryCache cache, ILogger<ParentRepository> logger, StudentHelper studentHelper)
        {
            _context = context;
            _userManager = userManager;
            _cache = cache;
            _logger = logger;
            _studentHelper = studentHelper;
        }
        public async Task<List<ParentListDTO>> GetAllParentsAsync(int schoolId)
        {
            if (schoolId <= 0)

                throw new ArgumentException("Invalid School Id");

            var cacheKey = $"Parents_{schoolId}";

            if (_cache.TryGetValue(cacheKey, out List<ParentListDTO> cachedParents))
            {
                _logger.LogInformation("Cache hit for SchoolId={SchoolId}, Count={Count}", schoolId, cachedParents.Count);

                return cachedParents;
            }
            var startTime = DateTime.Now;
            _logger.LogInformation("Query Start: {StartTime} - Fetching parents for SchoolId={SchoolId}", startTime, schoolId);
            Console.WriteLine($"[QUERY START] {startTime:HH:mm:ss.fff} - Fetching parents for SchoolId={schoolId}");

            var parents = await _userManager.Users
                .OfType<Parent>()
                .Where(p => p.SchoolId == schoolId &&
                            p.ParentStudents.Any(ps => ps.Student != null && !ps.Student.IsDeleted))
                .Select(p => new ParentListDTO
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    MiddleName = p.MiddleName,
                    LastName = p.LastName,
                    Email = p.Email,
                    PhoneNumber = p.PhoneNumber,
                    AlternatePhoneNumber = p.AlternatePhoneNumber,
                    Relationship = p.Relationship,
                    isParentLoginRequired = p.isParentLoginRequired,

                    Children = p.ParentStudents
                        .Where(ps => ps.Student != null && !ps.Student.IsDeleted)
                        .Select(ps => new StudentDTO
                        {
                            StudentId = ps.Student.StudentId,
                            Name = ps.Student.FirstName + " " + ps.Student.MiddelName + " " + ps.Student.LastName,
                            Class = ps.Student.Class.Name,
                            Division = ps.Student.Division.Name
                        }).ToList()
                })
                .ToListAsync();
            var endTime = DateTime.Now;
            var duration = endTime - startTime;

            Console.WriteLine($"[QUERY END]   {endTime:HH:mm:ss.fff} - Completed fetching parents");
            Console.WriteLine($"[DURATION]   {duration.TotalMilliseconds} ms ({duration.TotalSeconds:F2} sec)");
            Console.WriteLine($"[RESULT]     Found {parents.Count} parents");


            if (parents.Any())
                _cache.Set(cacheKey, parents, TimeSpan.FromMinutes(1));

            return parents;
        }

        public async Task<ApiResult<string>> SendBulkCredentialAsync(int schoolId, CancellationToken cancellationToken)
        {
            try
            {
                if (schoolId <= 0)
                    throw new ArgumentException("Invalid School Id");

                _logger.LogInformation("Starting bulk credential email process for SchoolId={SchoolId}", schoolId);

                // Get school information
                var school = await _context.Schools
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);

                if (school == null)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        StatusCode = "404",
                        Message = "Institution not found. Please verify the school identifier and try again.",
                        Data = null
                    };
                }

                // Get all parent-student data that need credentials
                var parentStudentDataRaw = await _context.ParentStudents
                    .AsNoTracking()
                    .Include(ps => ps.Student)
                        .ThenInclude(s => s.Class)
                    .Include(ps => ps.Student)
                        .ThenInclude(s => s.Division)
                    .Include(ps => ps.Parent)
                    .Where(ps => ps.Student.SchoolId == schoolId &&
                                !ps.Student.IsDeleted &&
                                ps.Parent.isParentLoginRequired == true &&
                                !ps.Parent.IsDeleted &&
                                !string.IsNullOrEmpty(ps.Parent.Email))
                    .ToListAsync(cancellationToken);

                if (!parentStudentDataRaw.Any())
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        StatusCode = "404",
                        Message = "Operation completed. No parent accounts found requiring credential distribution for the specified school.",
                        Data = null
                    };
                }

                // 🔑 GROUP BY PARENT EMAIL to handle siblings with same parent
                var parentGroupedData = parentStudentDataRaw
                    .GroupBy(ps => ps.Parent.Email.ToLower()) // Group by email (case-insensitive)
                    .Select(group =>
                    {
                        var firstEntry = group.First();

                        var allStudents = group.Select(ps => ps.Student).OrderBy(s => s.StudentId).ToList();

                        // Use the FIRST student's ID for consistent password generation
                        var primaryStudent = allStudents[0];

                        return new
                        {
                            Parent = firstEntry.Parent,
                            Students = allStudents,
                            PrimaryStudent = primaryStudent,
                            TempPassword = PasswordGenerator.GeneratePassword()
                        };
                    })
                    .ToList();

                _logger.LogInformation("Found {ParentCount} unique parents with {TotalStudents} students (from {RawRecords} parent-student relationships)",
                    parentGroupedData.Count, parentStudentDataRaw.Count, parentStudentDataRaw.Count);

                // Process bulk emails with batching and rate limiting
                const int batchSize = 50;
                const int delayBetweenBatches = 2000; // 2 seconds between batches

                int successCount = 0;
                int failureCount = 0;
                var failedEmails = new List<string>();

                var batches = parentGroupedData.Chunk(batchSize);

                foreach (var batch in batches)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    // Process emails sequentially to avoid DbContext concurrency issues
                    foreach (var parentData in batch)
                    {
                        if (cancellationToken.IsCancellationRequested)
                            break;

                        try
                        {
                            _logger.LogInformation("Attempting to send email to {Email} for {ChildCount} children",
                                parentData.Parent.Email, parentData.Students.Count);

                            // 🔑 Update parent password in database BEFORE sending email
                            try
                            {
                                // Fetch fresh parent entity from UserManager to avoid tracking conflicts
                                var trackedParent = await _userManager.FindByEmailAsync(parentData.Parent.Email);
                                if (trackedParent == null)
                                {
                                    _logger.LogError("Parent not found in UserManager for {Email}", parentData.Parent.Email);
                                    await LogEmailStatusAsync(parentData.Parent.Email, school.Email, "Parent Not Found", false, "Parent user not found in database");
                                    
                                    failureCount++;
                                    failedEmails.Add($"{parentData.Parent.Email} ({parentData.Students.Count} children)");
                                    continue; // Skip to next parent
                                }

                                // Remove existing password
                                var removeResult = await _userManager.RemovePasswordAsync(trackedParent);
                                if (!removeResult.Succeeded)
                                {
                                    _logger.LogWarning("Failed to remove existing password for {Email}: {Errors}", 
                                        parentData.Parent.Email, string.Join(", ", removeResult.Errors.Select(e => e.Description)));
                                }

                                // Add new password
                                var addResult = await _userManager.AddPasswordAsync(trackedParent, parentData.TempPassword);
                                if (!addResult.Succeeded)
                                {
                                    var errorMessage = string.Join(", ", addResult.Errors.Select(e => e.Description));
                                    _logger.LogError("Failed to set new password for {Email}: {Errors}", 
                                        parentData.Parent.Email, errorMessage);
                                    
                                    await LogEmailStatusAsync(parentData.Parent.Email, school.Email, "Password Update Failed", false, errorMessage);
                                    
                                    failureCount++;
                                    failedEmails.Add($"{parentData.Parent.Email} ({parentData.Students.Count} children)");
                                    continue; // Skip to next parent
                                }

                                _logger.LogInformation("✅ Password updated successfully for {Email}", parentData.Parent.Email);
                            }
                            catch (Exception pwEx)
                            {
                                _logger.LogError(pwEx, "Exception during password update for {Email}", parentData.Parent.Email);
                                await LogEmailStatusAsync(parentData.Parent.Email, school.Email, "Password Update Exception", false, pwEx.Message);
                                
                                failureCount++;
                                failedEmails.Add($"{parentData.Parent.Email} ({parentData.Students.Count} children)");
                                continue; // Skip to next parent
                            }

                            // �🚀 Use the new bulk email method
                            var result = await _studentHelper.SendBulkWelcomeEmailAsync(
                                parentData.Parent,
                                parentData.Students,
                                school,
                                parentData.TempPassword);

                            // Log email attempt to database with children count
                            var description = parentData.Students.Count > 1
                                ? $"Bulk Credential Email ({parentData.Students.Count} children)"
                                : "Bulk Credential Email (1 child)";

                            await LogEmailStatusAsync(parentData.Parent.Email, school.Email, description, result.success, result.message);

                            if (result.success)
                            {
                                _logger.LogInformation("✅ Email sent successfully to {Email}", parentData.Parent.Email);
                                successCount++;
                            }
                            else
                            {
                                _logger.LogError("❌ Email failed to {Email}: {Message}", parentData.Parent.Email, result.message);
                                failureCount++;
                                failedEmails.Add($"{parentData.Parent.Email} ({parentData.Students.Count} children)");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to send email to {Email}", parentData.Parent.Email);
                            await LogEmailStatusAsync(parentData.Parent.Email, school.Email, "Bulk Credential Email", false, ex.Message);
                            failureCount++;
                            failedEmails.Add($"{parentData.Parent.Email} ({parentData.Students.Count} children)");
                        }
                    }

                    _logger.LogInformation("Batch completed. Success: {SuccessCount}, Failed: {FailureCount}",
                        successCount, failureCount);

                    // Rate limiting delay between batches
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    await Task.Delay(delayBetweenBatches, cancellationToken);
                }

                var totalStudents = parentGroupedData.Sum(p => p.Students.Count);
                var summary = $"Bulk credential email distribution completed successfully. Total unique parent accounts: {parentGroupedData.Count}, Total students covered: {totalStudents}, Successful deliveries: {successCount}, Failed deliveries: {failureCount}";

                if (failedEmails.Any())
                {
                    var failedList = string.Join(", ", failedEmails.Take(3));
                    if (failedEmails.Count > 3)
                        failedList += $" and {failedEmails.Count - 3} additional";
                    summary += $". Failed recipients: {failedList}";
                }

                _logger.LogInformation("Bulk credential email distribution completed: {Summary}", summary);

                return new ApiResult<string>
                {
                    Success = successCount > 0,
                    StatusCode = successCount > 0 ? "200" : "400",
                    Message = summary,
                    Data = $"Distribution Summary - Parent Accounts: {parentGroupedData.Count}, Student Coverage: {totalStudents}, Successful: {successCount}, Failed: {failureCount}"
                };
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "Bulk email operation was cancelled for SchoolId={SchoolId}", schoolId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during bulk email process for SchoolId={SchoolId}", schoolId);
                return new ApiResult<string>
                {
                    Success = false,
                    StatusCode = "500",
                    Message = $"System encountered an error while processing bulk credential distribution: {ex.Message}",
                    Data = null
                };
            }
        }

        private async Task LogEmailStatusAsync(string toEmail, string fromEmail, string description, bool isSuccess, string? errorMessage)
        {
            if (!isSuccess)
            {
                _logger.LogError("Error Message: {ErrorMessage}, ToEmail: {ToEmail}", errorMessage, toEmail);
            }

            try
            {
                // Use direct SQL with retry logic to handle concurrent operations
                var sql = """
                    INSERT INTO EmailServiceLogs (Role, FromEmail, ToEmail, Description, IsSent, IsFail, SendAt)
                    VALUES (@role, @fromEmail, @toEmail, @description, @isSent, @isFail, @sendAt)
                    """;

                var maxRetries = 3;
                var retryCount = 0;

                while (retryCount < maxRetries)
                {
                    try
                    {
                        await _context.Database.ExecuteSqlRawAsync(sql,
                            new Microsoft.Data.SqlClient.SqlParameter("@role", "Parent"),
                            new Microsoft.Data.SqlClient.SqlParameter("@fromEmail", fromEmail ?? ""),
                            new Microsoft.Data.SqlClient.SqlParameter("@toEmail", toEmail ?? ""),
                            new Microsoft.Data.SqlClient.SqlParameter("@description", description ?? ""),
                            new Microsoft.Data.SqlClient.SqlParameter("@isSent", isSuccess),
                            new Microsoft.Data.SqlClient.SqlParameter("@isFail", !isSuccess),
                            new Microsoft.Data.SqlClient.SqlParameter("@sendAt", DateTime.UtcNow));

                        // Success - exit retry loop
                        break;
                    }
                    catch (Microsoft.Data.SqlClient.SqlException sqlEx) when (sqlEx.Number == 2 || sqlEx.Number == -2) // Timeout or connection issues
                    {
                        retryCount++;
                        if (retryCount >= maxRetries)
                        {
                            _logger.LogError(sqlEx, "Failed to log email status after {Retries} retries for {Email}", maxRetries, toEmail);
                            throw;
                        }

                        // Wait before retry
                        await Task.Delay(100 * retryCount);
                    }
                    catch (InvalidOperationException invEx) when (invEx.Message.Contains("concurrent") || invEx.Message.Contains("collection"))
                    {
                        retryCount++;
                        if (retryCount >= maxRetries)
                        {
                            _logger.LogError(invEx, "Failed to log email status due to concurrency after {Retries} retries for {Email}", maxRetries, toEmail);

                            // As a last resort, try using a separate context instance
                            await LogEmailWithSeparateContextAsync(toEmail, fromEmail, description, isSuccess);
                            break;
                        }

                        // Wait before retry
                        await Task.Delay(200 * retryCount);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log email status for {Email}", toEmail);
                // Don't throw - logging failure shouldn't stop the email process
            }
        }

        private async Task LogEmailWithSeparateContextAsync(string toEmail, string fromEmail, string description, bool isSuccess)
        {
            try
            {
                // Create a completely separate context to avoid any concurrency issues
                var connectionString = _context.Database.GetConnectionString();
                using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                await connection.OpenAsync();

                using var command = new Microsoft.Data.SqlClient.SqlCommand("""
                    INSERT INTO EmailServiceLogs (Role, FromEmail, ToEmail, Description, IsSent, IsFail, SendAt)
                    VALUES (@role, @fromEmail, @toEmail, @description, @isSent, @isFail, @sendAt)
                    """, connection);

                command.Parameters.AddWithValue("@role", "Parent");
                command.Parameters.AddWithValue("@fromEmail", fromEmail ?? "");
                command.Parameters.AddWithValue("@toEmail", toEmail ?? "");
                command.Parameters.AddWithValue("@description", description ?? "");
                command.Parameters.AddWithValue("@isSent", isSuccess);
                command.Parameters.AddWithValue("@isFail", !isSuccess);
                command.Parameters.AddWithValue("@sendAt", DateTime.UtcNow);

                await command.ExecuteNonQueryAsync();
                _logger.LogInformation("Successfully logged email status using separate connection for {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Final fallback logging also failed for {Email}", toEmail);
                // Even if logging fails completely, don't throw - the email process should continue
            }
        }
    }
}
