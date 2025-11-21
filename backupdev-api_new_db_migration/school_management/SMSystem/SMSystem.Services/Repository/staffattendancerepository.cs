using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StaffAttendanceDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    /// <summary>
    /// Repository for managing staff attendance operations
    /// Handles retrieval and management of staff attendance records
    /// </summary>
    public class StaffAttendanceRepository : IStaffAttendanceRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILogger<StaffAttendanceRepository> _logger;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the StaffAttendanceRepository
        /// </summary>
        /// <param name="applicationDbContext">Database context for data access</param>
        /// <param name="logger">Logger for tracking operations and errors</param>
        /// <exception cref="ArgumentNullException">Thrown when context or logger is null</exception>
        public StaffAttendanceRepository(ApplicationDbContext applicationDbContext, ILogger<StaffAttendanceRepository> logger)
        {
            _applicationDbContext = applicationDbContext ?? throw new ArgumentNullException(nameof(applicationDbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Retrieves all staff attendance records for a given school and date
        /// Checks StaffSwipeAttendance table for each staff member - if entry exists, staff is Present, otherwise Absent
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="query">Query parameters containing Date and optional DepartmentId/DesignationId filters</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing list of staff attendance records with their status</returns>
        public async Task<ApiResult<List<StaffAttendanceResponse>>> GetAllStaffAttendanceAsync(
            int schoolId,
            StaffAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetAllStaffAttendanceAsync);

            try
            {
                // Validate input parameters
                var validationResult = ValidateAttendanceQuery(schoolId, query);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed - {Message}", methodName, validationResult.Message);
                    return validationResult;
                }

                _logger.LogDebug("{Method}: Retrieving attendance for School: {SchoolId}, Date: {Date}",
                    methodName, schoolId, query.Date.ToString("yyyy-MM-dd"));

                // Verify school exists
                var schoolExists = await _applicationDbContext.Schools
                    .AnyAsync(s => s.Id == schoolId, cancellationToken);

                if (!schoolExists)
                {
                    _logger.LogWarning("{Method}: School with ID {SchoolId} not found", methodName, schoolId);
                    return new ApiResult<List<StaffAttendanceResponse>>
                    {
                        Success = false,
                        Message = $"School with ID {schoolId} does not exist",
                        StatusCode = "404",
                        Errors = new { SchoolId = "Invalid school ID" }
                    };
                }

                // Get staff members and their attendance records (excluding Parent role)
                var parentRoleUserIds = await GetParentRoleUserIds(cancellationToken);
                var staffMembers = await GetStaffWithDetails(schoolId, query, parentRoleUserIds, cancellationToken);

                if (!staffMembers.Any())
                {
                    _logger.LogInformation("{Method}: No staff members found for the specified criteria", methodName);
                    return new ApiResult<List<StaffAttendanceResponse>>
                    {
                        Success = true,
                        Message = "No staff members found",
                        Data = new List<StaffAttendanceResponse>(),
                        StatusCode = "200"
                    };
                }

                // Get swipe records and build attendance response
                var attendanceResponses = await BuildAttendanceResponses(staffMembers, query.Date, cancellationToken);

                // Log attendance summary
                var presentCount = attendanceResponses.Count(a => a.AttendanceStatus == "Present");
                var absentCount = attendanceResponses.Count(a => a.AttendanceStatus == "Absent");

                _logger.LogInformation("{Method}: Attendance summary - Total: {Total}, Present: {Present}, Absent: {Absent}",
                    methodName, attendanceResponses.Count, presentCount, absentCount);

                return new ApiResult<List<StaffAttendanceResponse>>
                {
                    Success = true,
                    Message = $"Successfully retrieved attendance for {attendanceResponses.Count} staff members (Present: {presentCount}, Absent: {absentCount})",
                    Data = attendanceResponses,
                    StatusCode = "200"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error while retrieving attendance", methodName);

                return new ApiResult<List<StaffAttendanceResponse>>
                {
                    Success = false,
                    Message = "A database error occurred while retrieving attendance records",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to retrieve attendance from database" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);

                return new ApiResult<List<StaffAttendanceResponse>>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while retrieving attendance for School: {SchoolId}",
                    methodName, schoolId);

                return new ApiResult<List<StaffAttendanceResponse>>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving attendance records",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        /// <summary>
        /// Retrieves attendance record for a specific staff member on a specific date
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="userId">The user identifier</param>
        /// <param name="date">The date to check attendance</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing staff attendance record</returns>
        public async Task<ApiResult<StaffAttendanceResponse>> GetStaffAttendanceByIdAsync(
            int schoolId,
            string userId,
            DateTime date,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetStaffAttendanceByIdAsync);

            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return new ApiResult<StaffAttendanceResponse>
                    {
                        Success = false,
                        Message = "User ID is required",
                        StatusCode = "400",
                        Errors = new { UserId = "User ID cannot be null or empty" }
                    };
                }

                // Get staff member details
                var staffMember = await _applicationDbContext.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId && u.SchoolId == schoolId && !u.IsDeleted)
                    .Select(u => new
                    {
                        u.Id,
                        u.StaffId,
                        u.FirstName,
                        u.MiddleName,
                        u.LastName,
                        u.DepartmentId,
                        DepartmentName = u.Department != null ? u.Department.DepartmentName : null,
                        u.DesignationId,
                        DesignationName = u.Designation != null ? u.Designation.Name : null
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (staffMember == null)
                {
                    _logger.LogWarning("{Method}: Staff member with ID {UserId} not found in School {SchoolId}",
                        methodName, userId, schoolId);

                    return new ApiResult<StaffAttendanceResponse>
                    {
                        Success = false,
                        Message = $"Staff member with ID {userId} not found",
                        StatusCode = "404",
                        Errors = new { UserId = "Staff member not found" }
                    };
                }

                // Get swipe records for the date
                var attendanceDate = date.Date;
                var swipeRecords = await _applicationDbContext.Set<StaffSwipeAttendance>()
                    .AsNoTracking()
                    .Where(sa => sa.UserId == userId && sa.Date.Date == attendanceDate)
                    .OrderBy(sa => sa.SwipeTime)
                    .Select(sa => new
                    {
                        sa.Id,
                        sa.Date,
                        sa.SwipeTime,
                        sa.SwipeType,
                        sa.Status,
                        sa.AtteandanceType,
                        sa.Reason
                    })
                    .ToListAsync(cancellationToken);

                // Get IN and OUT swipes separately
                var inSwipe = swipeRecords.Where(s => s.SwipeType == SwipeType.In).FirstOrDefault();
                var outSwipe = swipeRecords.Where(s => s.SwipeType == SwipeType.Out).OrderByDescending(s => s.SwipeTime).FirstOrDefault();

                var response = new StaffAttendanceResponse
                {
                    UserId = staffMember.Id,
                    EmployeeId = staffMember.StaffId,
                    FirstName = staffMember.FirstName,
                    MiddleName = staffMember.MiddleName,
                    LastName = staffMember.LastName,
                    DepartmentId = staffMember.DepartmentId,
                    DepartmentName = staffMember.DepartmentName,
                    DesignationId = staffMember.DesignationId,
                    DesignationName = staffMember.DesignationName,
                    AttendanceStatus = swipeRecords.Any() ? "Present" : "Absent",
                    InSwipeData = inSwipe != null ? new StaffSwipeData
                    {
                        Id = inSwipe.Id,
                        Date = inSwipe.Date,
                        SwipeTime = inSwipe.SwipeTime,
                        SwipeType = inSwipe.SwipeType,
                        Status = inSwipe.Status,
                        AtteandanceType = inSwipe.AtteandanceType,
                        Reason = inSwipe.Reason
                    } : null,
                    OutSwipeData = outSwipe != null ? new StaffSwipeData
                    {
                        Id = outSwipe.Id,
                        Date = outSwipe.Date,
                        SwipeTime = outSwipe.SwipeTime,
                        SwipeType = outSwipe.SwipeType,
                        Status = outSwipe.Status,
                        AtteandanceType = outSwipe.AtteandanceType,
                        Reason = outSwipe.Reason
                    } : null
                };

                return new ApiResult<StaffAttendanceResponse>
                {
                    Success = true,
                    Message = "Staff attendance retrieved successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Error retrieving attendance for User: {UserId}", methodName, userId);

                return new ApiResult<StaffAttendanceResponse>
                {
                    Success = false,
                    Message = "An error occurred while retrieving attendance record",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        /// <summary>
        /// Bulk inserts attendance records for multiple staff members
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="requests">List of attendance records to insert</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult indicating success or failure with details</returns>
        public async Task<ApiResult<string>> BulkMarkStaffAttendanceAsync(
            int schoolId,
            List<CreateStaffAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(BulkMarkStaffAttendanceAsync);

            try
            {
                // Validate input
                var validationResult = ValidateBulkAttendanceInput(schoolId, requests);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed - {Message}", methodName, validationResult.Message);
                    return validationResult;
                }

                _logger.LogDebug("{Method}: Processing bulk insert for {Count} attendance records in School {SchoolId}",
                    methodName, requests.Count, schoolId);

                // Verify school exists
                var schoolExists = await _applicationDbContext.Schools
                    .AnyAsync(s => s.Id == schoolId, cancellationToken);

                if (!schoolExists)
                {
                    _logger.LogWarning("{Method}: School with ID {SchoolId} not found", methodName, schoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"School with ID {schoolId} does not exist",
                        StatusCode = "404",
                        Errors = new { SchoolId = "Invalid school ID" }
                    };
                }

                // Validate all staff members exist in the school
                var staffValidation = await ValidateStaffExist(schoolId, requests, cancellationToken);
                if (!staffValidation.Success)
                {
                    return staffValidation;
                }

                // Check for existing attendance records and conflicts
                var conflictCheck = await CheckAttendanceConflicts(requests, cancellationToken);
                if (!conflictCheck.Success)
                {
                    return conflictCheck;
                }

                // Insert attendance records
                var insertResult = await InsertAttendanceRecords(requests, cancellationToken);

                return insertResult;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error during bulk insert", methodName);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "A database error occurred while inserting attendance records",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to insert attendance records" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error during bulk insert for School {SchoolId}",
                    methodName, schoolId);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An unexpected error occurred while inserting attendance records",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        /// <summary>
        /// Edits an existing staff attendance record
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="request">The attendance data to update</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult indicating success or failure</returns>
        public async Task<ApiResult<string>> EditStaffAttendanceAsync(
            int schoolId,
            CreateStaffAttendanceRequest request,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(EditStaffAttendanceAsync);

            try
            {
                // Validate input
                _logger.LogDebug("{Method}: Editing attendance for User: {UserId}, Date: {Date}, School: {SchoolId}",
                    methodName, request?.UserId, request?.Date.ToString("yyyy-MM-dd"), schoolId);

                var validationResult = ValidateSingleEditRequest(schoolId, request);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed - {Message}", methodName, validationResult.Message);
                    return validationResult;
                }

                // Verify school exists
                var schoolExists = await _applicationDbContext.Schools
                    .AnyAsync(s => s.Id == schoolId, cancellationToken);

                if (!schoolExists)
                {
                    _logger.LogWarning("{Method}: School with ID {SchoolId} not found", methodName, schoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"School with ID {schoolId} does not exist",
                        StatusCode = "404",
                        Errors = new { SchoolId = "Invalid school ID" }
                    };
                }

                // Verify staff member exists in the school
                var staffExists = await _applicationDbContext.Users
                    .AnyAsync(u => u.Id == request.UserId && u.SchoolId == schoolId && !u.IsDeleted, cancellationToken);

                if (!staffExists)
                {
                    _logger.LogWarning("{Method}: Staff member with ID {UserId} not found in School {SchoolId}",
                        methodName, request.UserId, schoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"Staff member with ID {request.UserId} not found in school {schoolId}",
                        StatusCode = "404",
                        Errors = new { UserId = "Staff member not found" }
                    };
                }

                // Find existing attendance record
                var attendanceDate = request.Date.Date;
                var existingRecord = await _applicationDbContext.Set<StaffSwipeAttendance>()
                    .FirstOrDefaultAsync(sa => sa.UserId == request.UserId 
                                            && sa.Date.Date == attendanceDate
                                            && sa.SwipeType == request.SwipeType,
                                        cancellationToken);

                if (existingRecord == null)
                {
                    _logger.LogWarning("{Method}: Attendance record not found for User: {UserId}, Date: {Date}, SwipeType: {SwipeType}",
                        methodName, request.UserId, attendanceDate.ToString("yyyy-MM-dd"), request.SwipeType);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"Attendance record not found for user {request.UserId} on {attendanceDate:yyyy-MM-dd}",
                        StatusCode = "404",
                        Errors = new { Attendance = "Record not found" }
                    };
                }

                // Check if there are any changes
                var hasChanges = HasAttendanceChanges(existingRecord, request);

                if (!hasChanges)
                {
                    _logger.LogInformation("{Method}: No changes detected for User: {UserId}, Date: {Date}",
                        methodName, request.UserId, attendanceDate.ToString("yyyy-MM-dd"));
                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "No changes detected in the attendance record",
                        Data = "Record unchanged",
                        StatusCode = "200"
                    };
                }

                // Log changes for audit trail
                LogAttendanceChanges(methodName, existingRecord, request);

                // Update the record
                existingRecord.SwipeTime = request.SwipeTime;
                existingRecord.Status = request.Status;
                existingRecord.AtteandanceType = request.AtteandanceType;
                existingRecord.Reason = request.Reason;

                _applicationDbContext.Set<StaffSwipeAttendance>().Update(existingRecord);
                var savedCount = await _applicationDbContext.SaveChangesAsync(cancellationToken);

                if (savedCount > 0)
                {
                    _logger.LogInformation("{Method}: Successfully updated attendance for User: {UserId}, Date: {Date}, SwipeType: {SwipeType}",
                        methodName, request.UserId, attendanceDate.ToString("yyyy-MM-dd"), request.SwipeType);

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "Attendance record updated successfully",
                        Data = $"Record updated for {request.UserId}",
                        StatusCode = "200"
                    };
                }
                else
                {
                    _logger.LogWarning("{Method}: No records were updated for User: {UserId}, Date: {Date}",
                        methodName, request.UserId, attendanceDate.ToString("yyyy-MM-dd"));
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Failed to update attendance record",
                        StatusCode = "500",
                        Errors = new { Update = "No records were modified" }
                    };
                }
            }
            catch (DbUpdateConcurrencyException concurrencyEx)
            {
                _logger.LogError(concurrencyEx, "{Method}: Concurrency conflict while updating attendance for User: {UserId}",
                    methodName, request?.UserId);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "The attendance record was modified by another user. Please refresh and try again.",
                    StatusCode = "409",
                    Errors = new { Concurrency = "Record was modified by another user" }
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error while updating attendance for User: {UserId}",
                    methodName, request?.UserId);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "A database error occurred while updating the attendance record",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to update attendance record" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled while updating attendance for User: {UserId}",
                    methodName, request?.UserId);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while updating attendance for User: {UserId}, School: {SchoolId}",
                    methodName, request?.UserId, schoolId);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating the attendance record",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        #endregion

        #region Private Helper Methods

        private async Task<List<string>> GetParentRoleUserIds(CancellationToken cancellationToken)
        {
            return await (from userRole in _applicationDbContext.UserRoles
                          join role in _applicationDbContext.Roles on userRole.RoleId equals role.Id
                          where role.Name == "Parent"
                          select userRole.UserId).ToListAsync(cancellationToken);
        }

        private async Task<List<dynamic>> GetStaffWithDetails(
            int schoolId,
            StaffAttendanceQuery query,
            List<string> parentRoleUserIds,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetStaffWithDetails);

            var staffQuery = _applicationDbContext.Users
                .AsNoTracking()
                .Where(u => u.SchoolId == schoolId && !u.IsDeleted && !parentRoleUserIds.Contains(u.Id));

            // Apply optional filters
            if (query.DepartmentId.HasValue)
            {
                staffQuery = staffQuery.Where(u => u.DepartmentId == query.DepartmentId.Value);
            }

            if (query.DesignationId.HasValue)
            {
                staffQuery = staffQuery.Where(u => u.DesignationId == query.DesignationId.Value);
            }

            var staff = await staffQuery
                .Select(u => new
                {
                    u.Id,
                    u.StaffId,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.DepartmentId,
                    DepartmentName = u.Department != null ? u.Department.DepartmentName : null,
                    u.DesignationId,
                    DesignationName = u.Designation != null ? u.Designation.Name : null
                })
                .ToListAsync(cancellationToken);

            _logger.LogDebug("{Method}: Found {StaffCount} staff members", methodName, staff.Count);

            return staff.Cast<dynamic>().ToList();
        }

        private async Task<List<StaffAttendanceResponse>> BuildAttendanceResponses(
            List<dynamic> staffMembers,
            DateTime date,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(BuildAttendanceResponses);

            var attendanceDate = date.Date;
            var userIds = staffMembers.Select(s => (string)s.Id).ToList();

            // Retrieve all swipe attendance records in a single query
            var swipeRecords = await _applicationDbContext.Set<StaffSwipeAttendance>()
                .AsNoTracking()
                .Where(sa => userIds.Contains(sa.UserId) && sa.Date.Date == attendanceDate)
                .OrderBy(sa => sa.UserId)
                .ThenBy(sa => sa.SwipeTime)
                .Select(sa => new
                {
                    sa.Id,
                    sa.UserId,
                    sa.Date,
                    sa.SwipeTime,
                    sa.SwipeType,
                    sa.Status,
                    sa.AtteandanceType,
                    sa.Reason
                })
                .ToListAsync(cancellationToken);

            _logger.LogInformation("{Method}: Found {SwipeCount} swipe records for {StaffCount} staff members",
                methodName, swipeRecords.Count, staffMembers.Count);

            // Group swipe records by user for efficient lookup
            var swipeRecordsByUser = swipeRecords
                .GroupBy(sr => sr.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Build attendance response for each staff member
            return staffMembers.Select(staff =>
            {
                var hasSwipeRecord = swipeRecordsByUser.TryGetValue((string)staff.Id, out var userSwipes);
                var attendanceStatus = hasSwipeRecord && userSwipes.Any() ? "Present" : "Absent";

                // Get IN and OUT swipes separately
                var inSwipe = userSwipes?.Where(s => s.SwipeType == SwipeType.In).FirstOrDefault();
                var outSwipe = userSwipes?.Where(s => s.SwipeType == SwipeType.Out).OrderByDescending(s => s.SwipeTime).FirstOrDefault();

                return new StaffAttendanceResponse
                {
                    UserId = staff.Id,
                    EmployeeId = staff.StaffId,
                    FirstName = staff.FirstName,
                    MiddleName = staff.MiddleName,
                    LastName = staff.LastName,
                    DepartmentId = staff.DepartmentId,
                    DepartmentName = staff.DepartmentName,
                    DesignationId = staff.DesignationId,
                    DesignationName = staff.DesignationName,
                    AttendanceStatus = attendanceStatus,
                    InSwipeData = inSwipe != null ? new StaffSwipeData
                    {
                        Id = inSwipe.Id,
                        Date = inSwipe.Date,
                        SwipeTime = inSwipe.SwipeTime,
                        SwipeType = inSwipe.SwipeType,
                        Status = inSwipe.Status,
                        AtteandanceType = inSwipe.AtteandanceType,
                        Reason = inSwipe.Reason
                    } : null,
                    OutSwipeData = outSwipe != null ? new StaffSwipeData
                    {
                        Id = outSwipe.Id,
                        Date = outSwipe.Date,
                        SwipeTime = outSwipe.SwipeTime,
                        SwipeType = outSwipe.SwipeType,
                        Status = outSwipe.Status,
                        AtteandanceType = outSwipe.AtteandanceType,
                        Reason = outSwipe.Reason
                    } : null
                };
            }).ToList();
        }

        private static ApiResult<List<StaffAttendanceResponse>> ValidateAttendanceQuery(int schoolId, StaffAttendanceQuery query)
        {
            if (query == null)
            {
                return new ApiResult<List<StaffAttendanceResponse>>
                {
                    Success = false,
                    Message = "Query parameters cannot be null",
                    StatusCode = "400",
                    Errors = new { Query = "Query is required" }
                };
            }

            var businessErrors = new Dictionary<string, string>();

            if (schoolId <= 0)
            {
                businessErrors.Add("SchoolId", "School ID must be a positive integer");
            }

            if (query.Date == default)
            {
                businessErrors.Add("Date", "Date is required");
            }

            if (query.Date > DateTime.Now.Date)
            {
                businessErrors.Add("Date", "Date cannot be in the future");
            }

            if (businessErrors.Any())
            {
                return new ApiResult<List<StaffAttendanceResponse>>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<List<StaffAttendanceResponse>> { Success = true };
        }

        private static ApiResult<string> ValidateBulkAttendanceInput(int schoolId, List<CreateStaffAttendanceRequest> requests)
        {
            if (requests == null || !requests.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Attendance requests cannot be null or empty",
                    StatusCode = "400",
                    Errors = new { Requests = "At least one attendance record is required" }
                };
            }

            if (schoolId <= 0)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Invalid school ID",
                    StatusCode = "400",
                    Errors = new { SchoolId = "School ID must be a positive integer" }
                };
            }

            var errors = ValidateAllAttendanceRequests(requests);

            if (errors.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Validation failed for one or more attendance records",
                    StatusCode = "400",
                    Errors = errors
                };
            }

            return new ApiResult<string> { Success = true };
        }

        private static Dictionary<string, List<string>> ValidateAllAttendanceRequests(List<CreateStaffAttendanceRequest> requests)
        {
            var errors = new Dictionary<string, List<string>>();

            for (int i = 0; i < requests.Count; i++)
            {
                var requestErrors = ValidateSingleAttendanceRequest(requests[i]);

                if (requestErrors.Any())
                {
                    errors.Add($"Request[{i}]", requestErrors);
                }
            }

            return errors;
        }

        private static List<string> ValidateSingleAttendanceRequest(CreateStaffAttendanceRequest request)
        {
            var requestErrors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.UserId))
            {
                requestErrors.Add("User ID is required");
            }

            if (request.Date == default)
            {
                requestErrors.Add("Date is required");
            }

            if (request.Date.Date > DateTime.Now.Date)
            {
                requestErrors.Add("Date cannot be in the future");
            }

            if (request.SwipeTime == default)
            {
                requestErrors.Add("Swipe time is required");
            }

            // Remove the enum validation checks since 0 is a valid enum value
            // Status and SwipeType can be 0 (Absent/In) which are valid values

            return requestErrors;
        }

        private async Task<ApiResult<string>> ValidateStaffExist(
            int schoolId,
            List<CreateStaffAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(ValidateStaffExist);

            var userIds = requests.Select(r => r.UserId).Distinct().ToList();

            // Fetch all staff members in a single query for efficiency
            var existingUsers = await _applicationDbContext.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id) && u.SchoolId == schoolId && !u.IsDeleted)
                .Select(u => u.Id)
                .ToListAsync(cancellationToken);

            var missingUserIds = userIds.Except(existingUsers).ToList();

            if (missingUserIds.Any())
            {
                _logger.LogWarning("{Method}: Staff members not found in School {SchoolId}: {UserIds}",
                    methodName, schoolId, string.Join(", ", missingUserIds));

                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"One or more staff members do not exist in school {schoolId}",
                    StatusCode = "404",
                    Errors = new { InvalidUserIds = missingUserIds }
                };
            }

            _logger.LogDebug("{Method}: All {Count} staff members validated successfully", methodName, userIds.Count);
            return new ApiResult<string> { Success = true };
        }

        private async Task<ApiResult<string>> CheckAttendanceConflicts(
            List<CreateStaffAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(CheckAttendanceConflicts);

            // Group requests by user and date to find duplicates within the request
            var duplicatesInRequest = requests
                .GroupBy(r => new { r.UserId, Date = r.Date.Date })
                .Where(g => g.Count() > 1)
                .Select(g => new { g.Key.UserId, g.Key.Date })
                .ToList();

            if (duplicatesInRequest.Any())
            {
                _logger.LogWarning("{Method}: Duplicate entries found in request for users: {Duplicates}",
                    methodName, string.Join(", ", duplicatesInRequest.Select(d => $"User {d.UserId} on {d.Date:yyyy-MM-dd}")));

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Duplicate attendance records found in request",
                    StatusCode = "409",
                    Errors = new { Duplicates = duplicatesInRequest }
                };
            }

            // Check for existing records in database
            var userIds = requests.Select(r => r.UserId).Distinct().ToList();
            var dates = requests.Select(r => r.Date.Date).Distinct().ToList();

            var existingRecords = await _applicationDbContext.Set<StaffSwipeAttendance>()
                .AsNoTracking()
                .Where(sa => userIds.Contains(sa.UserId))
                .Where(sa => dates.Contains(sa.Date.Date))
                .Select(sa => new { sa.UserId, Date = sa.Date.Date })
                .ToListAsync(cancellationToken);

            var requestPairs = requests
                .Select(r => new { r.UserId, Date = r.Date.Date })
                .Distinct()
                .ToHashSet();

            var conflicts = existingRecords
                .Where(er => requestPairs.Contains(new { er.UserId, er.Date }))
                .ToList();

            if (conflicts.Any())
            {
                _logger.LogWarning("{Method}: Attendance records already exist for: {Existing}",
                    methodName, string.Join(", ", conflicts.Select(e => $"User {e.UserId} on {e.Date:yyyy-MM-dd}")));

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Attendance records already exist for one or more staff members on the specified dates",
                    StatusCode = "409",
                    Errors = new { ExistingRecords = conflicts }
                };
            }

            _logger.LogDebug("{Method}: No conflicts found", methodName);
            return new ApiResult<string> { Success = true };
        }

        private async Task<ApiResult<string>> InsertAttendanceRecords(
            List<CreateStaffAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(InsertAttendanceRecords);

            // Use transaction for data integrity
            using var transaction = await _applicationDbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var attendanceRecords = requests.Select(request => new StaffSwipeAttendance
                {
                    UserId = request.UserId,
                    Date = request.Date.Date,
                    SwipeTime = request.SwipeTime,
                    SwipeType = request.SwipeType,
                    Status = request.Status,
                    AtteandanceType = request.AtteandanceType,
                    Reason = request.Reason
                }).ToList();

                await _applicationDbContext.Set<StaffSwipeAttendance>().AddRangeAsync(attendanceRecords, cancellationToken);
                var savedCount = await _applicationDbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("{Method}: Successfully inserted {Count} attendance records",
                    methodName, savedCount);

                return new ApiResult<string>
                {
                    Success = true,
                    Message = $"Successfully inserted {savedCount} attendance record(s)",
                    Data = $"{savedCount} records created",
                    StatusCode = "201"
                };
            }
            catch (DbUpdateException dbEx)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(dbEx, "{Method}: Database error while inserting attendance records, transaction rolled back", methodName);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "{Method}: Unexpected error while inserting attendance records, transaction rolled back", methodName);
                throw;
            }
        }

        /// <summary>
        /// Validates a single staff attendance edit request
        /// </summary>
        private static ApiResult<string> ValidateSingleEditRequest(int schoolId, CreateStaffAttendanceRequest request)
        {
            if (request == null)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Attendance request cannot be null",
                    StatusCode = "400",
                    Errors = new { Request = "Request is required" }
                };
            }

            var errors = new Dictionary<string, string>();

            if (schoolId <= 0)
            {
                errors.Add("SchoolId", "School ID must be a positive integer");
            }

            if (string.IsNullOrWhiteSpace(request.UserId))
            {
                errors.Add("UserId", "User ID is required");
            }

            if (request.Date == default)
            {
                errors.Add("Date", "Date is required");
            }

            if (request.Date.Date > DateTime.Now.Date)
            {
                errors.Add("Date", "Date cannot be in the future");
            }

            if (request.SwipeTime == default)
            {
                errors.Add("SwipeTime", "Swipe time is required");
            }

            if (request.SwipeTime > DateTime.Now)
            {
                errors.Add("SwipeTime", "Swipe time cannot be in the future");
            }

            if (errors.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = errors
                };
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Checks if there are any changes between existing record and request
        /// </summary>
        private static bool HasAttendanceChanges(StaffSwipeAttendance existing, CreateStaffAttendanceRequest request)
        {
            // Check if swipe time changed (compare to seconds precision)
            var swipeTimeChanged = Math.Abs((existing.SwipeTime - request.SwipeTime).TotalSeconds) > 1;

            // Check if status changed
            var statusChanged = existing.Status != request.Status;

            // Check if attendance type changed
            var attendanceTypeChanged = existing.AtteandanceType != request.AtteandanceType;

            // Check if reason changed (handle null comparison)
            var reasonChanged = !string.Equals(existing.Reason ?? string.Empty, request.Reason ?? string.Empty, StringComparison.Ordinal);

            return swipeTimeChanged || statusChanged || attendanceTypeChanged || reasonChanged;
        }

        /// <summary>
        /// Logs detailed information about attendance changes for audit trail
        /// </summary>
        private void LogAttendanceChanges(string methodName, StaffSwipeAttendance existing, CreateStaffAttendanceRequest request)
        {
            var changes = new List<string>();

            // Log swipe time change
            if (Math.Abs((existing.SwipeTime - request.SwipeTime).TotalSeconds) > 1)
            {
                changes.Add($"SwipeTime: {existing.SwipeTime:yyyy-MM-dd HH:mm:ss} → {request.SwipeTime:yyyy-MM-dd HH:mm:ss}");
            }

            // Log status change
            if (existing.Status != request.Status)
            {
                changes.Add($"Status: {existing.Status} → {request.Status}");
            }

            // Log attendance type change
            if (existing.AtteandanceType != request.AtteandanceType)
            {
                changes.Add($"AttendanceType: {existing.AtteandanceType} → {request.AtteandanceType}");
            }

            // Log reason change
            if (!string.Equals(existing.Reason ?? string.Empty, request.Reason ?? string.Empty, StringComparison.Ordinal))
            {
                changes.Add($"Reason: '{existing.Reason ?? "(empty)"}' → '{request.Reason ?? "(empty)"}'");
            }

            if (changes.Any())
            {
                _logger.LogInformation("{Method}: Updating attendance for User: {UserId}, Date: {Date}, Changes: {Changes}",
                    methodName, request.UserId, request.Date.ToString("yyyy-MM-dd"), string.Join(", ", changes));
            }
        }

        #endregion
    }
}