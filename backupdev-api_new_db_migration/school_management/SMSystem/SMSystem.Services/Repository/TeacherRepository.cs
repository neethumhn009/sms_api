using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Entity.Common;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Repository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TeacherRepository> _logger;
        private readonly UserManager<Applicationuser> _userManager;

        public TeacherRepository(ApplicationDbContext context, ILogger<TeacherRepository> logger, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        /// <summary>
        /// Creates or Updates teacher subject assignments across multiple academic stages
        /// FULL REPLACEMENT: Replaces ALL teacher assignments with what's in the request
        /// - Adds new assignments that don't exist
        /// - Removes assignments not in the request (from any stage)
        /// - Preserves unchanged assignments (maintains CreatedDate)
        /// Supports multi-stage assignment: select stage -> select its subjects -> repeat
        /// </summary>
        public async Task<ApiResult<string>> AssignTeacher(TeacherAssignmentDto assignDto, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Starting teacher subject assignment (Create/Update) for TeacherId: {TeacherId} with {StageCount} academic stage(s)",
                assignDto.TeacherId, assignDto.StageAssignments?.Count ?? 0);

            // Enhanced input validation
            var validationResult = await ValidateTeacherAssignmentRequest(assignDto, cancellationToken);
            if (!validationResult.Success)
            {
                return validationResult;
            }

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await ProcessSubjectAssignmentWithTrueUpdate(assignDto, cancellationToken);

                if (result.Success)
                {
                    await transaction.CommitAsync(cancellationToken);
                }
                else
                {
                    await transaction.RollbackAsync(cancellationToken);
                }

                stopwatch.Stop();
                _logger.LogInformation("Completed teacher subject assignment for TeacherId: {TeacherId} in {ElapsedMs}ms. Success: {Success}",
                    assignDto.TeacherId, stopwatch.ElapsedMilliseconds, result.Success);

                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                stopwatch.Stop();
                _logger.LogError(ex, "Error in teacher subject assignment for TeacherId: {TeacherId} after {ElapsedMs}ms",
                    assignDto.TeacherId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An error occurred during teacher subject assignment",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        public async Task<List<GetAllTeacherDto>> GetTeachersWithAssignedAsync(int schoolId, CancellationToken cancellationToken)
        {
            // Support multiple teacher roles
            var teacherRoleNames = new[] { "teacher_academic_admin", "it_head", "super_admin" };

            try
            {
                _logger.LogInformation("Starting to fetch teachers with assignments for SchoolId: {SchoolId}", schoolId);

                // Single query to get teachers with roles using EF Core instead of UserManager to avoid DbContext conflicts
                var teachersWithRoles = await (
                    from user in _context.Users
                    join userRole in _context.UserRoles on user.Id equals userRole.UserId
                    join role in _context.Roles on userRole.RoleId equals role.Id
                    where teacherRoleNames.Contains(role.Name)
                          && user.SchoolId == schoolId
                          && !user.IsDeleted
                    select new
                    {
                        User = user,
                        RoleName = role.Name
                    }
                ).AsNoTracking().ToListAsync(cancellationToken);

                if (!teachersWithRoles.Any())
                {
                    _logger.LogInformation("No teachers found for SchoolId: {SchoolId}", schoolId);
                    return new List<GetAllTeacherDto>();
                }

                // Group by user and collect roles
                var teacherData = teachersWithRoles
                    .GroupBy(tr => tr.User.Id)
                    .Select(g => new
                    {
                        User = g.First().User,
                        Roles = string.Join(",", g.Select(x => x.RoleName).Distinct().OrderBy(r => r))
                    })
                    .OrderByDescending(t => t.User.CreatedDate)
                    .ToList();

                var teacherIds = teacherData.Select(t => t.User.Id).ToList();

                // Execute queries sequentially to avoid DbContext threading issues
                var teacherSubjects = await _context.TeacherSubjects
                    .Where(ts => teacherIds.Contains(ts.TeacherId))
                    .Select(ts => new
                    {
                        ts.TeacherId,
                        SubjectName = ts.Subject.Name,
                        ts.Subject.SubjectType
                    })
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var teacherdepartments = await _context.Teacherdepartment
                    .Where(td => teacherIds.Contains(td.TeacherId))
                    .Select(td => new
                    {
                        td.TeacherId,
                        DepartmentId = td.department.Id,
                        DepartmentName = td.department.DepartmentName
                    })
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var teacherAllocations = await _context.TeacherAllocations
                    .Where(ta => teacherIds.Contains(ta.TeacherId))
                    .Select(ta => new
                    {
                        ta.TeacherId,
                        ClassName = ta.Class.Name,
                        DivisionName = ta.Division.Name
                    })
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var assignedClasses = await _context.Assignteachers
                    .Where(at => teacherIds.Contains(at.teacher_id))
                    .Select(at => new
                    {
                        TeacherId = at.teacher_id,
                        ClassName = at.Class.Name,
                        DivisionName = at.division.Name
                    })
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                // Construct response
                var response = teacherData.Select(td => new GetAllTeacherDto
                {
                    Id = td.User.Id,
                    FirstName = td.User.FirstName,
                    MiddleName = td.User.MiddleName ?? "",
                    LastName = td.User.LastName,
                    DateOfJoin = td.User.DateOfJoin,
                    ClassteacherOf = assignedClasses
                        .Where(at => at.TeacherId == td.User.Id)
                        .Where(at => !string.IsNullOrWhiteSpace(at.ClassName))
                        .GroupBy(at => at.ClassName)
                        .Select(g => new ClassTeacherDTO
                        {
                            ClassName = g.Key,
                            Divisions = g.Select(at => at.DivisionName)
                                .Where(name => !string.IsNullOrWhiteSpace(name))
                                .Distinct()
                                .ToList()
                        })
                        .ToList(),
                    ClassesTaking = teacherAllocations
                        .Where(ta => ta.TeacherId == td.User.Id)
                        .Where(ta => !string.IsNullOrWhiteSpace(ta.ClassName))
                        .GroupBy(ta => ta.ClassName)
                        .Select(g => new ClassTeacherDTO
                        {
                            ClassName = g.Key,
                            Divisions = g.Select(ta => ta.DivisionName)
                                .Where(name => !string.IsNullOrWhiteSpace(name))
                                .Distinct()
                                .ToList()
                        })
                        .ToList(),
                    SubjectsHandling = teacherSubjects
                        .Where(ts => ts.TeacherId == td.User.Id)
                        .Where(ts => !string.IsNullOrWhiteSpace(ts.SubjectName))
                        .Select(ts => ts.SubjectType == SubjectTypeEnum.Practical
                            ? $"{ts.SubjectName} ({ts.SubjectType})"
                            : ts.SubjectName)
                        .Distinct()
                        .ToList(),
                    department = teacherdepartments
                        .Where(dept => dept.TeacherId == td.User.Id)
                        .Select(dept => dept.DepartmentId)
                        .FirstOrDefault(),
                    departmentname = teacherdepartments
                        .Where(dept => dept.TeacherId == td.User.Id)
                        .Select(dept => dept.DepartmentName)
                        .FirstOrDefault() ?? "",
                    MobileNumber = td.User.PhoneNumber,
                    Email = td.User.Email,
                    Role = td.Roles,
                    ProfileImage = td.User.ProfileImageName,
                }).ToList();

                _logger.LogInformation("Successfully fetched {Count} teachers with assignments for SchoolId: {SchoolId}",
                    response.Count, schoolId);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching teachers with assignments for SchoolId: {SchoolId}", schoolId);
                throw new InvalidOperationException($"Failed to fetch teachers with assignments for school {schoolId}", ex);
            }
        }


        #region Private Methods

        /// <summary>
        /// Validates teacher assignment request with stage-subject validation
        /// </summary>
        private async Task<ApiResult<string>> ValidateTeacherAssignmentRequest(TeacherAssignmentDto assignDto, CancellationToken cancellationToken)
        {
            // Basic validation
            if (!assignDto.IsValid())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Invalid assignment data. Ensure teacher ID and valid stage assignments are provided.",
                    StatusCode = "400"
                };
            }

            // Validate teacher exists and has correct role
            var user = await _userManager.FindByIdAsync(assignDto.TeacherId);
            if (user == null)
            {
                _logger.LogWarning("User with ID {TeacherId} not found", assignDto.TeacherId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Teacher not found",
                    StatusCode = "404"
                };
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            if (!userRoles.Contains("teacher_academic_admin") && !userRoles.Contains("teacher_acadamic_user"))
            {
                _logger.LogWarning("User {TeacherId} is not a teacher", assignDto.TeacherId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "User is not a teacher",
                    StatusCode = "400"
                };
            }

            // Collect all stage and subject IDs for batch validation
            var stageIds = assignDto.StageAssignments.Select(sa => sa.AcademicStageId).Distinct().ToList();
            var allSubjectIds = assignDto.StageAssignments.SelectMany(sa => sa.SubjectIds).Distinct().ToList();

            // Single query to validate stages and subjects with their relationships
            var validationData = await (
                from s in _context.Subject
                where allSubjectIds.Contains(s.SubjectId)
                select new
                {
                    s.SubjectId,
                    s.Name,
                    AcademicStageId = s.academicstageId
                }
            ).ToListAsync(cancellationToken);

            var validStages = await _context.AcademicsStage
                .Where(a => stageIds.Contains(a.Id))
                .Select(a => new { a.Id, Name = a.levelName })
                .ToListAsync(cancellationToken);

            // Validate all stages exist
            var invalidStages = stageIds.Except(validStages.Select(s => s.Id)).ToList();
            if (invalidStages.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"Invalid academic stage IDs: {string.Join(", ", invalidStages)}",
                    StatusCode = "404"
                };
            }

            // Validate all subjects exist
            var validSubjectIds = validationData.Select(v => v.SubjectId).ToHashSet();
            var invalidSubjects = allSubjectIds.Except(validSubjectIds).ToList();
            if (invalidSubjects.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"Invalid subject IDs: {string.Join(", ", invalidSubjects)}",
                    StatusCode = "404"
                };
            }

            // Validate each subject belongs to its specified academic stage
            var subjectStageMap = validationData.ToDictionary(v => v.SubjectId, v => new { v.AcademicStageId, v.Name });
            var mismatchErrors = new List<string>();

            foreach (var assignment in assignDto.StageAssignments)
            {
                foreach (var subjectId in assignment.SubjectIds)
                {
                    if (subjectStageMap.TryGetValue(subjectId, out var subjectInfo))
                    {
                        if (subjectInfo.AcademicStageId != assignment.AcademicStageId)
                        {
                            var stageName = validStages.FirstOrDefault(s => s.Id == assignment.AcademicStageId)?.Name ?? assignment.AcademicStageId.ToString();
                            var actualStageName = validStages.FirstOrDefault(s => s.Id == subjectInfo.AcademicStageId)?.Name ?? subjectInfo.AcademicStageId.ToString();
                            mismatchErrors.Add($"Subject '{subjectInfo.Name}' belongs to '{actualStageName}', not '{stageName}'");
                        }
                    }
                }
            }

            if (mismatchErrors.Any())
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"Subject-Stage mismatch errors: {string.Join("; ", mismatchErrors)}",
                    StatusCode = "400"
                };
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// TRUE Create/Update: Only adds new assignments and removes old ones, preserves unchanged ones
        /// </summary>
        private async Task<ApiResult<string>> ProcessSubjectAssignmentWithTrueUpdate(TeacherAssignmentDto assignDto, CancellationToken cancellationToken)
        {
            try
            {
                // Get all academic stage IDs being assigned
                var stageIds = assignDto.StageAssignments.Select(sa => sa.AcademicStageId).Distinct().ToList();

                // Get stage names for detailed messaging (including potentially removed stages)
                var allSubjectIds = assignDto.StageAssignments.SelectMany(sa => sa.SubjectIds).Distinct().ToList();
                
                // Get ALL existing assignments for this teacher (not filtered by stage)
                var existingAssignments = await _context.TeacherSubjects
                    .Where(ts => ts.TeacherId == assignDto.TeacherId)
                    .ToListAsync(cancellationToken);

                // Get all stage IDs (both current and to-be-assigned) for name lookups
                var allStageIds = existingAssignments
                    .Where(ea => ea.AcademicStageId.HasValue)
                    .Select(ea => ea.AcademicStageId.Value)
                    .Union(stageIds)
                    .Distinct()
                    .ToList();

                var stageNames = await _context.AcademicsStage
                    .Where(a => allStageIds.Contains(a.Id))
                    .Select(a => new { a.Id, Name = a.levelName })
                    .ToDictionaryAsync(a => a.Id, a => a.Name, cancellationToken);

                // Get all subject IDs (both current and to-be-assigned) for name lookups
                var existingSubjectIds = existingAssignments.Select(ea => ea.subjectId).Distinct().ToList();
                var allSubjectIdsForLookup = existingSubjectIds.Union(allSubjectIds).Distinct().ToList();
                
                var subjectNames = await _context.Subject
                    .Where(s => allSubjectIdsForLookup.Contains(s.SubjectId))
                    .Select(s => new { s.SubjectId, s.Name })
                    .ToDictionaryAsync(s => s.SubjectId, s => s.Name, cancellationToken);

                // Build requested assignments from the request
                var requestedAssignments = assignDto.StageAssignments
                    .SelectMany(sa => sa.SubjectIds.Select(subjectId => new
                    {
                        AcademicStageId = sa.AcademicStageId,
                        SubjectId = subjectId
                    }))
                    .ToList();

                // Create lookup sets for comparison
                var existingSet = existingAssignments
                    .Where(ea => ea.AcademicStageId.HasValue)
                    .Select(ea => $"{ea.AcademicStageId.Value}_{ea.subjectId}")
                    .ToHashSet();

                var requestedSet = requestedAssignments
                    .Select(ra => $"{ra.AcademicStageId}_{ra.SubjectId}")
                    .ToHashSet();

                // Find assignments to ADD (in requested but not in existing)
                var toAdd = requestedAssignments
                    .Where(ra => !existingSet.Contains($"{ra.AcademicStageId}_{ra.SubjectId}"))
                    .ToList();

                // Find assignments to REMOVE (in existing but not in requested)
                var toRemove = existingAssignments
                    .Where(ea => ea.AcademicStageId.HasValue && !requestedSet.Contains($"{ea.AcademicStageId.Value}_{ea.subjectId}"))
                    .ToList();

                // Count unchanged assignments
                var unchangedCount = existingAssignments.Count - toRemove.Count;

                // If no changes, return success with message
                if (!toAdd.Any() && !toRemove.Any())
                {
                    var summary = assignDto.StageAssignments
                        .Select(sa => $"{stageNames[sa.AcademicStageId]}: {sa.SubjectIds.Count} subject(s)")
                        .ToList();

                    _logger.LogInformation("No changes detected for TeacherId {TeacherId}. Already has {Count} assignment(s)",
                        assignDto.TeacherId, existingAssignments.Count);

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "No changes detected",
                        Data = $"Teacher already has the same {existingAssignments.Count} assignment(s) across {stageIds.Count} stage(s): {string.Join(", ", summary)}",
                        StatusCode = "200"
                    };
                }

                // REMOVE old assignments (any assignment not in the request, from any stage)
                if (toRemove.Any())
                {
                    _context.TeacherSubjects.RemoveRange(toRemove);
                    
                    var removedDetails = toRemove
                        .Where(tr => tr.AcademicStageId.HasValue)
                        .GroupBy(tr => tr.AcademicStageId.Value)
                        .Select(g => {
                            var stageName = stageNames.ContainsKey(g.Key) 
                                ? stageNames[g.Key] 
                                : $"Stage {g.Key}";
                            var subjects = string.Join(", ", g.Select(x => subjectNames.GetValueOrDefault(x.subjectId, x.subjectId.ToString())));
                            return $"{stageName}: {subjects}";
                        })
                        .ToList();
                    
                    _logger.LogInformation("Removing {Count} assignment(s) for TeacherId: {TeacherId} - {Details}",
                        toRemove.Count, assignDto.TeacherId, string.Join(" | ", removedDetails));
                }

                // ADD new assignments (only the ones that don't exist)
                if (toAdd.Any())
                {
                    var newAssignments = toAdd.Select(ta => new TeacherSubject
                    {
                        AcademicStageId = ta.AcademicStageId,
                        TeacherId = assignDto.TeacherId,
                        subjectId = ta.SubjectId,
                        CreatedDate = DateTime.UtcNow,
                        LastModifiedDate = DateTime.UtcNow
                    }).ToList();

                    await _context.TeacherSubjects.AddRangeAsync(newAssignments, cancellationToken);
                    
                    var addedDetails = toAdd
                        .GroupBy(ta => ta.AcademicStageId)
                        .Select(g => $"{stageNames[g.Key]}: {string.Join(", ", g.Select(x => subjectNames[x.SubjectId]))}")
                        .ToList();
                    
                    _logger.LogInformation("Adding {Count} new assignment(s) for TeacherId: {TeacherId} - {Details}",
                        toAdd.Count, assignDto.TeacherId, string.Join(" | ", addedDetails));
                }

                // Save changes
                await _context.SaveChangesAsync(cancellationToken);

                // Build detailed success message
                var changeDetails = new List<string>();
                
                if (toAdd.Any())
                {
                    changeDetails.Add($"Added: {toAdd.Count}");
                }
                
                if (toRemove.Any())
                {
                    changeDetails.Add($"Removed: {toRemove.Count}");
                }
                
                if (unchangedCount > 0)
                {
                    changeDetails.Add($"Unchanged: {unchangedCount}");
                }

                var totalAfter = existingAssignments.Count - toRemove.Count + toAdd.Count;
                
                var stageBreakdown = assignDto.StageAssignments
                    .Select(sa => $"{stageNames[sa.AcademicStageId]}: {sa.SubjectIds.Count} subject(s)")
                    .ToList();

                var successMessage = $"Successfully updated assignments. " +
                                   $"Changes: {string.Join(", ", changeDetails)}. " +
                                   $"Total assignments now: {totalAfter}. " +
                                   $"Current stages: [{string.Join(" | ", stageBreakdown)}]";

                _logger.LogInformation("Subject assignment successful for TeacherId {TeacherId}: {Message}",
                    assignDto.TeacherId, successMessage);

                return new ApiResult<string>
                {
                    Success = true,
                    Message = "Subject assignment updated successfully",
                    Data = successMessage,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during subject assignment for TeacherId: {TeacherId}", assignDto.TeacherId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Error during subject assignment",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }
        public async Task<ApiResult<List<TeacherListResponseDto>>> GetTeachersByStageAndSubjectAsync(TeacherFilterRequest request, CancellationToken cancellationToken)
        {
            var teacherEntities = await _context.TeacherSubjects
    .Include(ts => ts.Teacher)
    .Include(ts => ts.Subject)
    .Include(ts => ts.AcademicStage)
    .Where(ts =>
        ts.AcademicStageId == request.AcademicStageId &&
        ts.subjectId == request.SubjectId &&
        ts.Teacher.Status == UserStatus.Active &&
        ts.Teacher.IsDeleted == false)
    .ToListAsync(cancellationToken);

            // Now do the projection in memory
            var teachers = teacherEntities.Select(ts => new TeacherListResponseDto
            {
                TeacherId = ts.TeacherId,
                FullName = string.Join(" ", new[]
                {
        ts.Teacher.FirstName,
        ts.Teacher.MiddleName,
        ts.Teacher.LastName
    }.Where(n => !string.IsNullOrWhiteSpace(n))),
                SubjectId = ts.subjectId,
                SubjectName = ts.Subject?.Name ?? "",
                AcademicStageId = ts.AcademicStageId ?? 0,
                LevelName = ts.AcademicStage?.levelName ?? ""
            }).ToList();

            if (teachers == null || !teachers.Any())
            {
                return new ApiResult<List<TeacherListResponseDto>>
                {
                    Success = false,
                    Message = "No teachers found for the given stage and subject",
                    Data = new List<TeacherListResponseDto>(),
                    StatusCode = "404"
                };
            }

            return new ApiResult<List<TeacherListResponseDto>>
            {
                Success = true,
                Message = "Teachers retrieved successfully",
                Data = teachers,
                StatusCode = "200"
            };
        }
        #endregion
    }
}