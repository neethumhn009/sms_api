using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.RfidDTO;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class RfidRepository : IRfidRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RfidRepository> _logger;

        public RfidRepository(ApplicationDbContext context, ILogger<RfidRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ApiResult<RfidAssignmentResponse>> AssignRfidToPerson(int schoolId, RfidAssignmentRequest request, CancellationToken cancellationToken)
        {
            const string methodName = nameof(AssignRfidToPerson);

            try
            {
                // validate school ID
                if (schoolId <= 0)
                {
                    _logger.LogWarning("Invalid school ID {SchoolId} provided for RFID assignment", schoolId);

                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "Invalid school ID provided",
                        StatusCode = "400",
                        Errors = new { SchoolId = "School ID must be a positive integer" }
                    };
                }

                var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);
                if (school == null)
                {
                    _logger.LogWarning("School ID {SchoolId} does not exist for RFID assignment", schoolId);

                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "School does not exist",
                        StatusCode = "404",
                        Errors = new { SchoolId = "School not found" }
                    };
                }
                

                // checking the person existence based on person type

                if (request.PersonType == PersonType.Student)
                {
                    var student = await _context.Students
                        .AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StudentId.ToString() == request.PersonId && s.SchoolId == schoolId && !s.IsDeleted, cancellationToken);

                    if (student == null)
                    {
                        return new ApiResult<RfidAssignmentResponse>
                        {
                            Success = false,
                            Message = "Student not found",
                            StatusCode = "404",
                            Errors = new { StudentId = "Student not found" }
                        };
                    }
                }

                if (request.PersonType == PersonType.Staff)
                {
                    var staff = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(s => s.Id == request.PersonId && s.SchoolId == schoolId && !s.IsDeleted, cancellationToken);

                    if (staff == null)
                    {
                        return new ApiResult<RfidAssignmentResponse>
                        {
                            Success = false,
                            Message = "Staff not found",
                            StatusCode = "404",
                            Errors = new { StaffId = "Staff not found" }
                        };
                    }
                }


                // Input validation
                var validationResult = ValidateAssignmentRequest(request);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("Validation failed for {Method} with errors: {Errors}",
                        methodName, string.Join(", ", validationResult.Errors?.ToString() ?? "Unknown errors"));
                    return validationResult;
                }

                // Check if RFID already exists
                var existingRfid = await _context.Set<StudentTeacherRfidTable>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.RFID == request.RfidId && r.PersonId != request.PersonId,  cancellationToken);

                if (existingRfid != null)
                {
                    _logger.LogWarning("RFID {RfidId} is already assigned to {PersonType} {PersonId}",
                        request.RfidId, existingRfid.PersonType, existingRfid.PersonId);

                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = $"RFID {request.RfidId} is already assigned to another person",
                        StatusCode = "409",
                        Errors = new { RfidId = "RFID already exists" }
                    };
                }

                // Check if person already has an RFID assigned
                var existingPersonRfid = await _context.Set<StudentTeacherRfidTable>()
                    .FirstOrDefaultAsync(r => r.PersonId == request.PersonId && r.PersonType == request.PersonType && !r.IsDeleted, cancellationToken);

                StudentTeacherRfidTable rfidAssignment;
                bool isUpdate = false;

                if (existingPersonRfid != null)
                {
                    // UPDATE existing assignment
                    _logger.LogInformation("Updating existing RFID assignment for {PersonType} {PersonId}. Old RFID: {OldRfid}, New RFID: {NewRfid}",
                        request.PersonType, request.PersonId, existingPersonRfid.RFID, request.RfidId);

                    existingPersonRfid.RFID = request.RfidId;
                    existingPersonRfid.StartDate = request.StartDate;
                    existingPersonRfid.EndDate = request.EndDate;
                    existingPersonRfid.LastModifiedDate = DateTime.UtcNow;
                    rfidAssignment = existingPersonRfid;
                    
                    isUpdate = true;
                }
                else
                {
                    // CREATE new RFID assignment
                    rfidAssignment = new StudentTeacherRfidTable
                    {
                        RFID = request.RfidId,
                        PersonId = request.PersonId,
                        PersonType = request.PersonType,
                        SchoolId = schoolId,
                        StartDate = request.StartDate,
                        EndDate = request.EndDate,
                    };

                    _context.Set<StudentTeacherRfidTable>().Add(rfidAssignment);
                }

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Successfully {Action} RFID {RfidId} for {PersonType} {PersonId}",
                    isUpdate ? "updated" : "assigned", request.RfidId, request.PersonType, request.PersonId);

                var response = new RfidAssignmentResponse
                {
                    Id = rfidAssignment.Id,
                    RfidId = rfidAssignment.RFID,
                    PersonId = rfidAssignment.PersonId,
                    PersonType = rfidAssignment.PersonType,
                    StartDate = rfidAssignment.StartDate ?? default(DateTime),
                    EndDate = rfidAssignment.EndDate ?? default(DateTime),
                };

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = true,
                    Message = isUpdate ? "RFID assignment updated successfully" : "RFID assignment created successfully",
                    Data = response,
                    StatusCode = isUpdate ? "200" : "201"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while assigning RFID {RfidId} to {PersonType} {PersonId}",
                    request?.RfidId, request?.PersonType, request?.PersonId);

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "A database error occurred while processing the RFID assignment",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to save RFID assignment to database" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "RFID assignment operation was cancelled for {RfidId}", request?.RfidId);

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while assigning RFID {RfidId} to {PersonType} {PersonId}",
                    request?.RfidId, request?.PersonType, request?.PersonId);

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while processing the RFID assignment",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        public async Task<ApiResult<RfidAssignmentResponse>> BulkRfidAssignment(int schoolId, List<RfidAssignmentRequest> request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    _logger.LogWarning("Invalid school ID {SchoolId} provided for bulk RFID assignment", schoolId);

                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "Invalid school ID provided",
                        StatusCode = "400",
                        Errors = new { SchoolId = "School ID must be a positive integer" }
                    };
                }
                var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);
                if (school == null)
                {
                    _logger.LogWarning("School ID {SchoolId} does not exist for bulk RFID assignment", schoolId);

                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "School does not exist",
                        StatusCode = "404",
                        Errors = new { SchoolId = "School not found" }
                    };
                }


                // Input validation
                var inputValidationResult = ValidateBulkInput(request);
                if (!inputValidationResult.Success)
                {
                    return inputValidationResult;
                }

                // Validate all individual requests
                var requestValidationResult = ValidateAllRequests(request);
                if (!requestValidationResult.Success)
                {
                    return requestValidationResult;
                }

                // Check for conflicts
                var conflictCheckResult = await CheckForConflicts(request, cancellationToken);
                if (!conflictCheckResult.Success)
                {
                    return conflictCheckResult;
                }

                // Perform bulk insert
                return await PerformBulkInsert(schoolId, request, cancellationToken);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred during bulk RFID assignment");

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "A database error occurred while processing the bulk RFID assignment",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to save bulk RFID assignments to database" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "Bulk RFID assignment operation was cancelled");

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "The bulk operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred during bulk RFID assignment");

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while processing the bulk RFID assignment",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        public async Task<ApiResult<List<StudentRfidResponse>>> ListStudentRfidAssignmentsAsync(int schoolId, StudentRfidQuery query, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var filterInfo = query.ClassId > 0 || query.DivisionId > 0 
                ? $" (Filters: ClassId={query.ClassId}, DivisionId={query.DivisionId})" 
                : " (No filters)";
            _logger.LogInformation("Retrieving all students (with and without RFID) for school {SchoolId}{FilterInfo}", schoolId, filterInfo);

            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    _logger.LogWarning("Invalid school ID {SchoolId} provided", schoolId);
                    return new ApiResult<List<StudentRfidResponse>>
                    {
                        Success = false,
                        Message = "Invalid school ID provided",
                        StatusCode = "400",
                        Errors = new { SchoolId = "School ID must be a positive integer" }
                    };
                }

                // Get all students for the school with LEFT JOIN to RFID table
                var studentsAssignment = await (from student in _context.Students
                                                join division in _context.Divisions on student.DivisionId equals division.DivisionId into divJoin
                                                from div in divJoin.DefaultIfEmpty()
                                                join cls in _context.Classes on student.ClassId equals cls.ClassId into clsJoin
                                                from c in clsJoin.DefaultIfEmpty()
                                                join rfid in _context.StudentTeacherRfidTable on new { PersonId = student.StudentId.ToString(), SchoolId = schoolId, PersonType = PersonType.Student }
                                                    equals new { PersonId = rfid.PersonId, SchoolId = rfid.SchoolId, PersonType = rfid.PersonType } into rfidJoin
                                                from r in rfidJoin.Where(r => !r.IsDeleted).DefaultIfEmpty()
                                                where student.SchoolId == schoolId && !student.IsDeleted
                                                    && (query.ClassId <= 0 || student.ClassId == query.ClassId)
                                                    && (query.DivisionId <= 0 || student.DivisionId == query.DivisionId)
                                                select new StudentRfidResponse
                                                {
                                                    Id = r != null ? r.Id : 0,
                                                    RFIDNumber = r != null ? r.RFID : 0,
                                                    StudentId = student.StudentId,
                                                    AdmissionNumber = $"{student.AdmissionPrefix} {student.AdmissionNumber}",
                                                    FirstName = student.FirstName,
                                                    MiddleName = student.MiddelName,
                                                    LastName = student.LastName,
                                                    ClassId = student.ClassId ?? 0,
                                                    ClassName = c != null ? c.Name : "N/A",
                                                    DivisionId = student.DivisionId ?? 0,
                                                    DivisionName = div != null ? div.Name : "N/A",
                                                    AcademicYearId = student.AcademicYearId,
                                                    AcademicYear = student.AcademicYear != null ? $"{student.AcademicYear.StartDate.ToString("yyyy")} - {student.AcademicYear.EndDate.ToString("yyyy")}" : "N/A",
                                                    StartDate = r != null ? r.StartDate : null,
                                                    EndDate = r != null ? r.EndDate : null,
                                                })
                                                .OrderBy(s => s.ClassName)
                                                .ThenBy(s => s.DivisionName)
                                                .ThenBy(s => s.FirstName)
                                                .ThenBy(s => s.LastName)
                                                .ToListAsync(cancellationToken);

                var studentsWithRfid = studentsAssignment.Count(s => s.RFIDNumber > 0);
                var studentsWithoutRfid = studentsAssignment.Count(s => s.RFIDNumber == 0);

                stopwatch.Stop();
                _logger.LogInformation("Successfully retrieved {TotalCount} students for school {SchoolId} in {ElapsedMs}ms - With RFID: {WithRfid}, Without RFID: {WithoutRfid}",
                    studentsAssignment.Count, schoolId, stopwatch.ElapsedMilliseconds, studentsWithRfid, studentsWithoutRfid);

                return new ApiResult<List<StudentRfidResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {studentsAssignment.Count} students successfully (With RFID: {studentsWithRfid}, Without RFID: {studentsWithoutRfid})",
                    Data = studentsAssignment,
                    StatusCode = "200"
                };
            }
            catch (OperationCanceledException ex)
            {
                stopwatch.Stop();
                _logger.LogWarning(ex, "Student retrieval was cancelled for school {SchoolId} after {ElapsedMs}ms", schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<List<StudentRfidResponse>>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error retrieving students for school {SchoolId} after {ElapsedMs}ms - ErrorType: {ErrorType}",
                    schoolId, stopwatch.ElapsedMilliseconds, ex.GetType().Name);

                return new ApiResult<List<StudentRfidResponse>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving students",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("ListStudentRfidAssignmentsAsync completed in {ElapsedMs}ms for school {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        public async Task<ApiResult<List<StffRfidResponse>>> ListStaffRfidAssignmentsAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all staff (with and without RFID) for school {SchoolId}, excluding Parent role", schoolId);

            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    _logger.LogWarning("Invalid school ID {SchoolId} provided", schoolId);
                    return new ApiResult<List<StffRfidResponse>>
                    {
                        Success = false,
                        Message = "Invalid school ID provided",
                        StatusCode = "400",
                        Errors = new { SchoolId = "School ID must be a positive integer" }
                    };
                }

                // Get all user IDs with "Parent" role to exclude them
                var parentRoleUserIds = await (from userRole in _context.UserRoles
                                               join role in _context.Roles on userRole.RoleId equals role.Id
                                               where role.Name == "Parent"
                                               select userRole.UserId)
                                              .Distinct()
                                              .ToListAsync(cancellationToken);


                // Get all staff with LEFT JOIN to RFID table (similar to student query)
                var staffAssignment = await (from user in _context.Users
                                             join department in _context.Departments on user.DepartmentId equals department.Id into deptJoin
                                             from dept in deptJoin.DefaultIfEmpty()
                                             join designation in _context.Designations on user.DesignationId equals designation.DesignationId into desigJoin
                                             from desig in desigJoin.DefaultIfEmpty()
                                             join rfid in _context.StudentTeacherRfidTable on new { PersonId = user.Id, SchoolId = schoolId, PersonType = PersonType.Staff }
                                                 equals new { PersonId = rfid.PersonId, SchoolId = rfid.SchoolId, PersonType = rfid.PersonType } into rfidJoin
                                             from r in rfidJoin.Where(r => !r.IsDeleted).DefaultIfEmpty()
                                             where user.SchoolId == schoolId 
                                                 && !user.IsDeleted
                                                 && !parentRoleUserIds.Contains(user.Id)
                                             select new StffRfidResponse
                                             {
                                                 Id = r != null ? r.Id : 0,
                                                 RFIDNumber = r != null ? r.RFID : 0,
                                                 EmployeeId =  user.StaffId,
                                                 UserId = user.Id,
                                                 FirstName = user.FirstName,
                                                 MiddleName = user.MiddleName,
                                                 LastName = user.LastName,
                                                 DepartmentId = user.DepartmentId ?? 0,
                                                 DepartmentName = dept != null ? dept.DepartmentName : "N/A",
                                                 DesignationId = user.DesignationId ?? 0,
                                                 DesignationName = desig != null ? desig.Name : "N/A",
                                                 StartDate = r != null ? r.StartDate ?? default(DateTime) : default(DateTime),
                                                 EndDate = r != null ? r.EndDate ?? default(DateTime) : default(DateTime),
                                             })
                                             .OrderBy(s => s.DepartmentName)
                                             .ThenBy(s => s.DesignationName)
                                             .ThenBy(s => s.FirstName)
                                             .ThenBy(s => s.LastName)
                                             .ToListAsync(cancellationToken);

                var staffWithRfid = staffAssignment.Count(s => s.RFIDNumber > 0);
                var staffWithoutRfid = staffAssignment.Count(s => s.RFIDNumber == 0);

                stopwatch.Stop();
                _logger.LogInformation("Successfully retrieved {TotalCount} staff for school {SchoolId} in {ElapsedMs}ms - With RFID: {WithRfid}, Without RFID: {WithoutRfid}",
                    staffAssignment.Count, schoolId, stopwatch.ElapsedMilliseconds, staffWithRfid, staffWithoutRfid);

                return new ApiResult<List<StffRfidResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {staffAssignment.Count} staff successfully (With RFID: {staffWithRfid}, Without RFID: {staffWithoutRfid})",
                    Data = staffAssignment,
                    StatusCode = "200"
                };
            }
            catch (OperationCanceledException ex)
            {
                stopwatch.Stop();
                _logger.LogWarning(ex, "Staff retrieval was cancelled for school {SchoolId} after {ElapsedMs}ms", schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<List<StffRfidResponse>>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error retrieving staff for school {SchoolId} after {ElapsedMs}ms - ErrorType: {ErrorType}",
                    schoolId, stopwatch.ElapsedMilliseconds, ex.GetType().Name);

                return new ApiResult<List<StffRfidResponse>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving staff",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("ListStaffRfidAssignmentsAsync completed in {ElapsedMs}ms for school {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        public async Task<ApiResult<RfidAssignmentResponse>> UpdateRfidStatusAsync(int schoolId, int assignmentId, bool status, CancellationToken cancellationToken)
        {
            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    _logger.LogWarning("Invalid school ID {SchoolId} provided for RFID status update", schoolId);
                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "Invalid school ID provided",
                        StatusCode = "400",
                        Errors = new { SchoolId = "School ID must be a positive integer" }
                    };
                }

                // Validate assignment ID
                if (assignmentId <= 0)
                {
                    _logger.LogWarning("Invalid assignment ID {AssignmentId} provided for RFID status update", assignmentId);
                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "Invalid assignment ID provided",
                        StatusCode = "400",
                        Errors = new { AssignmentId = "Assignment ID must be a positive integer" }
                    };
                }

                // Find the RFID assignment
                var rfidAssignment = await _context.Set<StudentTeacherRfidTable>()
                    .FirstOrDefaultAsync(r => r.Id == assignmentId && r.SchoolId == schoolId && !r.IsDeleted, cancellationToken);

                if (rfidAssignment == null)
                {
                    _logger.LogWarning("RFID assignment {AssignmentId} not found for school {SchoolId}", assignmentId, schoolId);
                    return new ApiResult<RfidAssignmentResponse>
                    {
                        Success = false,
                        Message = "RFID assignment not found",
                        StatusCode = "404",
                        Errors = new { AssignmentId = "Assignment does not exist or has been deleted" }
                    };
                }

                // Update the status
                var oldStatus = rfidAssignment.Status;
                rfidAssignment.Status = status;
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Successfully updated RFID assignment {AssignmentId} status from {OldStatus} to {NewStatus}",
                    assignmentId, oldStatus, status);

                var response = new RfidAssignmentResponse
                {
                    Id = rfidAssignment.Id,
                    RfidId = rfidAssignment.RFID,
                    PersonId = rfidAssignment.PersonId,
                    PersonType = rfidAssignment.PersonType,
                    StartDate = rfidAssignment.StartDate ?? default(DateTime),
                    EndDate = rfidAssignment.EndDate ?? default(DateTime),
                };

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = true,
                    Message = $"RFID assignment status updated to {(status ? "Active" : "Inactive")} successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while updating RFID assignment {AssignmentId} status", assignmentId);
                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "A database error occurred while updating the RFID assignment status",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to update RFID assignment status" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "RFID status update operation was cancelled for assignment {AssignmentId}", assignmentId);
                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while updating RFID assignment {AssignmentId} status", assignmentId);
                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating the RFID assignment status",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        public async Task<ApiResult<string>> DeactivateRfidAssignmentAsync(int schoolId, int assignmentId, CancellationToken cancellationToken)
        {
            try
            {
                // Validate school ID
                if (schoolId <= 0)
                {
                    _logger.LogWarning("Invalid school ID {SchoolId} provided for RFID deactivation", schoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Invalid school ID provided",
                        StatusCode = "400",
                        Errors = new { SchoolId = "School ID must be a positive integer" }
                    };
                }

                // Validate assignment ID
                if (assignmentId <= 0)
                {
                    _logger.LogWarning("Invalid assignment ID {AssignmentId} provided for RFID deactivation", assignmentId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Invalid assignment ID provided",
                        StatusCode = "400",
                        Errors = new { AssignmentId = "Assignment ID must be a positive integer" }
                    };
                }

                // Find the RFID assignment
                var rfidAssignment = await _context.Set<StudentTeacherRfidTable>()
                    .FirstOrDefaultAsync(r => r.Id == assignmentId && r.SchoolId == schoolId && !r.IsDeleted, cancellationToken);

                if (rfidAssignment == null)
                {
                    _logger.LogWarning("RFID assignment {AssignmentId} not found for school {SchoolId}", assignmentId, schoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "RFID assignment not found",
                        StatusCode = "404",
                        Errors = new { AssignmentId = "Assignment does not exist or has been deleted" }
                    };
                }

                // Soft delete the assignment
                rfidAssignment.IsDeleted = true;
                rfidAssignment.Status = false;
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Successfully deactivated RFID assignment {AssignmentId} for {PersonType} {PersonId}",
                    assignmentId, rfidAssignment.PersonType, rfidAssignment.PersonId);

                return new ApiResult<string>
                {
                    Success = true,
                    Message = "RFID assignment deactivated successfully",
                    Data = $"Assignment ID {assignmentId} has been deactivated",
                    StatusCode = "200"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while deactivating RFID assignment {AssignmentId}", assignmentId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "A database error occurred while deactivating the RFID assignment",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to deactivate RFID assignment" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "RFID deactivation operation was cancelled for assignment {AssignmentId}", assignmentId);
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
                _logger.LogError(ex, "Unexpected error occurred while deactivating RFID assignment {AssignmentId}", assignmentId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deactivating the RFID assignment",
                    StatusCode = "500",
                    Errors = new { General = "Internal server error" }
                };
            }
        }

        #region Helper Methods
        private ApiResult<RfidAssignmentResponse> ValidateBulkInput(List<RfidAssignmentRequest> request)
        {
            if (request == null || request.Count == 0)
            {
                _logger.LogWarning("Bulk RFID assignment called with null or empty request list");

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Request list cannot be null or empty",
                    StatusCode = "400",
                    Errors = new { Requests = "No requests provided for bulk assignment" }
                };
            }

            if (request.Count > 1000) // Performance limit
            {
                _logger.LogWarning("Bulk RFID assignment called with {Count} requests, exceeding limit of 1000", request.Count);

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Maximum 1000 RFID assignments allowed per bulk operation",
                    StatusCode = "400",
                    Errors = new { Requests = "Too many requests in bulk operation" }
                };
            }

            return new ApiResult<RfidAssignmentResponse> { Success = true };
        }

        private ApiResult<RfidAssignmentResponse> ValidateAllRequests(List<RfidAssignmentRequest> request)
        {
            var errors = new List<object>();
            for (int i = 0; i < request.Count; i++)
            {
                var validationResult = ValidateAssignmentRequest(request[i]);
                if (!validationResult.Success)
                {
                    errors.Add(new { Index = i, Errors = validationResult.Errors });
                }
            }

            if (errors.Any())
            {
                _logger.LogWarning("Validation failed for bulk RFID assignment with {ErrorCount} validation errors", errors.Count);

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Validation failed for one or more requests",
                    StatusCode = "400",
                    Errors = errors
                };
            }

            return new ApiResult<RfidAssignmentResponse> { Success = true };
        }

        private async Task<ApiResult<RfidAssignmentResponse>> CheckForConflicts(List<RfidAssignmentRequest> request, CancellationToken cancellationToken)
        {
            // Extract unique RFID IDs and Person IDs for efficient querying
            var rfidIds = request.Select(r => r.RfidId).Distinct().ToList();
            var personKeys = request.Select(r => new { r.PersonId, r.PersonType }).Distinct().ToList();

            // Check for existing RFID assignments in bulk
            var existingRfids = await _context.Set<StudentTeacherRfidTable>()
                .AsNoTracking()
                .Where(r => rfidIds.Contains(r.RFID))
                .Select(r => new { r.RFID, r.PersonId, r.PersonType })
                .ToListAsync(cancellationToken);

            var existingPersonRfids = await _context.Set<StudentTeacherRfidTable>()
                .AsNoTracking()
                .Where(r => personKeys.Any(p => p.PersonId == r.PersonId && p.PersonType == r.PersonType))
                .Select(r => new { r.RFID, r.PersonId, r.PersonType })
                .ToListAsync(cancellationToken);

            var conflicts = DetectConflicts(request, existingRfids.Cast<object>().ToList(), existingPersonRfids.Cast<object>().ToList());

            if (conflicts.HasConflicts)
            {
                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Conflicts detected in bulk RFID assignment",
                    StatusCode = "409",
                    Errors = conflicts.ConflictDetails
                };
            }

            return new ApiResult<RfidAssignmentResponse> { Success = true };
        }

        private (bool HasConflicts, object ConflictDetails) DetectConflicts(
            List<RfidAssignmentRequest> request,
            List<object> existingRfids,
            List<object> existingPersonRfids)
        {
            var rfidConflicts = new List<object>();
            var personConflicts = new List<object>();

            foreach (var requestItem in request)
            {
                var existingRfid = existingRfids.FirstOrDefault(e => ((dynamic)e).RFID == requestItem.RfidId);
                if (existingRfid != null)
                {
                    var dynamicRfid = (dynamic)existingRfid;
                    rfidConflicts.Add(new
                    {
                        RfidId = requestItem.RfidId,
                        CurrentAssignment = $"{dynamicRfid.PersonType} {dynamicRfid.PersonId}",
                        AttemptedAssignment = $"{requestItem.PersonType} {requestItem.PersonId}"
                    });
                }

                var existingPerson = existingPersonRfids.FirstOrDefault(e =>
                    ((dynamic)e).PersonId == requestItem.PersonId && ((dynamic)e).PersonType == requestItem.PersonType);
                if (existingPerson != null)
                {
                    var dynamicPerson = (dynamic)existingPerson;
                    personConflicts.Add(new
                    {
                        PersonId = requestItem.PersonId,
                        PersonType = requestItem.PersonType,
                        ExistingRfidId = dynamicPerson.RFID,
                        AttemptedRfidId = requestItem.RfidId
                    });
                }
            }

            var duplicateRfids = request.GroupBy(r => r.RfidId)
                .Where(g => g.Count() > 1)
                .Select(g => new { RfidId = g.Key, Count = g.Count() })
                .ToList();

            var duplicatePersons = request.GroupBy(r => new { r.PersonId, r.PersonType })
                .Where(g => g.Count() > 1)
                .Select(g => new { PersonId = g.Key.PersonId, PersonType = g.Key.PersonType, Count = g.Count() })
                .ToList();

            var hasConflicts = rfidConflicts.Any() || personConflicts.Any() || duplicateRfids.Any() || duplicatePersons.Any();

            if (hasConflicts)
            {
                _logger.LogWarning("Bulk RFID assignment has conflicts: {RfidConflicts} RFID conflicts, {PersonConflicts} person conflicts, {DuplicateRfids} duplicate RFIDs, {DuplicatePersons} duplicate persons",
                    rfidConflicts.Count, personConflicts.Count, duplicateRfids.Count, duplicatePersons.Count);
            }

            var conflictDetails = new
            {
                ExistingRfidConflicts = rfidConflicts,
                ExistingPersonConflicts = personConflicts,
                DuplicateRfidsInRequest = duplicateRfids,
                DuplicatePersonsInRequest = duplicatePersons
            };

            return (hasConflicts, conflictDetails);
        }

        private async Task<ApiResult<RfidAssignmentResponse>> PerformBulkInsert(int schoolId, List<RfidAssignmentRequest> request, CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var newAssignments = request.Select(requestItem => new StudentTeacherRfidTable
                {
                    RFID = requestItem.RfidId,
                    PersonId = requestItem.PersonId,
                    PersonType = requestItem.PersonType,
                    SchoolId = schoolId,
                    StartDate = requestItem.StartDate,
                    EndDate = requestItem.EndDate,
                }).ToList();

                _context.Set<StudentTeacherRfidTable>().AddRange(newAssignments);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("Successfully completed bulk RFID assignment for {Count} requests", request.Count);

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = true,
                    Message = $"Successfully assigned {request.Count} RFID assignments",
                    StatusCode = "201",
                    Data = new RfidAssignmentResponse
                    {
                        Id = request.Count, // Using count as a summary indicator
                        RfidId = 0, // Not applicable for bulk
                        PersonId = "BULK_OPERATION",
                        PersonType = PersonType.Student // Default value for bulk
                    }
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        private static ApiResult<RfidAssignmentResponse> ValidateAssignmentRequest(RfidAssignmentRequest request)
        {
            var errors = new List<ValidationResult>();
            var context = new ValidationContext(request);

            if (request == null)
            {
                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Request cannot be null",
                    StatusCode = "400",
                    Errors = new { Request = "Request object is required" }
                };
            }

            // Validate using data annotations
            if (!Validator.TryValidateObject(request, context, errors, true))
            {
                var validationErrors = errors.GroupBy(e => e.MemberNames.FirstOrDefault() ?? "General")
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = validationErrors
                };
            }

            // Additional business rule validations
            var businessErrors = new Dictionary<string, string>();

            if (request.RfidId <= 0)
            {
                businessErrors.Add("RfidId", "RFID ID must be a positive integer");
            }

            if (string.IsNullOrWhiteSpace(request.PersonId))
            {
                businessErrors.Add("PersonId", "Person ID cannot be null or empty");
            }
            else if (request.PersonId.Length > 50)
            {
                businessErrors.Add("PersonId", "Person ID cannot exceed 50 characters");
            }

            if (!Enum.IsDefined(typeof(PersonType), request.PersonType))
            {
                businessErrors.Add("PersonType", "Invalid person type specified");
            }

            if (businessErrors.Any())
            {
                return new ApiResult<RfidAssignmentResponse>
                {
                    Success = false,
                    Message = "Business rule validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<RfidAssignmentResponse> { Success = true };
        }
        #endregion
    }
}