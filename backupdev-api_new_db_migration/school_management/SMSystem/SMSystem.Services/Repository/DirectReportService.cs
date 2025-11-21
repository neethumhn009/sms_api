using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DirectReportDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class DirectReportService : IDirectReportService
    {
        private readonly ApplicationDbContext _context;

        public DirectReportService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<ApiResult<IEnumerable<DirectReportDto>>> GetAllAsync()
        {
            try
            {
                var directReports = await _context.DirectReports
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                // Get user details and manager information for each direct report - ONLY ACTIVE USERS
                var userIds = directReports.Where(dr => dr.UserId.HasValue).Select(dr => dr.UserId.Value).ToList();
                var userIdStrings = userIds.Select(id => id.ToString()).ToList();
                var users = await _context.Users
                    .AsNoTracking()
                    .Where(u => userIdStrings.Contains(u.Id) && u.Status == UserStatus.Active)
                    .ToListAsync();

                // Filter direct reports to only include those with active users
                var activeUserIds = users.Select(u => Guid.Parse(u.Id)).ToList();
                var filteredDirectReports = directReports.Where(dr => dr.UserId.HasValue && activeUserIds.Contains(dr.UserId.Value)).ToList();

                var reportingManagers = await _context.ReportingManagers
                    .AsNoTracking()
                    .Where(rm => activeUserIds.Contains(rm.EmployeeId))
                    .ToListAsync();

                var managerIds = reportingManagers.Select(rm => rm.ManagerId).Distinct().ToList();
                var managerIdStrings = managerIds.Select(id => id.ToString()).ToList();
                var managers = await _context.Users
                    .AsNoTracking()
                    .Where(u => managerIdStrings.Contains(u.Id))
                    .ToListAsync();

                var result = filteredDirectReports.Select(dr => MapToDto(dr, users, reportingManagers, managers));

                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = true,
                    Data = result,
                    Message = "Active direct reports retrieved successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = false,
                    Message = "Failed to retrieve direct reports",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<IEnumerable<DirectReportDto>>> GetByAdminAsync(Guid adminId)
        {
            try
            {
                if (adminId == Guid.Empty)
                {
                    return new ApiResult<IEnumerable<DirectReportDto>>
                    {
                        Success = false,
                        Message = "Invalid admin ID",
                        StatusCode = "400"
                    };
                }

                var directReports = await _context.DirectReports
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .Where(x => x.AdminId == adminId)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                // Get user details and manager information - ONLY ACTIVE USERS
                var userIds = directReports.Where(dr => dr.UserId.HasValue).Select(dr => dr.UserId.Value).ToList();
                var userIdStrings = userIds.Select(id => id.ToString()).ToList();
                var users = await _context.Users
                    .AsNoTracking()
                    .Where(u => userIdStrings.Contains(u.Id) && u.Status == UserStatus.Active)
                    .ToListAsync();

                // Filter direct reports to only include those with active users
                var activeUserIds = users.Select(u => Guid.Parse(u.Id)).ToList();
                var filteredDirectReports = directReports.Where(dr => dr.UserId.HasValue && activeUserIds.Contains(dr.UserId.Value)).ToList();

                var reportingManagers = await _context.ReportingManagers
                    .AsNoTracking()
                    .Where(rm => activeUserIds.Contains(rm.EmployeeId))
                    .ToListAsync();

                var managerIds = reportingManagers.Select(rm => rm.ManagerId).Distinct().ToList();
                var managerIdStrings = managerIds.Select(id => id.ToString()).ToList();
                var managers = await _context.Users
                    .AsNoTracking()
                    .Where(u => managerIdStrings.Contains(u.Id))
                    .ToListAsync();

                var result = filteredDirectReports.Select(dr => MapToDto(dr, users, reportingManagers, managers));

                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = true,
                    Data = result,
                    Message = "Active direct reports retrieved successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = false,
                    Message = "Failed to retrieve direct reports by admin",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<IEnumerable<DirectReportDto>>> GetByUserAsync(Guid userId)
        {
            try
            {
                if (userId == Guid.Empty)
                {
                    return new ApiResult<IEnumerable<DirectReportDto>>
                    {
                        Success = false,
                        Message = "Invalid user ID",
                        StatusCode = "400"
                    };
                }

                var directReports = await _context.DirectReports
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .Where(x => x.UserId == userId)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                // Get user details and manager information - ONLY ACTIVE USERS
                var userIds = directReports.Where(dr => dr.UserId.HasValue).Select(dr => dr.UserId.Value).ToList();
                var userIdStrings = userIds.Select(id => id.ToString()).ToList();
                var users = await _context.Users
                    .AsNoTracking()
                    .Where(u => userIdStrings.Contains(u.Id) && u.Status == UserStatus.Active)
                    .ToListAsync();

                // Filter direct reports to only include those with active users
                var activeUserIds = users.Select(u => Guid.Parse(u.Id)).ToList();
                var filteredDirectReports = directReports.Where(dr => dr.UserId.HasValue && activeUserIds.Contains(dr.UserId.Value)).ToList();

                var reportingManagers = await _context.ReportingManagers
                    .AsNoTracking()
                    .Where(rm => activeUserIds.Contains(rm.EmployeeId))
                    .ToListAsync();

                var managerIds = reportingManagers.Select(rm => rm.ManagerId).Distinct().ToList();
                var managerIdStrings = managerIds.Select(id => id.ToString()).ToList();
                var managers = await _context.Users
                    .AsNoTracking()
                    .Where(u => managerIdStrings.Contains(u.Id))
                    .ToListAsync();

                var result = filteredDirectReports.Select(dr => MapToDto(dr, users, reportingManagers, managers));

                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = true,
                    Data = result,
                    Message = "Active direct reports retrieved successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = false,
                    Message = "Failed to retrieve direct reports by user",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<DirectReportDto?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResult<DirectReportDto?>
                    {
                        Success = false,
                        Message = "Invalid ID",
                        StatusCode = "400"
                    };
                }

                var directReport = await _context.DirectReports
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (directReport == null)
                {
                    return new ApiResult<DirectReportDto?>
                    {
                        Success = false,
                        Message = "Direct report not found",
                        StatusCode = "404"
                    };
                }

                // Get user details and manager information - ONLY ACTIVE USERS
                var user = directReport.UserId.HasValue ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == directReport.UserId.Value.ToString() && u.Status == UserStatus.Active) : null;

                // If the user is not active, return not found
                if (directReport.UserId.HasValue && user == null)
                {
                    return new ApiResult<DirectReportDto?>
                    {
                        Success = false,
                        Message = "Direct report user is not active",
                        StatusCode = "404"
                    };
                }

                var reportingManager = directReport.UserId.HasValue ? await _context.ReportingManagers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(rm => rm.EmployeeId == directReport.UserId.Value) : null;

                var manager = reportingManager != null ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == reportingManager.ManagerId.ToString()) : null;

                return new ApiResult<DirectReportDto?>
                {
                    Success = true,
                    Data = MapToDto(directReport, user != null ? new[] { user } : new SMSystem.Entity.Security.Applicationuser[0],
                                  reportingManager != null ? new[] { reportingManager } : new ReportingManager[0],
                                  manager != null ? new[] { manager } : new SMSystem.Entity.Security.Applicationuser[0]),
                    Message = "Active direct report retrieved successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<DirectReportDto?>
                {
                    Success = false,
                    Message = "Failed to retrieve direct report",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<DirectReportDto>> CreateAsync(DirectReportCreateDto dto, Guid? currentManagerId = null)
        {
            try
            {
                if (dto == null)
                {
                    return new ApiResult<DirectReportDto>
                    {
                        Success = false,
                        Message = "Invalid data provided",
                        StatusCode = "400"
                    };
                }

                if (dto.UserId == Guid.Empty)
                {
                    return new ApiResult<DirectReportDto>
                    {
                        Success = false,
                        Message = "User ID is required",
                        StatusCode = "400"
                    };
                }

                // Validate that user exists and is active
                var userExists = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.Id == dto.UserId.ToString() && u.Status == UserStatus.Active).FirstOrDefaultAsync();

                if (userExists == null)
                {
                    return new ApiResult<DirectReportDto>
                    {
                        Success = false,
                        Message = "Active user not found",
                        StatusCode = "404"
                    };
                }

                // Check if the employee is active
                if (userExists.Status != UserStatus.Active)
                {
                    return new ApiResult<DirectReportDto>
                    {
                        Success = false,
                        Message = "Cannot assign inactive employee as direct report",
                        StatusCode = "400"
                    };
                }

                // CRITICAL VALIDATION: Check if there's already a reporting relationship between ManagerId and EmployeeId
                if (dto.AdminId.HasValue)
                {
                    // Check if AdminId is already a manager of the employee (UserId) in ReportingManagers table
                    var existingManagerEmployeeRelation = await _context.ReportingManagers
                        .AsNoTracking()
                        .AnyAsync(rm => rm.EmployeeId == dto.UserId && rm.ManagerId == dto.AdminId.Value);

                    if (existingManagerEmployeeRelation)
                    {
                        return new ApiResult<DirectReportDto>
                        {
                            Success = false,
                            Message = "A reporting relationship already exists between this manager and employee in the ReportingManagers table. Cannot create duplicate direct report assignment.",
                            StatusCode = "400"
                        };
                    }

                    // Check reverse: if employee (UserId) is already a manager of the AdminId
                    var reverseManagerEmployeeRelation = await _context.ReportingManagers
                        .AsNoTracking()
                        .AnyAsync(rm => rm.EmployeeId == dto.AdminId.Value && rm.ManagerId == dto.UserId);

                    if (reverseManagerEmployeeRelation)
                    {
                        return new ApiResult<DirectReportDto>
                        {
                            Success = false,
                            Message = "The employee is already a manager of this admin in the ReportingManagers table. Cannot create reverse direct report assignment.",
                            StatusCode = "400"
                        };
                    }
                }

                // Check for current manager relationship if provided
                if (currentManagerId.HasValue)
                {
                    var existingCurrentManagerRelation = await _context.ReportingManagers
                        .AsNoTracking()
                        .AnyAsync(rm => rm.EmployeeId == dto.UserId && rm.ManagerId == currentManagerId.Value);

                    if (existingCurrentManagerRelation)
                    {
                        return new ApiResult<DirectReportDto>
                        {
                            Success = false,
                            Message = "A reporting relationship already exists between this employee and the current manager in the ReportingManagers table.",
                            StatusCode = "400"
                        };
                    }
                }

                // COMPREHENSIVE CIRCULAR RELATIONSHIP VALIDATION
                if (dto.AdminId.HasValue)
                {
                    // Use the comprehensive circular relationship check
                    if (await WouldCreateCircularRelationshipAsync(dto.AdminId.Value, dto.UserId))
                    {
                        return new ApiResult<DirectReportDto>
                        {
                            Success = false,
                            Message = "Cannot create this reporting relationship as it would result in a circular reporting structure. Please verify the organizational hierarchy.",
                            StatusCode = "400"
                        };
                    }
                }

                // Check for circular relationship if currentManagerId is provided
                if (currentManagerId.HasValue)
                {
                    if (await WouldCreateCircularRelationshipAsync(currentManagerId.Value, dto.UserId))
                    {
                        return new ApiResult<DirectReportDto>
                        {
                            Success = false,
                            Message = "Cannot create this reporting relationship as it would result in a circular reporting structure with the current manager.",
                            StatusCode = "400"
                        };
                    }
                }

                // ADDITIONAL VALIDATION: Check if there's already a direct report entry for this user
                var existingDirectReport = await _context.DirectReports
                    .AsNoTracking()
                    .AnyAsync(dr => dr.UserId == dto.UserId && dr.AdminId == dto.AdminId);

                if (existingDirectReport)
                {
                    return new ApiResult<DirectReportDto>
                    {
                        Success = false,
                        Message = "The employee is already assigned as a direct report. Duplicate assignment not possible.",
                        StatusCode = "400"
                    };
                }

                var entity = new DirectReports
                {
                    AdminId = dto.AdminId,
                    UserId = dto.UserId,
                    DepartmentId = dto.DepartmentId,
                    DesignationId = dto.DesignationId
                };

                _context.DirectReports.Add(entity);
                await _context.SaveChangesAsync();

                // Reload with includes for complete data
                var createdEntity = await _context.DirectReports
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .FirstAsync(x => x.Id == entity.Id);

                // Get user details and manager information
                var user = createdEntity.UserId.HasValue ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == createdEntity.UserId.Value.ToString() && u.Status == UserStatus.Active) : null;

                var reportingManager = createdEntity.UserId.HasValue ? await _context.ReportingManagers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(rm => rm.EmployeeId == createdEntity.UserId.Value) : null;

                var manager = reportingManager != null ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == reportingManager.ManagerId.ToString()) : null;

                return new ApiResult<DirectReportDto>
                {
                    Success = true,
                    Data = MapToDto(createdEntity, user != null ? new[] { user } : new SMSystem.Entity.Security.Applicationuser[0],
                                  reportingManager != null ? new[] { reportingManager } : new ReportingManager[0],
                                  manager != null ? new[] { manager } : new SMSystem.Entity.Security.Applicationuser[0]),
                    Message = "Direct report created successfully",
                    StatusCode = "201"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<DirectReportDto>
                {
                    Success = false,
                    Message = "Failed to create direct report",
                    Errors = $"Error: {ex.Message}. Inner exception: {ex.InnerException?.Message}",
                    StatusCode = "500"
                };
            }
        }

        // Add this method to implement the missing interface member
        public async Task<ApiResult<DirectReportDto>> CreateAsync(DirectReportCreateDto dto)
        {
            // Call the existing CreateAsync method with default value for currentManagerId
            return await CreateAsync(dto, null);
        }

        public async Task<ApiResult<DirectReportDto?>> UpdateAsync(int id, DirectReportUpdateDto dto)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResult<DirectReportDto?>
                    {
                        Success = false,
                        Message = "Invalid ID",
                        StatusCode = "400"
                    };
                }

                if (dto == null)
                {
                    return new ApiResult<DirectReportDto?>
                    {
                        Success = false,
                        Message = "Invalid data provided",
                        StatusCode = "400"
                    };
                }

                var entity = await _context.DirectReports
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    return new ApiResult<DirectReportDto?>
                    {
                        Success = false,
                        Message = "Direct report not found",
                        StatusCode = "404"
                    };
                }

                // Validate that user still exists and is active if entity has a UserId
                if (entity.UserId.HasValue)
                {
                    var userExists = await _context.Users
                        .AsNoTracking()
                        .AnyAsync(u => u.Id == entity.UserId.Value.ToString() && u.Status == UserStatus.Active);

                    if (!userExists)
                    {
                        return new ApiResult<DirectReportDto?>
                        {
                            Success = false,
                            Message = "Associated active user not found",
                            StatusCode = "404"
                        };
                    }
                }

                // Update properties
                if (dto.DepartmentId.HasValue)
                    entity.DepartmentId = dto.DepartmentId;

                if (dto.DesignationId.HasValue)
                    entity.DesignationId = dto.DesignationId;

                await _context.SaveChangesAsync();

                // Reload with includes for complete data
                var updatedEntity = await _context.DirectReports
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .FirstAsync(x => x.Id == id);

                // Get user details and manager information
                var user = updatedEntity.UserId.HasValue ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == updatedEntity.UserId.Value.ToString() && u.Status == UserStatus.Active) : null;

                var reportingManager = updatedEntity.UserId.HasValue ? await _context.ReportingManagers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(rm => rm.EmployeeId == updatedEntity.UserId.Value) : null;

                var manager = reportingManager != null ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == reportingManager.ManagerId.ToString()) : null;

                return new ApiResult<DirectReportDto?>
                {
                    Success = true,
                    Data = MapToDto(updatedEntity, user != null ? new[] { user } : new SMSystem.Entity.Security.Applicationuser[0],
                                  reportingManager != null ? new[] { reportingManager } : new ReportingManager[0],
                                  manager != null ? new[] { manager } : new SMSystem.Entity.Security.Applicationuser[0]),
                    Message = "Direct report updated successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<DirectReportDto?>
                {
                    Success = false,
                    Message = "Failed to update direct report",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<bool>> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResult<bool>
                    {
                        Success = false,
                        Message = "Invalid ID",
                        StatusCode = "400",
                        Data = false
                    };
                }

                var entity = await _context.DirectReports
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    return new ApiResult<bool>
                    {
                        Success = false,
                        Data = false,
                        Message = "Direct report not found",
                        StatusCode = "404"
                    };
                }

                // Delete ReportingManagers rows for this employee in a single transaction
                await using var tx = await _context.Database.BeginTransactionAsync();

                if (entity.UserId.HasValue)
                {
                    var employeeId = entity.UserId.Value;

                    // Remove ALL reporting manager mappings for this employee.
                    // If you only want to remove a specific manager mapping,
                    // add a .Where(rm => rm.ManagerId == someId) filter too.
                    var rmRows = await _context.ReportingManagers
                        .Where(rm => rm.EmployeeId == employeeId)
                        .ToListAsync();

                    if (rmRows.Count > 0)
                        _context.ReportingManagers.RemoveRange(rmRows);
                }

                _context.DirectReports.Remove(entity);

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new ApiResult<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Direct report and related reporting manager mapping(s) deleted successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<bool>
                {
                    Success = false,
                    Data = false,
                    Message = "Failed to delete direct report",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<IEnumerable<DirectReportDto>>> GetByManagerAsync(Guid managerId)
        {
            try
            {
                if (managerId == Guid.Empty)
                {
                    return new ApiResult<IEnumerable<DirectReportDto>>
                    {
                        Success = false,
                        Message = "Invalid manager ID",
                        StatusCode = "400"
                    };
                }

                // Get all employees who report to this manager
                var reportingRelationships = await _context.ReportingManagers
                    .AsNoTracking()
                    .Where(rm => rm.ManagerId == managerId)
                    .ToListAsync();

                if (!reportingRelationships.Any())
                {
                    return new ApiResult<IEnumerable<DirectReportDto>>
                    {
                        Success = true,
                        Data = new List<DirectReportDto>(),
                        Message = "No direct reports found for this manager",
                        StatusCode = "200"
                    };
                }

                var employeeIds = reportingRelationships.Select(rr => rr.EmployeeId).ToList();

                // Get DirectReports entries for these employees
                var directReports = await _context.DirectReports
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.Designation)
                    .Where(dr => dr.UserId.HasValue && employeeIds.Contains(dr.UserId.Value))
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                // Get user details for all employees and the manager - ONLY ACTIVE USERS
                var allUserIds = employeeIds.Concat(new[] { managerId }).ToList();
                var userIdStrings = allUserIds.Select(id => id.ToString()).ToList();
                var users = await _context.Users
                    .AsNoTracking()
                    .Where(u => userIdStrings.Contains(u.Id))
                    .ToListAsync();

                // Filter employees to only active ones
                var activeUsers = users.Where(u => employeeIds.Contains(Guid.Parse(u.Id)) && u.Status == UserStatus.Active).ToList();
                var activeUserIds = activeUsers.Select(u => Guid.Parse(u.Id)).ToList();

                // Filter direct reports to only include those with active users
                var filteredDirectReports = directReports.Where(dr => dr.UserId.HasValue && activeUserIds.Contains(dr.UserId.Value)).ToList();

                // Include managers for mapping (they don't need to be active for display purposes)
                var allUsersForMapping = activeUsers.Concat(users.Where(u => u.Id == managerId.ToString())).ToList();

                var result = filteredDirectReports.Select(dr => MapToDto(dr, allUsersForMapping, reportingRelationships, users));

                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = true,
                    Data = result,
                    Message = "Active direct reports retrieved successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<IEnumerable<DirectReportDto>>
                {
                    Success = false,
                    Message = "Failed to retrieve direct reports by manager",
                    Errors = ex.Message,
                    StatusCode = "500"
                };
            }
        }

        // Private helper method placed after public methods
        private static string JoinName(string? first, string? middle, string? last) =>
           string.Join(" ", new[] { first, middle, last }
               .Where(s => !string.IsNullOrWhiteSpace(s))!);

        /// <summary>
        /// Validates that adding a reporting relationship would not create circular dependencies
        /// </summary>
        /// <param name="managerId">The ID of the manager</param>
        /// <param name="employeeId">The ID of the employee</param>
        /// <returns>True if the relationship would create a circular dependency, false otherwise</returns>
        private async Task<bool> WouldCreateCircularRelationshipAsync(Guid managerId, Guid employeeId)
        {
            // Direct circular check: Is the employee already a manager of the manager?
            var directCircular = await _context.ReportingManagers
                .AsNoTracking()
                .AnyAsync(rm => rm.EmployeeId == managerId && rm.ManagerId == employeeId);

            if (directCircular)
                return true;

            // Check for indirect circular relationships (multi-level hierarchy)
            var visited = new HashSet<Guid>();
            return await HasCircularRelationshipRecursive(employeeId, managerId, visited);
        }

        /// <summary>
        /// Recursively checks for circular relationships in the reporting hierarchy
        /// </summary>
        private async Task<bool> HasCircularRelationshipRecursive(Guid currentEmployeeId, Guid targetManagerId, HashSet<Guid> visited)
        {
            // Prevent infinite loops
            if (visited.Contains(currentEmployeeId))
                return false;

            visited.Add(currentEmployeeId);

            // Get all managers of the current employee
            var managers = await _context.ReportingManagers
                .AsNoTracking()
                .Where(rm => rm.EmployeeId == currentEmployeeId)
                .Select(rm => rm.ManagerId)
                .ToListAsync();

            foreach (var managerId in managers)
            {
                // If we find the target manager in the chain, it's circular
                if (managerId == targetManagerId)
                    return true;

                // Recursively check the manager's hierarchy
                if (await HasCircularRelationshipRecursive(managerId, targetManagerId, visited))
                    return true;
            }

            return false;
        }

        private static DirectReportDto MapToDto(
            DirectReports entity,
            IEnumerable<Applicationuser> users,
            IEnumerable<ReportingManager> reportingManagers,
            IEnumerable<Applicationuser> managers)
        {
            var user = entity.UserId.HasValue ? users.FirstOrDefault(u => u.Id == entity.UserId.Value.ToString()) : null;
            var reportingManager = entity.UserId.HasValue ? reportingManagers.FirstOrDefault(rm => rm.EmployeeId == entity.UserId.Value) : null;
            var manager = reportingManager != null ? managers.FirstOrDefault(m => m.Id == reportingManager.ManagerId.ToString()) : null;

            return new DirectReportDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                FirstName = user?.FirstName ?? string.Empty,
                MiddleName = string.IsNullOrWhiteSpace(user?.MiddleName) ? null : user!.MiddleName,
                LastName = user?.LastName ?? string.Empty,
                EmployeeName = JoinName(user?.FirstName, user?.MiddleName, user?.LastName),
                ManagerId = reportingManager?.ManagerId.ToString() ?? string.Empty,
                Manager = manager != null ? JoinName(manager.FirstName, manager.MiddleName, manager.LastName) : string.Empty,
                DepartmentId = entity.DepartmentId,
                DepartmentName = entity.Department?.DepartmentName,
                DesignationId = entity.DesignationId,
                DesignationName = entity.Designation?.Name
            };
        }
    }
}