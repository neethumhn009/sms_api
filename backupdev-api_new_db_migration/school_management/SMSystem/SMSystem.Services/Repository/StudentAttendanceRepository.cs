using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.ModelDTO.StudentAttendanceDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    /// <summary>
    /// Repository for managing student attendance operations
    /// Handles retrieval and management of student attendance records
    /// </summary>
    public class StudentAttendanceRepository : IStudentAttendanceRepository
    {


        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILogger<StudentAttendanceRepository> _logger;



        #region Constructor

        /// <summary>
        /// Initializes a new instance of the StudentAttendanceRepository
        /// </summary>
        /// <param name="applicationDbContext">Database context for data access</param>
        /// <param name="logger">Logger for tracking operations and errors</param>
        /// <exception cref="ArgumentNullException">Thrown when context or logger is null</exception>
        public StudentAttendanceRepository(ApplicationDbContext applicationDbContext, ILogger<StudentAttendanceRepository> logger)
        {
            _applicationDbContext = applicationDbContext ?? throw new ArgumentNullException(nameof(applicationDbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Retrieves all student attendance records for a given school, class, division, and date
        /// Checks StudentSwipeAttendance table for each student - if entry exists, student is Present, otherwise Absent
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="query">Query parameters containing ClassId, DivisionId, and Date</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing list of student attendance records with their status</returns>
        public async Task<ApiResult<List<StudentAttendanceResponse>>> GetAllStudentAttendanceAsync(
            int schoolId,
            StudentAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetAllStudentAttendanceAsync);

            try
            {
                // Validate input parameters
                var validationResult = ValidateAttendanceQuery(schoolId, query);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed - {Message}", methodName, validationResult.Message);
                    return validationResult;
                }

                _logger.LogDebug("{Method}: Retrieving attendance for School: {SchoolId}, Class: {ClassId}, Division: {DivisionId}, Date: {Date}",
                    methodName, schoolId, query.ClassId, query.DivisionId, query.Date.ToString("yyyy-MM-dd"));

                // Verify school, class, and division exist
                var entityValidationResult = await ValidateEntitiesExist(schoolId, query, cancellationToken);
                if (!entityValidationResult.Success)
                {
                    return entityValidationResult;
                }

                // Get students and their attendance records
                var students = await GetStudentsWithDetails(schoolId, query, cancellationToken);

                if (!students.Any())
                {
                    _logger.LogInformation("{Method}: No students found for the specified criteria", methodName);
                    return new ApiResult<List<StudentAttendanceResponse>>
                    {
                        Success = true,
                        Message = "No students found in the specified class and division",
                        Data = new List<StudentAttendanceResponse>(),
                        StatusCode = "200"
                    };
                }

                // Get swipe records and build attendance response
                var attendanceResponses = await BuildAttendanceResponses(students, query.Date, cancellationToken);

                // Log attendance summary
                var presentCount = attendanceResponses.Count(a => a.AttendanceStatus == AttendanceStatus.Present);
                var absentCount = attendanceResponses.Count(a => a.AttendanceStatus == AttendanceStatus.Absent);

                _logger.LogInformation("{Method}: Attendance summary - Total: {Total}, Present: {Present}, Absent: {Absent}",
                    methodName, attendanceResponses.Count, presentCount, absentCount);

                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = true,
                    Message = $"Successfully retrieved attendance for {attendanceResponses.Count} students (Present: {presentCount}, Absent: {absentCount})",
                    Data = attendanceResponses,
                    StatusCode = "200"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error while retrieving attendance", methodName);

                return new ApiResult<List<StudentAttendanceResponse>>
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

                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while retrieving attendance for School: {SchoolId}, Class: {ClassId}, Division: {DivisionId}",
                    methodName, schoolId, query?.ClassId, query?.DivisionId);

                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving attendance records",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        /// <summary>
        /// Retrieves a single student attendance record for a specific student on a specific date
        /// </summary>
        /// <param name="attendanceId">The attendance record identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing the student attendance record</returns>
        public async Task<ApiResult<StudentAttendanceResponse>> GetSingleStudentAttendanceAsync(int attendanceId, CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetSingleStudentAttendanceAsync);

            try
            {
                // Validate attendance ID
                if (attendanceId <= 0)
                {
                    _logger.LogWarning("{Method}: Invalid attendance ID: {AttendanceId}", methodName, attendanceId);
                    return new ApiResult<StudentAttendanceResponse>
                    {
                        Success = false,
                        Message = "Invalid attendance ID",
                        StatusCode = "400",
                        Errors = new { AttendanceId = "Attendance ID must be greater than 0" }
                    };
                }

                _logger.LogDebug("{Method}: Retrieving attendance record with ID: {AttendanceId}", methodName, attendanceId);

                // Retrieve the attendance record with student details
                var attendanceRecord = await _applicationDbContext.Set<StudentSwipeAttendance>()
                    .Where(sa => sa.Id == attendanceId && !sa.IsDeleted)
                    .Select(sa => new
                    {
                        sa.Id,
                        sa.StudentId,
                        sa.Date,
                        sa.Status,
                        sa.AtteandanceType,
                        sa.Reason,
                        sa.SwipeTime,
                        sa.SwipeType,
                        Student = _applicationDbContext.Students
                            .Where(s => s.StudentId == sa.StudentId)
                            .Select(s => new
                            {
                                s.StudentId,
                                s.FirstName,
                                s.MiddelName,
                                s.LastName,
                                s.ClassId,
                                s.DivisionId,
                                ClassName = s.Class.Name,
                                DivisionName = s.Division.Name
                            })
                            .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (attendanceRecord == null)
                {
                    _logger.LogWarning("{Method}: Attendance record with ID {AttendanceId} not found", methodName, attendanceId);
                    return new ApiResult<StudentAttendanceResponse>
                    {
                        Success = false,
                        Message = $"Attendance record with ID {attendanceId} not found",
                        StatusCode = "404",
                        Errors = new { AttendanceId = "Record not found" }
                    };
                }

                if (attendanceRecord.Student == null)
                {
                    _logger.LogError("{Method}: Student data not found for attendance ID {AttendanceId}", methodName, attendanceId);
                    return new ApiResult<StudentAttendanceResponse>
                    {
                        Success = false,
                        Message = "Student information not found for this attendance record",
                        StatusCode = "404",
                        Errors = new { Student = "Student data missing" }
                    };
                }

                // Build the response
                var response = new StudentAttendanceResponse
                {
                    StudentId = attendanceRecord.StudentId,
                    FirstName = attendanceRecord.Student.FirstName,
                    MiddleName = attendanceRecord.Student.MiddelName,
                    LastName = attendanceRecord.Student.LastName,
                    ClassId = attendanceRecord.Student.ClassId ?? 0,
                    ClassName = attendanceRecord.Student.ClassName,
                    DivisionId = attendanceRecord.Student.DivisionId ?? 0,
                    DivisionName = attendanceRecord.Student.DivisionName,
                    AttendanceStatus = attendanceRecord.Status,
                    StudentSwipeData = new StudentSwipeData
                    {
                        Id = attendanceRecord.Id,
                        SwipeType = attendanceRecord.SwipeType,
                        SwipeTime = attendanceRecord.SwipeTime,
                        AtteandanceType = attendanceRecord.AtteandanceType,
                        Reason = attendanceRecord.Reason
                    }
                };

                _logger.LogInformation("{Method}: Successfully retrieved attendance record for Student: {StudentId}, Date: {Date}",
                    methodName, attendanceRecord.StudentId, attendanceRecord.Date.ToString("yyyy-MM-dd"));

                return new ApiResult<StudentAttendanceResponse>
                {
                    Success = true,
                    Message = "Attendance record retrieved successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);
                return new ApiResult<StudentAttendanceResponse>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while retrieving attendance record ID: {AttendanceId}",
                    methodName, attendanceId);
                return new ApiResult<StudentAttendanceResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the attendance record",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        /// <summary>
        /// Edits an existing student attendance record
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="request">The attendance data to update</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult indicating success or failure</returns>
        public async Task<ApiResult<string>> EditStudentAttendanceAsync(
            int schoolId,
            CreateStudentAttendanceRequest request,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(EditStudentAttendanceAsync);

            try
            {
                // Validate input
                _logger.LogDebug("{Method}: Editing attendance for Student: {StudentId}, Date: {Date}, School: {SchoolId}",
                    methodName, request?.StudentId, request?.Date.ToString("yyyy-MM-dd"), schoolId);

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

                // Verify student exists in the school
                var studentExists = await _applicationDbContext.Students
                    .AnyAsync(s => s.StudentId == request.StudentId && s.SchoolId == schoolId, cancellationToken);

                if (!studentExists)
                {
                    _logger.LogWarning("{Method}: Student with ID {StudentId} not found in School {SchoolId}",
                        methodName, request.StudentId, schoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"Student with ID {request.StudentId} not found in school {schoolId}",
                        StatusCode = "404",
                        Errors = new { StudentId = "Student not found" }
                    };
                }

                // Find existing attendance record
                var attendanceDate = request.Date.Date;
                var existingRecord = await _applicationDbContext.Set<StudentSwipeAttendance>()
                    .FirstOrDefaultAsync(sa => sa.StudentId == request.StudentId
                                            && sa.Date.Date == attendanceDate
                                            && !sa.IsDeleted,
                                        cancellationToken);

                if (existingRecord == null)
                {
                    _logger.LogWarning("{Method}: Attendance record not found for Student: {StudentId}, Date: {Date}",
                        methodName, request.StudentId, attendanceDate.ToString("yyyy-MM-dd"));
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"Attendance record not found for student {request.StudentId} on {attendanceDate:yyyy-MM-dd}",
                        StatusCode = "404",
                        Errors = new { Attendance = "Record not found" }
                    };
                }

                // Check if there are any changes
                var hasChanges = HasStudentAttendanceChanges(existingRecord, request);

                if (!hasChanges)
                {
                    _logger.LogInformation("{Method}: No changes detected for Student: {StudentId}, Date: {Date}",
                        methodName, request.StudentId, attendanceDate.ToString("yyyy-MM-dd"));
                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "No changes detected in the attendance record",
                        Data = "Record unchanged",
                        StatusCode = "200"
                    };
                }

                // Log changes for audit trail
                LogStudentAttendanceChanges(methodName, existingRecord, request);

                // Update the record
                existingRecord.Status = request.AttendanceStatus;
                existingRecord.AtteandanceType = AtteandanceType.Manual;
                existingRecord.Reason = request.Reason;

                _applicationDbContext.Set<StudentSwipeAttendance>().Update(existingRecord);
                var savedCount = await _applicationDbContext.SaveChangesAsync(cancellationToken);

                if (savedCount > 0)
                {
                    _logger.LogInformation("{Method}: Successfully updated attendance for Student: {StudentId}, Date: {Date}",
                        methodName, request.StudentId, attendanceDate.ToString("yyyy-MM-dd"));

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "Attendance record updated successfully",
                        Data = $"Record updated for student {request.StudentId}",
                        StatusCode = "200"
                    };
                }
                else
                {
                    _logger.LogWarning("{Method}: No records were updated for Student: {StudentId}, Date: {Date}",
                        methodName, request.StudentId, attendanceDate.ToString("yyyy-MM-dd"));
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
                _logger.LogError(concurrencyEx, "{Method}: Concurrency conflict while updating attendance for Student: {StudentId}",
                    methodName, request?.StudentId);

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
                _logger.LogError(dbEx, "{Method}: Database error while updating attendance for Student: {StudentId}",
                    methodName, request?.StudentId);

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
                _logger.LogWarning(ex, "{Method}: Operation was cancelled while updating attendance for Student: {StudentId}",
                    methodName, request?.StudentId);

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
                _logger.LogError(ex, "{Method}: Unexpected error while updating attendance for Student: {StudentId}, School: {SchoolId}",
                    methodName, request?.StudentId, schoolId);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating the attendance record",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        /// <summary>
        /// Bulk upserts attendance records (inserts new, updates only changed existing records)
        /// Optimized for handling large datasets (50+ records)
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="requests">List of attendance records to upsert</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult with summary of insertions and updates</returns>
        public async Task<ApiResult<BulkAttendanceResult>> BulkUpsertStudentAttendanceAsync(
            int schoolId,
            List<CreateStudentAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(BulkUpsertStudentAttendanceAsync);
            const int maxBatchSize = 1000; // Maximum records per request
            const int processingBatchSize = 100; // Process in smaller batches for memory efficiency

            try
            {
                // Validate input
                var validationResult = ValidateBulkAttendanceInput(schoolId, requests);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed - {Message}", methodName, validationResult.Message);
                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = false,
                        Message = "Please check the attendance data you provided",
                        StatusCode = validationResult.StatusCode,
                        Errors = validationResult.Errors
                    };
                }

                // Check maximum batch size limit
                if (requests.Count > maxBatchSize)
                {
                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = false,
                        Message = $"Too many records. Maximum {maxBatchSize} records allowed per request. You sent {requests.Count}",
                        StatusCode = "400",
                        Errors = new { Count = $"Please split your data into smaller batches of {maxBatchSize} records or less" }
                    };
                }

                _logger.LogDebug("{Method}: Processing bulk upsert for {Count} attendance records in School {SchoolId}",
                    methodName, requests.Count, schoolId);

                // Verify school exists
                var schoolExists = await _applicationDbContext.Schools
                    .AnyAsync(s => s.Id == schoolId, cancellationToken);

                if (!schoolExists)
                {
                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = false,
                        Message = "The selected school could not be found",
                        StatusCode = "404",
                        Errors = new { SchoolId = "Please select a valid school" }
                    };
                }

                // Validate all students exist - optimized query
                var studentValidation = await ValidateStudentsExistOptimized(schoolId, requests, cancellationToken);
                if (!studentValidation.Success)
                {
                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = false,
                        Message = "Some students could not be found in the system",
                        StatusCode = studentValidation.StatusCode,
                        Errors = studentValidation.Errors
                    };
                }

                // Check for duplicates within the request using HashSet for O(n) performance
                var duplicatesInRequest = FindDuplicatesOptimized(requests);
                if (duplicatesInRequest.Any())
                {
                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = false,
                        Message = "You have duplicate attendance entries for the same student on the same date",
                        StatusCode = "400",
                        Errors = new { Duplicates = duplicatesInRequest }
                    };
                }

                // Get existing records for comparison - optimized with index usage
                var studentIds = requests.Select(r => r.StudentId).Distinct().ToList();
                var dates = requests.Select(r => r.Date.Date).Distinct().ToList();

                // Use AsNoTracking for better performance on read operations
                var existingRecords = await _applicationDbContext.Set<StudentSwipeAttendance>()
                    .AsNoTracking()
                    .Where(sa => !sa.IsDeleted
                        && studentIds.Contains(sa.StudentId)
                        && dates.Contains(sa.Date.Date))
                    .Select(sa => new
                    {
                        sa.Id,
                        sa.StudentId,
                        sa.Date,
                        sa.Status,
                        sa.Reason
                    })
                    .ToListAsync(cancellationToken);

                // Create lookup dictionary for O(1) access
                var existingRecordsDict = existingRecords
                    .ToDictionary(r => new { r.StudentId, Date = r.Date.Date });

                // Track statistics
                int insertedCount = 0;
                int updatedCount = 0;
                int unchangedCount = 0;
                var recordsToInsert = new List<StudentSwipeAttendance>(requests.Count);
                var recordsToUpdate = new List<(int Id, AttendanceStatus Status, string Reason)>(requests.Count);

                // Process each request - optimized with single pass
                foreach (var request in requests)
                {
                    var key = new { request.StudentId, Date = request.Date.Date };

                    if (existingRecordsDict.TryGetValue(key, out var existingRecord))
                    {
                        // Record exists - check for changes using struct comparison
                        bool statusChanged = existingRecord.Status != request.AttendanceStatus;
                        bool reasonChanged = !string.Equals(
                            existingRecord.Reason ?? string.Empty,
                            request.Reason ?? string.Empty,
                            StringComparison.Ordinal);

                        if (statusChanged || reasonChanged)
                        {
                            // Store update info (lightweight tuple)
                            recordsToUpdate.Add((
                                existingRecord.Id,
                                request.AttendanceStatus,
                                request.Reason
                            ));
                            updatedCount++;

                            _logger.LogDebug("{Method}: Updating attendance for Student {StudentId} on {Date}",
                                methodName, request.StudentId, request.Date.Date.ToString("yyyy-MM-dd"));
                        }
                        else
                        {
                            unchangedCount++;
                        }
                    }
                    else
                    {
                        // Record doesn't exist - prepare for insert
                        var newRecord = new StudentSwipeAttendance
                        {
                            StudentId = request.StudentId,
                            Date = request.Date.Date,
                            SwipeTime = DateTime.Now,
                            SwipeType = SwipeType.In,
                            Status = request.AttendanceStatus,
                            AtteandanceType = AtteandanceType.Manual,
                            Reason = request.Reason,
                            IsDeleted = false
                        };

                        recordsToInsert.Add(newRecord);
                        insertedCount++;
                    }
                }

                // Execute database operations in a transaction with batching
                using var transaction = await _applicationDbContext.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    // Insert new records in batches
                    if (recordsToInsert.Any())
                    {
                        await BulkInsertInBatches(recordsToInsert, processingBatchSize, cancellationToken);
                    }

                    // Update existing records in batches
                    if (recordsToUpdate.Any())
                    {
                        await BulkUpdateInBatches(recordsToUpdate, processingBatchSize, cancellationToken);
                    }

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation("{Method}: Bulk upsert completed - Inserted: {Inserted}, Updated: {Updated}, Unchanged: {Unchanged}",
                        methodName, insertedCount, updatedCount, unchangedCount);

                    var result = new BulkAttendanceResult
                    {
                        TotalProcessed = requests.Count,
                        Inserted = insertedCount,
                        Updated = updatedCount,
                        Unchanged = unchangedCount
                    };

                    // Build user-friendly success message
                    string successMessage = BuildSuccessMessage(insertedCount, updatedCount, unchangedCount);

                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = true,
                        Message = successMessage,
                        Data = result,
                        StatusCode = insertedCount > 0 ? "201" : "200"
                    };
                }
                catch (DbUpdateException dbEx)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(dbEx, "{Method}: Database error during bulk upsert, transaction rolled back", methodName);

                    return new ApiResult<BulkAttendanceResult>
                    {
                        Success = false,
                        Message = "We couldn't save the attendance records. Please try again",
                        StatusCode = "500",
                        Errors = new { Details = "A database error occurred. If this persists, please contact support" }
                    };
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);
                return new ApiResult<BulkAttendanceResult>
                {
                    Success = false,
                    Message = "The request was cancelled. Please try again",
                    StatusCode = "408",
                    Errors = new { Details = "Operation timed out" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error during bulk upsert for School {SchoolId}",
                    methodName, schoolId);

                return new ApiResult<BulkAttendanceResult>
                {
                    Success = false,
                    Message = "Something went wrong while saving attendance. Please try again",
                    StatusCode = "500",
                    Errors = new { Details = "An unexpected error occurred. Please contact support if this continues" }
                };
            }
        }


        public async Task<ApiResult<List<StudentMonthlyAttendanceResponse>>> GetAllStudentMonthlyAttendanceAsync(int schoolId, StudentAttendanceQuery query, CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetAllStudentMonthlyAttendanceAsync);

            if (query.Date.Month > DateTime.Now.Month)
            {
                return new ApiResult<List<StudentMonthlyAttendanceResponse>>
                {
                    Success = true,
                    Message = "No attendance mark for this date",
                    Data = new List<StudentMonthlyAttendanceResponse>(),
                    StatusCode = "200"
                };
            }

            try
            {
                _logger.LogDebug("{Method}: Retrieving monthly attendance for School: {SchoolId}, Class: {ClassId}, Division: {DivisionId}, Month: {Month}/{Year}",
                    methodName, schoolId, query.ClassId, query.DivisionId, query.Date.Month, query.Date.Year);

                // Get all students in the class/division
                var students = await _applicationDbContext.Students
                    .AsNoTracking()
                    .Where(s => s.SchoolId == schoolId && s.ClassId == query.ClassId && s.DivisionId == query.DivisionId && !s.IsDeleted)
                    .Select(s => new StudentMonthlyAttendanceResponse
                    {
                        Id = s.StudentId,
                        RollNo = s.RollNo,
                        StudentId = s.StudentId,
                        FirstName = s.FirstName,
                        MiddleName = s.MiddelName,
                        LastName = s.LastName,
                        AdmissionNumber = $"{s.AdmissionPrefix} {s.AdmissionNumber}",
                    })
                    .ToListAsync(cancellationToken);

                if (!students.Any())
                {
                    _logger.LogInformation("{Method}: No students found for the specified criteria", methodName);
                    return new ApiResult<List<StudentMonthlyAttendanceResponse>>
                    {
                        Success = true,
                        Message = "No students found in the specified class and division",
                        Data = new List<StudentMonthlyAttendanceResponse>(),
                        StatusCode = "200"
                    };
                }

                var studentIds = students.Select(s => s.StudentId).ToList();

                // Get the date range for the month
                var startDate = new DateTime(query.Date.Year, query.Date.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);

                var endDate = startDate.AddMonths(1).AddDays(-1);
                var today = DateTime.Now.Date;

                // Don't process future dates
                if (endDate > today)
                {
                    endDate = today;
                }

                // Get all attendance records for the month
                var studentAttendance = await _applicationDbContext.StudentSwipeAttendance
                    .AsNoTracking()
                    .Where(s => studentIds.Contains(s.StudentId)
                             && s.Date >= startDate
                             && s.Date <= endDate
                             && !s.IsDeleted)
                    .ToListAsync(cancellationToken);

                // Get holidays for the month
                var holidays = await _applicationDbContext.Holidays
                    .AsNoTracking()
                    .Where(h => h.SchoolId == schoolId
                             && h.StartDate <= endDate
                             && h.EndDate >= startDate)
                    .ToListAsync(cancellationToken);

                // Create a HashSet for quick holiday lookup
                var holidayDates = new HashSet<DateTime>();
                foreach (var holiday in holidays)
                {
                    // Add all dates in the holiday range
                    for (var date = holiday.StartDate.Date; date <= holiday.EndDate.Date; date = date.AddDays(1))
                    {
                        holidayDates.Add(date);
                    }
                }

                _logger.LogDebug("{Method}: Found {HolidayCount} holidays in the date range", methodName, holidayDates.Count);

                // Create attendance lookup dictionary for O(1) access
                var attendanceLookup = studentAttendance
                    .GroupBy(sa => new { sa.StudentId, Date = sa.Date.Date })
                    .ToDictionary(g => g.Key, g => g.First());

                // Process each student
                foreach (var student in students)
                {
                    var monthlyAttendanceList = new List<StudentDayAttendanceStatus>();

                    // Generate attendance for each day in the month
                    for (var currentDate = startDate.Date; currentDate <= endDate.Date; currentDate = currentDate.AddDays(1))
                    {
                        var isHoliday = holidayDates.Contains(currentDate);
                        var isWeekend = IsWeekend(currentDate);
                        var key = new { StudentId = student.StudentId, Date = currentDate };

                        if (attendanceLookup.TryGetValue(key, out var attendanceRecord))
                        {
                            // Attendance record exists
                            monthlyAttendanceList.Add(new StudentDayAttendanceStatus
                            {
                                Status = attendanceRecord.Status.ToString(),
                                Date = currentDate,
                                IsHoliday = isHoliday || isWeekend
                            });
                        }
                        else
                        {
                            // No attendance record - mark as Absent unless it's a holiday or weekend
                            var isAnyHoliday = isHoliday || isWeekend;
                            monthlyAttendanceList.Add(new StudentDayAttendanceStatus
                            {
                                Status = isAnyHoliday ? "Holiday" : "Absent",
                                Date = currentDate,
                                IsHoliday = isAnyHoliday
                            });
                        }
                    }

                    // Assign the complete monthly attendance list to the student
                    student.MonthlyAttendance = monthlyAttendanceList;
                }

                _logger.LogInformation("{Method}: Successfully retrieved monthly attendance for {StudentCount} students",
                    methodName, students.Count);

                return new ApiResult<List<StudentMonthlyAttendanceResponse>>
                {
                    Success = true,
                    Message = $"Successfully retrieved monthly attendance records for {students.Count} students",
                    Data = students,
                    StatusCode = "200"
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);
                return new ApiResult<List<StudentMonthlyAttendanceResponse>>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while retrieving monthly attendance for School: {SchoolId}, Class: {ClassId}, Division: {DivisionId}",
                    methodName, schoolId, query?.ClassId, query?.DivisionId);

                return new ApiResult<List<StudentMonthlyAttendanceResponse>>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving monthly attendance records",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        public async Task<ApiResult<studentattendancesummarydto>> GetStudentMonthlyAttendanceSummaryAsync(studentattendancemonthdto request, CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetStudentMonthlyAttendanceSummaryAsync);

            try
            {
                // Validate input
                var validationResult = ValidateStudentMonthlyRequest(request);
                if (!validationResult.Success)
                {
                    return validationResult;
                }

                _logger.LogDebug("{Method}: Retrieving monthly attendance summary for Student: {StudentId}, School: {SchoolId}, Month: {Month}/{Year}",
                    methodName, request.StudentId, request.schoolId, request.Month, request.Year);

                // Fetch student details
                var student = await _applicationDbContext.Students
                    .AsNoTracking()
                    .Include(s => s.Class)
                    .Include(s => s.Division)
                    .FirstOrDefaultAsync(s => s.StudentId == request.StudentId
                                           && s.SchoolId == request.schoolId
                                           && s.AcademicYearId == request.academicyearId
                                           && !s.IsDeleted, cancellationToken);

                if (student == null)
                {
                    _logger.LogWarning("{Method}: Student not found - StudentId: {StudentId}, SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                        methodName, request.StudentId, request.schoolId, request.academicyearId);
                    return new ApiResult<studentattendancesummarydto>
                    {
                        Success = false,
                        Message = "Student not found in the specified school and academic year",
                        StatusCode = "404",
                        Errors = new { Student = "Invalid student, school, or academic year combination" }
                    };
                }

                // Fetch academic year details
                var academicYear = await _applicationDbContext.AcademicYear
                    .AsNoTracking()
                    .FirstOrDefaultAsync(ay => ay.AcademicYearId == request.academicyearId
                                            && ay.SchoolId == request.schoolId, cancellationToken);

                if (academicYear == null)
                {
                    _logger.LogWarning("{Method}: Academic year not found - AcademicYearId: {AcademicYearId}, SchoolId: {SchoolId}",
                        methodName, request.academicyearId, request.schoolId);
                    return new ApiResult<studentattendancesummarydto>
                    {
                        Success = false,
                        Message = "Academic year not found",
                        StatusCode = "404",
                        Errors = new { AcademicYear = "Invalid academic year for the specified school" }
                    };
                }

                // Calculate date range for the month
                var startDate = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                var today = DateTime.Now.Date;

                // Don't process future dates beyond today
                if (endDate > today)
                {
                    endDate = today;
                }

                // Check if student was admitted before the month starts
                var admissionDate = student.AdmissionDate?.Date;
                if (admissionDate.HasValue && admissionDate > endDate)
                {
                    _logger.LogInformation("{Method}: Student admission date {AdmissionDate} is after the requested month {Month}/{Year}",
                        methodName, admissionDate.Value.ToString("yyyy-MM-dd"), request.Month, request.Year);

                    return new ApiResult<studentattendancesummarydto>
                    {
                        Success = true,
                        Message = "No attendance data available - student was not admitted during this month",
                        Data = new studentattendancesummarydto
                        {
                            academicyearname = $"{academicYear.StartDate.Year}-{academicYear.EndDate.Year}",
                            StudentId = student.StudentId,
                            RollNo = student.RollNo,
                            Name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                            AttendanceDetails = new List<AttendanceDetailsDTO>()
                        },
                        StatusCode = "200"
                    };
                }

                // Get student attendance records for the month
                var attendanceRecords = await _applicationDbContext.StudentSwipeAttendance
                    .AsNoTracking()
                    .Where(sa => sa.StudentId == request.StudentId
                              && sa.Date >= startDate
                              && sa.Date <= endDate
                              && !sa.IsDeleted)
                    .ToListAsync(cancellationToken);

                // Get holidays for the month
                var holidays = await _applicationDbContext.Holidays
                    .AsNoTracking()
                    .Where(h => h.SchoolId == request.schoolId
                             && h.StartDate <= endDate
                             && h.EndDate >= startDate)
                    .ToListAsync(cancellationToken);

                // Create a HashSet for quick holiday lookup
                var holidayDates = new HashSet<DateTime>();
                foreach (var holiday in holidays)
                {
                    for (var date = holiday.StartDate.Date; date <= holiday.EndDate.Date; date = date.AddDays(1))
                    {
                        holidayDates.Add(date);
                    }
                }

                _logger.LogDebug("{Method}: Found {AttendanceCount} attendance records and {HolidayCount} holiday dates for student {StudentId}",
                    methodName, attendanceRecords.Count, holidayDates.Count, request.StudentId);

                if (holidayDates.Any())
                {
                    _logger.LogDebug("{Method}: Holiday dates: {HolidayDates}",
                        methodName, string.Join(", ", holidayDates.Select(d => d.ToString("yyyy-MM-dd")).OrderBy(d => d)));
                }

                // Create attendance lookup dictionary for O(1) access
                var attendanceLookup = attendanceRecords
                    .GroupBy(ar => ar.Date.Date)
                    .ToDictionary(g => g.Key, g => g.First());

                // Build attendance details for each day in the month
                var attendanceDetails = new List<AttendanceDetailsDTO>();

                for (var currentDate = startDate.Date; currentDate <= endDate.Date; currentDate = currentDate.AddDays(1))
                {
                    string status;

                    // Check if student was admitted on or before this date
                    if (admissionDate.HasValue && currentDate < admissionDate.Value)
                    {
                        status = "NA"; // Not Applicable - student not admitted yet
                    }
                    else if (attendanceLookup.TryGetValue(currentDate, out var attendanceRecord))
                    {
                        // Attendance record exists - use the actual status
                        status = attendanceRecord.Status.ToString();
                        _logger.LogDebug("{Method}: Date {Date} - Found attendance record with status: {Status}",
                            methodName, currentDate.ToString("yyyy-MM-dd"), status);
                    }
                    else
                    {
                        // No attendance record exists
                        var isHoliday = holidayDates.Contains(currentDate);
                        var isWeekend = IsWeekend(currentDate);
                        var dayOfWeek = currentDate.DayOfWeek.ToString();

                        _logger.LogDebug("{Method}: Date {Date} ({DayOfWeek}) - No attendance record. IsHoliday: {IsHoliday}, IsWeekend: {IsWeekend}, IsToday: {IsToday}",
                            methodName, currentDate.ToString("yyyy-MM-dd"), dayOfWeek, isHoliday, isWeekend, currentDate.Date == today);

                        if (isHoliday || isWeekend)
                        {
                            status = "Holiday";
                        }
                        else if (currentDate.Date >= today)
                        {
                            status = "NotMarked"; // Future date - not marked yet
                        }
                        else
                        {
                            status = "Absent"; // Past date with no record
                        }
                    }

                    attendanceDetails.Add(new AttendanceDetailsDTO
                    {
                        Date = DateOnly.FromDateTime(currentDate),
                        Status = status
                    });
                }

                var response = new studentattendancesummarydto
                {
                    academicyearname = $"{academicYear.StartDate.Year}-{academicYear.EndDate.Year}",
                    StudentId = student.StudentId,
                    RollNo = student.RollNo,
                    Name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}",
                    AttendanceDetails = attendanceDetails
                };

                _logger.LogInformation("{Method}: Successfully retrieved monthly attendance summary for Student {StudentId} - {TotalDays} days processed",
                    methodName, request.StudentId, attendanceDetails.Count);

                return new ApiResult<studentattendancesummarydto>
                {
                    Success = true,
                    Message = $"Successfully retrieved monthly attendance summary for {attendanceDetails.Count} days",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);
                return new ApiResult<studentattendancesummarydto>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while retrieving monthly attendance summary for Student: {StudentId}, School: {SchoolId}",
                    methodName, request.StudentId, request.schoolId);

                return new ApiResult<studentattendancesummarydto>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving monthly attendance summary",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        public async Task<ApiResult<StudentAttendanceDetailsSimpleResponseDto>> GetStudentAttendanceDetailsAsync(int studentId, int schoolId, int academicyearId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetStudentAttendanceDetailsAsync);

            try
            {
                // Validate input parameters
                var validationResult = ValidateStudentAttendanceDetailsRequest(studentId, schoolId, academicyearId, startDate, endDate);
                if (!validationResult.Success)
                {
                    return validationResult;
                }

                _logger.LogDebug("{Method}: Retrieving attendance details for Student: {StudentId}, School: {SchoolId}, DateRange: {StartDate} to {EndDate}",
                    methodName, studentId, schoolId, startDate.ToString("yyyy-MM-dd"), endDate.ToString("yyyy-MM-dd"));

                // Convert DateOnly to DateTime for database queries
                var startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
                var endDateTime = endDate.ToDateTime(TimeOnly.MaxValue);

                // Verify student exists in the specified school and academic year
                var student = await _applicationDbContext.Students
                    .AsNoTracking()
                    .Include(s => s.AcademicYear)
                    .FirstOrDefaultAsync(s => s.StudentId == studentId
                                           && s.SchoolId == schoolId
                                           && s.AcademicYearId == academicyearId
                                           && !s.IsDeleted, cancellationToken);

                if (student == null)
                {
                    _logger.LogWarning("{Method}: Student not found - StudentId: {StudentId}, SchoolId: {SchoolId}, AcademicYearId: {AcademicYearId}",
                        methodName, studentId, schoolId, academicyearId);
                    return new ApiResult<StudentAttendanceDetailsSimpleResponseDto>
                    {
                        Success = false,
                        Message = "Student not found in the specified school and academic year",
                        StatusCode = "404",
                        Errors = new { Student = "Invalid student, school, or academic year combination" }
                    };
                }

                // Get student attendance records for the date range
                var attendanceRecords = await _applicationDbContext.StudentSwipeAttendance
                    .AsNoTracking()
                    .Where(sa => sa.StudentId == studentId
                              && sa.Date >= startDateTime
                              && sa.Date <= endDateTime
                              && !sa.IsDeleted)
                    .OrderBy(sa => sa.Date)
                    .ToListAsync(cancellationToken);

                // Get holidays for the date range
                var holidays = await _applicationDbContext.Holidays
                    .AsNoTracking()
                    .Where(h => h.SchoolId == schoolId
                             && h.StartDate <= endDateTime
                             && h.EndDate >= startDateTime)
                    .ToListAsync(cancellationToken);

                // Create a HashSet for quick holiday lookup
                var holidayDates = new HashSet<DateTime>();
                foreach (var holiday in holidays)
                {
                    for (var date = holiday.StartDate.Date; date <= holiday.EndDate.Date; date = date.AddDays(1))
                    {
                        holidayDates.Add(date);
                    }
                }

                _logger.LogDebug("{Method}: Found {AttendanceCount} attendance records and {HolidayCount} holiday dates for student {StudentId}",
                    methodName, attendanceRecords.Count, holidayDates.Count, studentId);

                // Create attendance lookup dictionary for O(1) access
                var attendanceLookup = attendanceRecords
                    .GroupBy(ar => ar.Date.Date)
                    .ToDictionary(g => g.Key, g => g.First());

                // Build simplified attendance details for each day in the date range
                var attendanceDetails = new List<SimpleAttendanceDetailsDto>();
                var today = DateTime.Now.Date;

                // Check if student was admitted before the date range starts
                var admissionDate = student.AdmissionDate?.Date;

                for (var currentDate = startDateTime.Date; currentDate <= endDateTime.Date; currentDate = currentDate.AddDays(1))
                {
                    string status;

                    var isHoliday = holidayDates.Contains(currentDate);
                    var isWeekend = IsWeekend(currentDate);

                    // Check if student was admitted on or before this date
                    if (admissionDate.HasValue && currentDate < admissionDate.Value)
                    {
                        status = "NA"; // Not Applicable - student not admitted yet
                    }
                    else if (attendanceLookup.TryGetValue(currentDate, out var attendanceRecord))
                    {
                        // Attendance record exists - use the actual status
                        status = attendanceRecord.Status.ToString();
                    }
                    else
                    {
                        // No attendance record exists
                        if (isHoliday || isWeekend)
                        {
                            status = "Holiday";
                        }
                        else if (currentDate >= today)
                        {
                            status = "NotMarked"; // Future date - not marked yet
                        }
                        else
                        {
                            status = "Absent"; // Past date with no record
                        }
                    }

                    attendanceDetails.Add(new SimpleAttendanceDetailsDto
                    {
                        date = DateOnly.FromDateTime(currentDate),
                        status = status
                    });
                }

                // Build the simplified response DTO
                var response = new StudentAttendanceDetailsSimpleResponseDto
                {
                    academicyearname = student.AcademicYear != null ? $"{student.AcademicYear.StartDate.Year}-{student.AcademicYear.EndDate.Year}" : "Unknown",
                    studentId = student.StudentId,
                    rollNo = student.RollNo,
                    name = $"{student.FirstName} {(string.IsNullOrWhiteSpace(student.MiddelName) ? "" : student.MiddelName + " ")}{student.LastName}".Trim(),
                    gender = (int)(student.Gender ?? SMSystem.Entity.Models.Shared.Gender.Male), // Default to Male (0) if gender is null
                    attendanceDetails = attendanceDetails
                };

                _logger.LogInformation("{Method}: Successfully retrieved simplified attendance details for Student {StudentId} - {TotalDays} days processed",
                    methodName, studentId, attendanceDetails.Count);

                return new ApiResult<StudentAttendanceDetailsSimpleResponseDto>
                {
                    Success = true,
                    Message = $"Successfully retrieved attendance details for {attendanceDetails.Count} days",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled", methodName);
                return new ApiResult<StudentAttendanceDetailsSimpleResponseDto>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while retrieving attendance details for Student: {StudentId}, School: {SchoolId}",
                    methodName, studentId, schoolId);

                return new ApiResult<StudentAttendanceDetailsSimpleResponseDto>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving attendance details",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }
        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Checks if the given date falls on a weekend (Saturday or Sunday)
        /// </summary>
        /// <param name="date">The date to check</param>
        /// <returns>True if the date is Saturday or Sunday, otherwise false</returns>
        private static bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
        }

        private async Task<ApiResult<List<StudentAttendanceResponse>>> ValidateEntitiesExist(
            int schoolId,
            StudentAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(ValidateEntitiesExist);

            // Verify school exists
            var schoolExists = await _applicationDbContext.Schools
                .AnyAsync(s => s.Id == schoolId, cancellationToken);

            if (!schoolExists)
            {
                _logger.LogWarning("{Method}: School with ID {SchoolId} not found", methodName, schoolId);
                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = false,
                    Message = $"School with ID {schoolId} does not exist",
                    StatusCode = "404",
                    Errors = new { SchoolId = "Invalid school ID" }
                };
            }

            // Verify class exists
            var classExists = await _applicationDbContext.Classes
                .AnyAsync(c => c.ClassId == query.ClassId && c.SchoolId == schoolId, cancellationToken);

            if (!classExists)
            {
                _logger.LogWarning("{Method}: Class with ID {ClassId} not found in School {SchoolId}",
                    methodName, query.ClassId, schoolId);
                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = false,
                    Message = $"Class with ID {query.ClassId} does not exist in the specified school",
                    StatusCode = "404",
                    Errors = new { ClassId = "Invalid class ID" }
                };
            }

            // Verify division exists
            var divisionExists = await _applicationDbContext.Divisions
                .AnyAsync(d => d.DivisionId == query.DivisionId && d.ClassId == query.ClassId, cancellationToken);

            if (!divisionExists)
            {
                _logger.LogWarning("{Method}: Division with ID {DivisionId} not found in Class {ClassId}",
                    methodName, query.DivisionId, query.ClassId);
                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = false,
                    Message = $"Division with ID {query.DivisionId} does not exist in the specified class",
                    StatusCode = "404",
                    Errors = new { DivisionId = "Invalid division ID" }
                };
            }

            return new ApiResult<List<StudentAttendanceResponse>> { Success = true };
        }

        private async Task<List<dynamic>> GetStudentsWithDetails(
            int schoolId,
            StudentAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetStudentsWithDetails);

            var students = await _applicationDbContext.Students
                .AsNoTracking()
                .Where(s => s.SchoolId == schoolId
                         && s.ClassId == query.ClassId
                         && s.DivisionId == query.DivisionId
                         && !s.IsDeleted)
                .Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    s.AdmissionPrefix,
                    s.AdmissionNumber,
                    s.RollNo,
                    s.ClassId,

                    ClassName = s.Class != null ? s.Class.Name : "Unknown",
                    s.DivisionId,
                    DivisionName = s.Division != null ? s.Division.Name : "Unknown"
                })
                .ToListAsync(cancellationToken);

            _logger.LogDebug("{Method}: Found {StudentCount} students", methodName, students.Count);

            return students.Cast<dynamic>().ToList();
        }

        private async Task<List<StudentAttendanceResponse>> BuildAttendanceResponses(
            List<dynamic> students,
            DateTime date,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(BuildAttendanceResponses);

            var attendanceDate = date.Date;
            var studentIds = students.Select(s => (int)s.StudentId).ToList();

            // Retrieve all swipe attendance records in a single query
            // Select only the fields we need to avoid type conversion issues
            var swipeRecords = await _applicationDbContext.Set<StudentSwipeAttendance>()
                .AsNoTracking()
                .Where(sa => studentIds.Contains(sa.StudentId)
                          && sa.Date.Date == attendanceDate && !sa.IsDeleted)
                .OrderBy(sa => sa.StudentId)
                .ThenBy(sa => sa.SwipeTime)
                .Select(sa => new
                {
                    sa.Id,
                    sa.StudentId,
                    sa.SwipeTime,
                    sa.SwipeType,
                    sa.Status,
                    sa.AtteandanceType,
                    sa.Reason
                })
                .ToListAsync(cancellationToken);

            _logger.LogInformation("{Method}: Found {SwipeCount} swipe records for {StudentCount} students",
                methodName, swipeRecords.Count, students.Count);

            // Group swipe records by student for efficient lookup
            var swipeRecordsByStudent = swipeRecords
                .GroupBy(sr => sr.StudentId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var responses = new List<StudentAttendanceResponse>();
            int presentCount = 0;
            int absentCount = 0;

            // Build attendance response for each student
            foreach (var student in students)
            {
                var studentId = (int)student.StudentId;
                var hasSwipeRecord = swipeRecordsByStudent.TryGetValue(studentId, out var studentSwipes);

                // Get the first IN swipe and last OUT swipe if available
                var inSwipe = studentSwipes?.FirstOrDefault(s => s.SwipeType == SwipeType.In);
                // var outSwipe = studentSwipes?.LastOrDefault(s => s.SwipeType == SwipeType.Out);

                // Use the first swipe record for basic attendance info if IN swipe is not available
                var primarySwipe = inSwipe ?? studentSwipes?.FirstOrDefault();

                // Determine attendance status
                // If at least one swipe record exists, use the attendance status from the swipe record
                // If no swipe records exist, mark as Absent
                var attendanceStatus = hasSwipeRecord && primarySwipe != null
                    ? primarySwipe.Status
                    : AttendanceStatus.Absent;

                // Check if it's a weekend and no attendance record exists
                var isWeekendHoliday = !hasSwipeRecord && IsWeekend(attendanceDate);

                var response = new StudentAttendanceResponse
                {
                    StudentId = studentId,
                    StudentAdmission = $"{student.AdmissionPrefix} {student.AdmissionNumber}",
                    RollNo = student.RollNo,
                    FirstName = student.FirstName,
                    MiddleName = student.MiddelName,
                    LastName = student.LastName,
                    ClassId = student.ClassId ?? 0,
                    ClassName = student.ClassName,
                    DivisionId = student.DivisionId ?? 0,
                    DivisionName = student.DivisionName ?? "Unknown",
                    AttendanceStatus = attendanceStatus, // Use the actual status from swipe record, or Absent if no swipe record exists
                    StudentSwipeData = primarySwipe != null ? new StudentSwipeData
                    {
                        Id = primarySwipe.Id,
                        SwipeType = primarySwipe.SwipeType,
                        SwipeTime = primarySwipe.SwipeTime,
                        AtteandanceType = primarySwipe.AtteandanceType,
                        Reason = primarySwipe.Reason
                    } : null,
                    IsHoliday = isWeekendHoliday
                };

                responses.Add(response);

                // Track counts for logging
                if (attendanceStatus == AttendanceStatus.Present)
                    presentCount++;
                else
                    absentCount++;
            }

            _logger.LogInformation("{Method}: Built attendance responses - Total: {Total}, Present: {Present}, Absent: {Absent}",
                methodName, responses.Count, presentCount, absentCount);

            return responses;
        }

        /// <summary>
        /// Validates the attendance query parameters
        /// </summary>
        /// <param name="schoolId">School identifier</param>
        /// <param name="query">Attendance query parameters</param>
        /// <returns>ApiResult indicating validation success or failure</returns>
        private static ApiResult<List<StudentAttendanceResponse>> ValidateAttendanceQuery(int schoolId, StudentAttendanceQuery query)
        {
            if (query == null)
            {
                return new ApiResult<List<StudentAttendanceResponse>>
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

            if (query.ClassId <= 0)
            {
                businessErrors.Add("ClassId", "Class ID must be a positive integer");
            }

            if (query.DivisionId <= 0)
            {
                businessErrors.Add("DivisionId", "Division ID must be a positive integer");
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
                return new ApiResult<List<StudentAttendanceResponse>>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<List<StudentAttendanceResponse>> { Success = true };
        }

        private static ApiResult<string> ValidateBulkAttendanceInput(int schoolId, List<CreateStudentAttendanceRequest> requests)
        {
            if (requests == null || !requests.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "No attendance records were provided",
                    StatusCode = "400",
                    Errors = new { Records = "Please provide at least one attendance record" }
                };
            }

            if (schoolId <= 0)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Please select a valid school",
                    StatusCode = "400",
                    Errors = new { SchoolId = "School ID must be greater than 0" }
                };
            }

            // Limit check
            if (requests.Count > 1000)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"You can only submit up to 1,000 attendance records at once. You submitted {requests.Count}",
                    StatusCode = "400",
                    Errors = new { Records = "Please reduce the number of records and try again" }
                };
            }

            // Validate each request - optimized to stop at first 10 errors
            var invalidRecords = new List<object>();
            for (int i = 0; i < requests.Count && invalidRecords.Count < 10; i++)
            {
                var request = requests[i];

                if (request.StudentId <= 0)
                {
                    invalidRecords.Add(new { Row = i + 1, Issue = "Missing or invalid student ID" });
                }
                else if (request.Date == default)
                {
                    invalidRecords.Add(new { Row = i + 1, Issue = "Missing date" });
                }
                else if (request.Date.Date > DateTime.Now.Date)
                {
                    invalidRecords.Add(new { Row = i + 1, Issue = "Date cannot be in the future" });
                }
            }

            if (invalidRecords.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Some attendance records are incomplete or invalid",
                    StatusCode = "400",
                    Errors = new
                    {
                        InvalidRecords = invalidRecords,
                        Note = invalidRecords.Count >= 10 ? "Showing first 10 errors only" : null
                    }
                };
            }

            return new ApiResult<string> { Success = true };
        }

        private static List<string> ValidateSingleAttendanceRequest(CreateStudentAttendanceRequest request)
        {
            var requestErrors = new List<string>();

            if (request.StudentId <= 0)
            {
                requestErrors.Add("Student ID must be a positive integer");
            }

            if (request.Date == default)
            {
                requestErrors.Add("Date is required");
            }

            // Normalize both dates to remove time component for accurate comparison
            if (request.Date.Date > DateTime.Now.Date)
            {
                requestErrors.Add("Date cannot be in the future");
            }

            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                requestErrors.Add("Reason is required");
            }

            if (!Enum.IsDefined(typeof(AttendanceStatus), request.AttendanceStatus))
            {
                requestErrors.Add("Invalid attendance status");
            }

            return requestErrors;
        }

        private async Task<ApiResult<string>> ValidateStudentsExist(
            int schoolId,
            List<CreateStudentAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(ValidateStudentsExist);

            var studentIds = requests.Select(r => r.StudentId).Distinct().ToList();

            // Fetch all students in a single query for efficiency
            var existingStudents = await _applicationDbContext.Students
                .AsNoTracking()
                .Where(s => studentIds.Contains(s.StudentId) && s.SchoolId == schoolId)
                .Select(s => s.StudentId)
                .ToListAsync(cancellationToken);

            var missingStudentIds = studentIds.Except(existingStudents).ToList();

            if (missingStudentIds.Any())
            {
                _logger.LogWarning("{Method}: Students not found in School {SchoolId}: {StudentIds}",
                    methodName, schoolId, string.Join(", ", missingStudentIds));

                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"One or more students do not exist in school {schoolId}",
                    StatusCode = "404",
                    Errors = new { InvalidStudentIds = missingStudentIds }
                };
            }

            _logger.LogDebug("{Method}: All {Count} students validated successfully", methodName, studentIds.Count);
            return new ApiResult<string> { Success = true };
        }

        private async Task<ApiResult<string>> CheckAttendanceConflicts(
            List<CreateStudentAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(CheckAttendanceConflicts);

            // Group requests by student and date to find duplicates within the request
            var duplicatesInRequest = requests
                .GroupBy(r => new { r.StudentId, Date = r.Date.Date })
                .Where(g => g.Count() > 1)
                .Select(g => new { g.Key.StudentId, g.Key.Date })
                .ToList();

            if (duplicatesInRequest.Any())
            {
                _logger.LogWarning("{Method}: Duplicate entries found in request for students: {Duplicates}",
                    methodName, string.Join(", ", duplicatesInRequest.Select(d => $"Student {d.StudentId} on {d.Date:yyyy-MM-dd}")));

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Duplicate attendance records found in request",
                    StatusCode = "409",
                    Errors = new { Duplicates = duplicatesInRequest }
                };
            }

            // Check for existing records in database
            // Extract student IDs and dates for efficient querying
            var studentIds = requests.Select(r => r.StudentId).Distinct().ToList();
            var dates = requests.Select(r => r.Date.Date).Distinct().ToList();

            // Query database for any existing records matching the student IDs and dates
            var existingRecords = await _applicationDbContext.Set<StudentSwipeAttendance>()
                .AsNoTracking()
                .Where(sa => !sa.IsDeleted)
                .Where(sa => studentIds.Contains(sa.StudentId))
                .Where(sa => dates.Contains(sa.Date.Date))
                .Select(sa => new { sa.StudentId, Date = sa.Date.Date })
                .ToListAsync(cancellationToken);

            // Check if any existing records match the request pairs
            var requestPairs = requests
                .Select(r => new { r.StudentId, Date = r.Date.Date })
                .Distinct()
                .ToHashSet();

            var conflicts = existingRecords
                .Where(er => requestPairs.Contains(new { er.StudentId, er.Date }))
                .ToList();

            if (conflicts.Any())
            {
                _logger.LogWarning("{Method}: Attendance records already exist for: {Existing}",
                    methodName, string.Join(", ", conflicts.Select(e => $"Student {e.StudentId} on {e.Date:yyyy-MM-dd}")));

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Attendance records already exist for one or more students on the specified dates",
                    StatusCode = "409",
                    Errors = new { ExistingRecords = conflicts }
                };
            }

            _logger.LogDebug("{Method}: No conflicts found", methodName);
            return new ApiResult<string> { Success = true };
        }

        private async Task<ApiResult<string>> InsertAttendanceRecords(
            List<CreateStudentAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(InsertAttendanceRecords);

            // Use transaction for data integrity
            using var transaction = await _applicationDbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var attendanceRecords = requests.Select(request => new StudentSwipeAttendance
                {
                    StudentId = request.StudentId,
                    Date = request.Date.Date,
                    SwipeTime = DateTime.Now,
                    SwipeType = SwipeType.In, // Default to In for manual attendance
                    Status = request.AttendanceStatus,
                    AtteandanceType = AtteandanceType.Manual,
                    Reason = request.Reason,
                    IsDeleted = false
                }).ToList();

                await _applicationDbContext.Set<StudentSwipeAttendance>().AddRangeAsync(attendanceRecords, cancellationToken);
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
                throw new InvalidOperationException("Failed to insert attendance records due to database error", dbEx);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "{Method}: Unexpected error while inserting attendance records, transaction rolled back", methodName);
                throw new InvalidOperationException("Failed to insert attendance records", ex);
            }
        }

        /// <summary>
        /// Validates a single student attendance edit request
        /// </summary>
        private static ApiResult<string> ValidateSingleEditRequest(int schoolId, CreateStudentAttendanceRequest request)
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

            if (request.StudentId <= 0)
            {
                errors.Add("StudentId", "Student ID must be a positive integer");
            }

            if (request.Date == default)
            {
                errors.Add("Date", "Date is required");
            }

            if (request.Date.Date > DateTime.Now.Date)
            {
                errors.Add("Date", "Date cannot be in the future");
            }

            if (!Enum.IsDefined(typeof(AttendanceStatus), request.AttendanceStatus))
            {
                errors.Add("AttendanceStatus", "Invalid attendance status");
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
        private static bool HasStudentAttendanceChanges(StudentSwipeAttendance existing, CreateStudentAttendanceRequest request)
        {
            // Check if status changed
            var statusChanged = existing.Status != request.AttendanceStatus;

            // Check if reason changed (handle null comparison)
            var reasonChanged = !string.Equals(existing.Reason ?? string.Empty, request.Reason ?? string.Empty, StringComparison.Ordinal);

            return statusChanged || reasonChanged;
        }

        /// <summary>
        /// Logs detailed information about attendance changes for audit trail
        /// </summary>
        private void LogStudentAttendanceChanges(string methodName, StudentSwipeAttendance existing, CreateStudentAttendanceRequest request)
        {
            var changes = new List<string>();

            // Log status change
            if (existing.Status != request.AttendanceStatus)
            {
                changes.Add($"Status: {existing.Status} → {request.AttendanceStatus}");
            }

            // Log reason change
            if (!string.Equals(existing.Reason ?? string.Empty, request.Reason ?? string.Empty, StringComparison.Ordinal))
            {
                changes.Add($"Reason: '{existing.Reason ?? "(empty)"}' → '{request.Reason ?? "(empty)"}'");
            }

            if (changes.Any())
            {
                _logger.LogInformation("{Method}: Updating attendance for Student: {StudentId}, Date: {Date}, Changes: {Changes}",
                    methodName, request.StudentId, request.Date.ToString("yyyy-MM-dd"), string.Join(", ", changes));
            }
        }

        /// <summary>
        /// Builds a user-friendly success message based on operation results
        /// </summary>
        private static string BuildSuccessMessage(int inserted, int updated, int unchanged)
        {
            var parts = new List<string>();

            if (inserted > 0)
            {
                parts.Add($"{inserted} new attendance record{(inserted > 1 ? "s" : "")} added");
            }

            if (updated > 0)
            {
                parts.Add($"{updated} existing record{(updated > 1 ? "s" : "")} updated");
            }

            if (unchanged > 0 && inserted == 0 && updated == 0)
            {
                return "No changes were needed. All attendance records are already up to date";
            }

            if (parts.Count == 0)
            {
                return "Attendance records processed successfully";
            }

            if (parts.Count == 1)
            {
                return $"Success! {parts[0]}";
            }

            return $"Success! {string.Join(" and ", parts)}";
        }

        /// <summary>
        /// Optimized duplicate detection using HashSet for O(n) performance
        /// </summary>
        private static List<object> FindDuplicatesOptimized(List<CreateStudentAttendanceRequest> requests)
        {
            var seen = new HashSet<(int StudentId, DateTime Date)>();
            var duplicates = new List<object>();

            foreach (var request in requests)
            {
                var key = (request.StudentId, request.Date.Date);
                if (!seen.Add(key))
                {
                    duplicates.Add(new { request.StudentId, Date = request.Date.Date });
                }
            }

            return duplicates;
        }

        /// <summary>
        /// Optimized student validation using a single query with IN clause
        /// </summary>
        private async Task<ApiResult<string>> ValidateStudentsExistOptimized(
            int schoolId,
            List<CreateStudentAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(ValidateStudentsExistOptimized);

            var studentIds = requests.Select(r => r.StudentId).Distinct().ToList();

            // Use AsNoTracking for read-only query and select only the ID
            var existingStudents = await _applicationDbContext.Students
                .AsNoTracking()
                .Where(s => !s.IsDeleted && s.SchoolId == schoolId && studentIds.Contains(s.StudentId))
                .Select(s => s.StudentId)
                .ToListAsync(cancellationToken);

            // Use HashSet for O(1) lookup instead of Except which is O(n*m)
            var existingStudentsSet = new HashSet<int>(existingStudents);
            var missingStudentIds = studentIds.Where(id => !existingStudentsSet.Contains(id)).ToList();

            if (missingStudentIds.Any())
            {
                var count = missingStudentIds.Count;
                _logger.LogWarning("{Method}: {Count} student(s) not found in School {SchoolId}: {StudentIds}",
                    methodName, count, schoolId, string.Join(", ", missingStudentIds.Take(10))); // Log only first 10

                return new ApiResult<string>
                {
                    Success = false,
                    Message = count == 1
                        ? "1 student could not be found in this school"
                        : $"{count} students could not be found in this school",
                    StatusCode = "404",
                    Errors = new
                    {
                        MissingStudents = missingStudentIds.Take(50).ToList(), // Return only first 50 for response size
                        TotalMissing = count,
                        Suggestion = "Please verify the student IDs and try again"
                    }
                };
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Bulk insert records in batches to avoid memory issues
        /// </summary>
        private async Task BulkInsertInBatches(
            List<StudentSwipeAttendance> recordsToInsert,
            int batchSize,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(BulkInsertInBatches);

            for (int i = 0; i < recordsToInsert.Count; i += batchSize)
            {
                var batch = recordsToInsert.Skip(i).Take(batchSize).ToList();

                await _applicationDbContext.Set<StudentSwipeAttendance>().AddRangeAsync(batch, cancellationToken);
                await _applicationDbContext.SaveChangesAsync(cancellationToken);

                _logger.LogDebug("{Method}: Inserted batch {BatchNumber} ({Count} records)",
                    methodName, (i / batchSize) + 1, batch.Count);
            }
        }

        /// <summary>
        /// Bulk update records in batches
        /// </summary>
        private async Task BulkUpdateInBatches(
            List<(int Id, AttendanceStatus Status, string Reason)> recordsToUpdate,
            int batchSize,
            CancellationToken cancellationToken)
        {
            const string methodName = nameof(BulkUpdateInBatches);

            for (int i = 0; i < recordsToUpdate.Count; i += batchSize)
            {
                var batch = recordsToUpdate.Skip(i).Take(batchSize).ToList();
                var ids = batch.Select(r => r.Id).ToList();

                // Fetch entities to update
                var entitiesToUpdate = await _applicationDbContext.Set<StudentSwipeAttendance>()
                    .Where(sa => ids.Contains(sa.Id))
                    .ToListAsync(cancellationToken);

                // Create lookup for batch updates
                var updateLookup = batch.ToDictionary(b => b.Id);

                // Update entities
                foreach (var entity in entitiesToUpdate)
                {
                    if (updateLookup.TryGetValue(entity.Id, out var updateInfo))
                    {
                        entity.Status = updateInfo.Status;
                        entity.AtteandanceType = AtteandanceType.Manual;
                        entity.Reason = updateInfo.Reason;
                    }
                }

                _applicationDbContext.Set<StudentSwipeAttendance>().UpdateRange(entitiesToUpdate);
                await _applicationDbContext.SaveChangesAsync(cancellationToken);

                _logger.LogDebug("{Method}: Updated batch {BatchNumber} ({Count} records)",
                    methodName, (i / batchSize) + 1, batch.Count);
            }
        }

        /// <summary>
        /// Validates the student monthly attendance request parameters
        /// </summary>
        /// <param name="request">The student monthly attendance request</param>
        /// <returns>ApiResult indicating validation success or failure</returns>
        private static ApiResult<studentattendancesummarydto> ValidateStudentMonthlyRequest(studentattendancemonthdto request)
        {
            if (request == null)
            {
                return new ApiResult<studentattendancesummarydto>
                {
                    Success = false,
                    Message = "Request cannot be null",
                    StatusCode = "400",
                    Errors = new { Request = "Request is required" }
                };
            }

            var businessErrors = new Dictionary<string, string>();

            if (request.StudentId <= 0)
            {
                businessErrors.Add("StudentId", "Student ID must be a positive integer");
            }

            if (request.schoolId <= 0)
            {
                businessErrors.Add("SchoolId", "School ID must be a positive integer");
            }

            if (request.academicyearId <= 0)
            {
                businessErrors.Add("AcademicYearId", "Academic Year ID must be a positive integer");
            }

            if (request.Month < 1 || request.Month > 12)
            {
                businessErrors.Add("Month", "Month must be between 1 and 12");
            }

            if (request.Year < 1900 || request.Year > DateTime.Now.Year + 1)
            {
                businessErrors.Add("Year", $"Year must be between 1900 and {DateTime.Now.Year + 1}");
            }

            // Don't allow future months beyond current month
            var requestDate = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            var currentDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            if (requestDate > currentDate)
            {
                businessErrors.Add("Date", "Cannot retrieve attendance for future months");
            }

            if (businessErrors.Any())
            {
                return new ApiResult<studentattendancesummarydto>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<studentattendancesummarydto> { Success = true };
        }

        /// <summary>
        /// Validates the student attendance details request parameters
        /// </summary>
        /// <param name="studentId">Student identifier</param>
        /// <param name="schoolId">School identifier</param>
        /// <param name="academicyearId">Academic year identifier</param>
        /// <param name="startDate">Start date of the range</param>
        /// <param name="endDate">End date of the range</param>
        /// <returns>ApiResult indicating validation success or failure</returns>
        private static ApiResult<StudentAttendanceDetailsSimpleResponseDto> ValidateStudentAttendanceDetailsRequest(int studentId, int schoolId, int academicyearId, DateOnly startDate, DateOnly endDate)
        {
            var businessErrors = new Dictionary<string, string>();

            if (studentId <= 0)
            {
                businessErrors.Add("StudentId", "Student ID must be a positive integer");
            }

            if (schoolId <= 0)
            {
                businessErrors.Add("SchoolId", "School ID must be a positive integer");
            }

            if (academicyearId <= 0)
            {
                businessErrors.Add("AcademicYearId", "Academic Year ID must be a positive integer");
            }

            if (startDate == default)
            {
                businessErrors.Add("StartDate", "Start date is required");
            }

            if (endDate == default)
            {
                businessErrors.Add("EndDate", "End date is required");
            }

            if (startDate > endDate)
            {
                businessErrors.Add("DateRange", "Start date must be before or equal to end date");
            }

            // Don't allow date ranges too far in the future
            var maxFutureDate = DateOnly.FromDateTime(DateTime.Now.AddMonths(1));
            if (startDate > maxFutureDate)
            {
                businessErrors.Add("StartDate", "Start date cannot be more than 1 month in the future");
            }

            // Limit the date range to prevent performance issues (e.g., max 1 year)
            var daysDifference = endDate.DayNumber - startDate.DayNumber;
            if (daysDifference > 365)
            {
                businessErrors.Add("DateRange", "Date range cannot exceed 365 days");
            }

            if (businessErrors.Any())
            {
                return new ApiResult<StudentAttendanceDetailsSimpleResponseDto>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<StudentAttendanceDetailsSimpleResponseDto> { Success = true };
        }

        #endregion
    }
}