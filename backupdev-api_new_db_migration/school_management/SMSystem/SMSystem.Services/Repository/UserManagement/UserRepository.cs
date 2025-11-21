using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.EventDto;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.ModelDTO.VerifyDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Interfaces.UserManagement;
using SMSystem.Services.Service.Utility;
using SMSystem.Services.Service.WelcomemailService;

namespace SMSystem.Services.Repository.UserManagement
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserRepository> _logger;
        private readonly Welcomemail _welcomemail;
        private readonly IMemoryCache _memoryCache;
        private readonly IEntityConfigurationRepository _entityConfigurationRepository;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the UserRepository class with required dependencies.
        /// </summary>
        /// <param name="userManager">ASP.NET Core Identity UserManager for user operations</param>
        /// <param name="context">Entity Framework database context</param>
        /// <param name="logger">Logger for error and information logging</param>
        /// <param name="welcomemail">Service for sending welcome emails to users</param>
        /// <param name="serviceProvider">Service provider for creating scoped services in background tasks</param>
        public UserRepository(
            UserManager<Applicationuser> userManager,
            ApplicationDbContext context,
            ILogger<UserRepository> logger,
            Welcomemail welcomemail,
            IMemoryCache memoryCache,
            IEntityConfigurationRepository entityConfigurationRepository,
            IServiceProvider serviceProvider
            )
        {
            _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _welcomemail = welcomemail ?? throw new ArgumentNullException(nameof(welcomemail));
            _memoryCache = memoryCache;
            _entityConfigurationRepository = entityConfigurationRepository ?? throw new ArgumentNullException(nameof(entityConfigurationRepository));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        /// <summary>
        /// Creates a new user in the system with automatic password generation and email notification.
        /// StaffId generation uses internal retry logic - if it fails after all retries, user creation fails.
        /// Validates input data, creates the user account, assigns roles, and sends a welcome email with credentials.
        /// Uses Serializable transaction isolation to prevent race conditions and data integrity issues.
        /// </summary>
        /// <param name="user">User creation request containing all required user information</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing success status, user ID if successful, or error messages</returns>
        public async Task<ApiResult<string>> AddUserAsync(CreateUserRequest user, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var correlationId = Guid.NewGuid().ToString("N")[..8]; // Short correlation ID for tracking

            _logger.LogInformation("[{CorrelationId}] 🚀 Starting user creation - Email: {Email}, SchoolId: {SchoolId}, Roles: {Roles}",
                correlationId, user?.Email, user?.SchoolId, string.Join(", ", user?.Roles ?? new List<string>()));

            try
            {
                // Step 1: Basic Input Validation (format, required fields, etc. - NOT uniqueness)
                _logger.LogDebug("[{CorrelationId}] Step 1/7: Validating user request (basic checks)", correlationId);

                if (user == null)
                {
                    _logger.LogWarning("[{CorrelationId}] ❌ User request cannot be null", correlationId);
                    return new ApiResult<string> { Success = false, Message = "User request cannot be null", StatusCode = "400" };
                }

                if (user.Roles == null || !user.Roles.Any())
                {
                    _logger.LogWarning("[{CorrelationId}] ❌ At least one role must be specified", correlationId);
                    return new ApiResult<string> { Success = false, Message = "At least one role must be specified", StatusCode = "400" };
                }

                // Step 2: School Validation
                _logger.LogDebug("[{CorrelationId}] Step 2/7: Verifying school exists", correlationId);
                var school = await _context.Schools
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == user.SchoolId, cancellationToken);

                if (school is null)
                {
                    _logger.LogWarning("[{CorrelationId}] ❌ School not found - SchoolId: {SchoolId}", correlationId, user.SchoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "School details not found",
                        StatusCode = "404"
                    };
                }
                _logger.LogDebug("[{CorrelationId}] ✓ School verified: {SchoolName}", correlationId, school.SchoolName);

                // Step 3: Map DTO to Entity
                _logger.LogDebug("[{CorrelationId}] Step 3/7: Mapping user data", correlationId);
                var appUser = MapToApplicationUser(user);

                // Step 4: Set Relationships (Department, Designation)
                _logger.LogDebug("[{CorrelationId}] Step 4/7: Setting user relationships", correlationId);
                var relationshipResult = await SetUserRelationshipsAsync(appUser, user, cancellationToken);
                if (!relationshipResult.Success)
                {
                    _logger.LogWarning("[{CorrelationId}] ❌ Relationship setup failed: {Message}", correlationId, relationshipResult.Message);
                    return relationshipResult;
                }

                // Step 5: Create User with Transaction (Serializable Isolation for uniqueness guarantees)
                _logger.LogDebug("[{CorrelationId}] Step 5/7: Starting database transaction (Serializable)", correlationId);
                using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);

                try
                {
                    // CRITICAL: Check Email/Phone uniqueness INSIDE transaction to prevent race conditions
                    _logger.LogDebug("[{CorrelationId}] Validating email/phone uniqueness (inside transaction)", correlationId);


                    // Validate email uniqueness with transaction-level locking
                    //if (!string.IsNullOrWhiteSpace(user.Email))
                    //{
                    //    var existingEmail = await _context.Users
                    //        .Where(u => u.Email.ToLower() == user.Email.ToLower()
                    //                     && u.SchoolId == user.SchoolId
                    //                     && !u.IsDeleted)
                    //            .AnyAsync(cancellationToken);

                    //        if (existingEmail)
                    //        {
                    //            _logger.LogWarning("[{CorrelationId}] ❌ Email already exists: {Email}", correlationId, user.Email);
                    //            await tx.RollbackAsync(cancellationToken);
                    //            return new ApiResult<string>
                    //            {
                    //                Success = false,
                    //                Message = "Email address is already in use by another user in this school",
                    //                StatusCode = "409"
                    //            };
                    //        }
                    //    }
                    if (!string.IsNullOrWhiteSpace(user.Email))
                    {
                        var existingUser = await _context.Users
                            .FirstOrDefaultAsync(u => u.Email.ToLower() == user.Email.ToLower()
                                                       && u.SchoolId == user.SchoolId
                                                       && !u.IsDeleted, cancellationToken);

                        if (existingUser != null)
                        {
                            _logger.LogInformation("[{CorrelationId}] 🔁 Existing user found. Updating roles and missing details - Email: {Email}", correlationId, user.Email);

                            // 1️⃣ Update missing fields if they are null or default
                            existingUser.StaffId ??= user.EmployeeId;
                            existingUser.FirstName ??= user.FirstName;
                            existingUser.MiddleName ??= user.MiddleName;
                            existingUser.LastName ??= user.LastName;
                            existingUser.Gender ??= user.Gender;
                            existingUser.DOB ??= DateOnly.FromDateTime(user.DateOfBirth);
                            existingUser.DateOfJoin ??= DateOnly.FromDateTime(user.DateOfJoining);
                            existingUser.JobTitle ??= user.JobTitle;
                            existingUser.DepartmentId ??= user.DepartmentId;
                            existingUser.DesignationId ??= user.DesignationId;
                            existingUser.WorkLocation ??= user.WorkLocation;
                            existingUser.EmployeeType ??= user.EmployeeType;
                            existingUser.CompanyType ??= user.CompanyType;
                            existingUser.lastUpdatedDate = DateTime.UtcNow;

                            var roleNames = await _context.Roles
                            .Where(r => user.Roles.Contains(r.Id) || user.Roles.Contains(r.Name))
                            .Select(r => r.Name)
                            .ToListAsync(cancellationToken);

                            if (!roleNames.Any())
                            {
                                _logger.LogWarning("[{CorrelationId}] ❌ No valid roles found for given IDs: {Roles}", correlationId, string.Join(", ", user.Roles));
                                await tx.RollbackAsync(cancellationToken);
                                return new ApiResult<string>
                                {
                                    Success = false,
                                    Message = "Invalid roles provided.",
                                    StatusCode = "400"
                                };
                            }


                            var existingRoles = await _userManager.GetRolesAsync(existingUser);
                            var rolesToAdd = roleNames.Except(existingRoles, StringComparer.OrdinalIgnoreCase).ToList();

                            if (rolesToAdd.Any())
                            {
                                var addRolesResult = await _userManager.AddToRolesAsync(existingUser, rolesToAdd);
                                if (!addRolesResult.Succeeded)
                                {
                                    _logger.LogWarning("[{CorrelationId}] ⚠️ Failed to add new roles: {Roles}", correlationId, string.Join(", ", rolesToAdd));
                                    await tx.RollbackAsync(cancellationToken);
                                    return new ApiResult<string>
                                    {
                                        Success = false,
                                        Message = "Failed to assign new roles to existing user.",
                                        Errors = addRolesResult.Errors.Select(e => e.Description),
                                        StatusCode = "400"
                                    };
                                }
                            }

                            // Save updated user
                            _context.Users.Update(existingUser);
                            await _context.SaveChangesAsync(cancellationToken);
                            await tx.CommitAsync(cancellationToken);

                            _logger.LogInformation("[{CorrelationId}] Existing user updated with new roles/details - UserId: {UserId}, Roles: {Roles}",
                                correlationId, existingUser.Id, string.Join(", ", roleNames));

                            return new ApiResult<string>
                            {
                                Success = true,
                                Message = " Existing user updated with new roles and details successfully.",
                                Data = existingUser.Id,
                                StatusCode = "200"
                            };
                        }
                    }

                    // Validate phone uniqueness with transaction-level locking
                    if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
                    {
                        var existingPhone = await _context.Users
                            .Where(u => (u.PhoneNumber == user.PhoneNumber || u.Mobile == user.PhoneNumber)
                                     && u.SchoolId == user.SchoolId
                                     && !u.IsDeleted)
                            .AnyAsync(cancellationToken);

                        if (existingPhone)
                        {
                            _logger.LogWarning("[{CorrelationId}] ❌ Phone number already exists: {Phone}", correlationId, user.PhoneNumber);
                            await tx.RollbackAsync(cancellationToken);
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "Phone number is already in use by another user in this school",
                                StatusCode = "409"
                            };
                        }
                    }

                    _logger.LogDebug("[{CorrelationId}] ✓ Email/Phone uniqueness validated", correlationId);

                    // Handle EmployeeId (StaffId) assignment with duplicate prevention
                    // if (!string.IsNullOrWhiteSpace(user.EmployeeId))
                    // {
                    //     // Check if provided EmployeeId is already in use
                    //     var existingStaffId = await _context.Users
                    //         .AsNoTracking()
                    //         .AnyAsync(u => u.StaffId == user.EmployeeId
                    //                        && u.SchoolId == user.SchoolId
                    //                        && !u.IsDeleted, cancellationToken);

                    //     if (existingStaffId)
                    //     {
                    //         _logger.LogWarning("[{CorrelationId}] ❌ StaffId {StaffId} already exists for school {SchoolId}",
                    //             correlationId, user.EmployeeId, user.SchoolId);
                    //         await tx.RollbackAsync(cancellationToken);
                    //         return new ApiResult<string>
                    //         {
                    //             Success = false,
                    //             Message = $"Employee ID '{user.EmployeeId}' is already assigned to another user. Please use a different Employee ID.",
                    //             StatusCode = "409"
                    //         };
                    //     }

                    //     // Assign the provided EmployeeId directly (no auto-generation)
                    //     appUser.StaffId = user.EmployeeId;
                    //     _logger.LogDebug("[{CorrelationId}] ✓ Using provided StaffId: {StaffId}", correlationId, user.EmployeeId);
                    // }
                    // else
                    // {
                    //     // Only auto-generate StaffId if not provided in request
                    //     _logger.LogDebug("[{CorrelationId}] Generating StaffId...", correlationId);
                    //     await GenerateEmployeeIdIfNeededAsync(appUser, user.Roles);

                    //     if (!string.IsNullOrEmpty(appUser.StaffId))
                    //     {
                    //         _logger.LogDebug("[{CorrelationId}] ✓ Generated StaffId: {StaffId}", correlationId, appUser.StaffId);
                    //     }
                    // }                    // Generate secure password
                    
                    _logger.LogDebug("[{CorrelationId}] Generating secure password", correlationId);
                    var newPassword = PasswordGenerator.GeneratePassword();

                    // Create user in Identity system
                    _logger.LogDebug("[{CorrelationId}] Creating user in Identity system", correlationId);
                    var createResult = await CreateUserAsync(appUser, user.Email ?? string.Empty, newPassword);
                    if (!createResult.Success)
                    {
                        _logger.LogError("[{CorrelationId}] ❌ User creation failed: {Message}", correlationId, createResult.Message);
                        await tx.RollbackAsync(cancellationToken);
                        return createResult;
                    }
                    _logger.LogDebug("[{CorrelationId}] ✓ User created with ID: {UserId}", correlationId, createResult.Data);

                    // Step 6: Assign Roles
                    _logger.LogDebug("[{CorrelationId}] Step 6/7: Assigning roles: {Roles}", correlationId, string.Join(", ", user.Roles));
                    var roleResult = await ValidateAndAssignRolesAsync(appUser, user.Roles, user.Email ?? string.Empty, cancellationToken);
                    if (!roleResult.Success)
                    {
                        _logger.LogError("[{CorrelationId}] ❌ Role assignment failed: {Message}", correlationId, roleResult.Message);
                        await tx.RollbackAsync(cancellationToken);
                        return roleResult;
                    }
                    _logger.LogDebug("[{CorrelationId}] ✓ Roles assigned successfully", correlationId);

                    // Assign Reporting Manager (optional)
                    if (!string.IsNullOrWhiteSpace(user.ReportingManager))
                    {
                        _logger.LogDebug("[{CorrelationId}] Assigning reporting manager: {ManagerId}", correlationId, user.ReportingManager);
                        var reportingManagerResult = await AssignReportingManagerAsync(appUser.Id, user.ReportingManager, "system", cancellationToken);
                        if (!reportingManagerResult.Success)
                        {
                            _logger.LogWarning("[{CorrelationId}] ⚠️ Failed to assign reporting manager {ManagerId}: {Error}",
                                correlationId, user.ReportingManager, reportingManagerResult.Message);
                            await tx.RollbackAsync(cancellationToken);
                            return reportingManagerResult;
                        }
                        _logger.LogDebug("[{CorrelationId}] ✓ Reporting manager assigned", correlationId);
                    }

                    var emailStatus = await _entityConfigurationRepository.GetDataMigrationCurrentStatusAsync(cancellationToken);

                    if (!bool.Parse(emailStatus.Data))
                    {
                        // Step 7: Send Welcome Email
                        _logger.LogDebug("[{CorrelationId}] Step 7/7: Sending welcome email to {Email}", correlationId, user.Email);

                        var emailStopwatch = System.Diagnostics.Stopwatch.StartNew();

                        var emailResult = await Task.Run(() => _welcomemail.SendWelcomeEmailAsync(appUser, school, newPassword), cancellationToken);
                        emailStopwatch.Stop();

                        if (!emailResult.success)
                        {
                            _logger.LogError("[{CorrelationId}] ❌ Welcome email failed to send after {EmailTime}ms",
                                correlationId, emailStopwatch.ElapsedMilliseconds);
                            await tx.RollbackAsync(cancellationToken);
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "User creation failed - email sending error",
                                StatusCode = "500"
                            };
                        }
                        _logger.LogDebug("[{CorrelationId}] ✓ Welcome email sent in {EmailTime}ms", correlationId, emailStopwatch.ElapsedMilliseconds);
                    }
                    // Commit transaction
                    await tx.CommitAsync(cancellationToken);
                    _logger.LogDebug("[{CorrelationId}] ✓ Transaction committed successfully", correlationId);

                    // Invalidate cache for consistency
                    InvalidateUserCache(user.SchoolId);

                    stopwatch.Stop();

                    // Success logging with detailed metrics
                    _logger.LogInformation(
                        "[{CorrelationId}] ✅ User created successfully - UserId: {UserId}, Email: {Email}, StaffId: {StaffId}, " +
                        "Department: {Department}, Designation: {Designation}, Roles: {Roles}, TotalTime: {ElapsedMs}ms",
                        correlationId, createResult.Data, appUser.Email, appUser.StaffId?.ToString() ?? "N/A",
                        appUser.DepartmentId?.ToString() ?? "N/A", appUser.DesignationId?.ToString() ?? "N/A",
                        string.Join(", ", user.Roles), stopwatch.ElapsedMilliseconds);

                    // Security audit log
                    _logger.LogWarning("[{CorrelationId}] 🔐 SECURITY AUDIT: User account created - UserId: {UserId}, Email: {Email}, " +
                        "StaffId: {StaffId}, Roles: {Roles}, CreatedBy: System, IP: N/A",
                        correlationId, createResult.Data, appUser.Email, appUser.StaffId?.ToString() ?? "N/A", string.Join(", ", user.Roles));

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "User Created Successfully",
                        Data = createResult.Data,
                        StatusCode = "201"
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[{CorrelationId}] ❌ Transaction failed: {ErrorType} - {Message}",
                        correlationId, ex.GetType().Name, ex.Message);
                    await tx.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (OperationCanceledException ex)
            {
                stopwatch.Stop();
                _logger.LogWarning(ex, "[{CorrelationId}] ⚠️ Operation cancelled after {ElapsedMs}ms - Email: {Email}",
                    correlationId, stopwatch.ElapsedMilliseconds, user?.Email);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Operation was cancelled",
                    StatusCode = "408"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex,
                    "[{CorrelationId}] ❌ User creation failed after {ElapsedMs}ms - Email: {Email}, SchoolId: {SchoolId}, " +
                    "ErrorType: {ErrorType}, Message: {Message}",
                    correlationId, stopwatch.ElapsedMilliseconds, user?.Email, user?.SchoolId,
                    ex.GetType().Name, ex.Message);

                // Return user-friendly error messages
                if (ex is ArgumentException or ArgumentNullException)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"Invalid user data: {ex.Message}",
                        Errors = new[] { ex.Message },
                        StatusCode = "400"
                    };
                }

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An error occurred while creating the user. Please try again.",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<IEnumerable<UserResponse>>> GetAllTransportDriversAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all TRANSPORT_DRIVER users for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Fetch all users with TRANSPORT_DRIVER role
                var driverUserIds = await (from userRole in _context.UserRoles
                                           join role in _context.Roles on userRole.RoleId equals role.Id
                                           where role.Name == "transport_driver"
                                           select userRole.UserId)
                                          .Distinct()
                                          .ToListAsync(cancellationToken);

                if (!driverUserIds.Any())
                {
                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = "No transport drivers found",
                        Data = new List<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                var usersQuery = from user in _context.Users.AsNoTracking()
                                 where user.SchoolId == schoolId && driverUserIds.Contains(user.Id) && !user.IsDeleted
                                 select new
                                 {
                                     User = new
                                     {
                                         user.Id,
                                         user.FirstName,
                                         user.MiddleName,
                                         user.LastName,
                                         user.Email,
                                         user.PhoneNumber,
                                         user.Mobile,
                                         user.AlternatePhoneNumber,
                                         user.Address,
                                         user.City,
                                         user.State,
                                         user.PinCode,
                                         user.ProfileImageName,
                                         user.BloodGroup,
                                         //  user.PersonalEmail,
                                         user.PermanentAddress,
                                         user.HouseType,
                                         user.StayingAtCurrentResidenceSince,
                                         user.LivingInCurrentCitySince,
                                         user.MaritalStatus,
                                         user.Gender,
                                         user.DOB,
                                         user.DateOfJoin,
                                         user.SchoolId,
                                         user.Status,
                                         user.WorkLocation,
                                         user.EmployeeType,
                                         user.CompanyType,
                                         user.ProbationPeriod,
                                         user.JobTitle,
                                         user.StaffId,
                                         user.DepartmentId,
                                         user.DesignationId,
                                         user.LicenseNumber,
                                         user.LicenseExpireDate
                                     },
                                     DepartmentId = user.DepartmentId,
                                     DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                                     DesignationId = user.DesignationId,
                                     DesignationName = user.Designation != null ? user.Designation.Name : null,
                                     WorkLocation = user.WorkLocation
                                 };

                var usersWithDetails = await usersQuery.ToListAsync(cancellationToken);

                // Batch fetch all managers
                var userIds = usersWithDetails.Select(u => u.User.Id).ToList();

                var managers = await (from rm in _context.ReportingManagers
                                      join m in _context.Users on rm.ManagerId.ToString() equals m.Id
                                      where userIds.Contains(rm.EmployeeId.ToString())
                                      select new
                                      {
                                          EmployeeId = rm.EmployeeId.ToString(),
                                          ManagerId = m.Id,
                                          ManagerFirstName = m.FirstName,
                                          ManagerLastName = m.LastName
                                      })
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);

                var managersByUser = managers
                    .GroupBy(m => m.EmployeeId)
                    .ToDictionary(g => g.Key, g =>
                    {
                        var first = g.First();
                        return new { first.ManagerId, ManagerName = $"{first.ManagerFirstName} {first.ManagerLastName}".Trim() };
                    });

                var response = usersWithDetails.Select(ud =>
                {
                    var manager = managersByUser.GetValueOrDefault(ud.User.Id);

                    var appUser = new Applicationuser
                    {
                        Id = ud.User.Id,
                        FirstName = ud.User.FirstName,
                        MiddleName = ud.User.MiddleName,
                        LastName = ud.User.LastName,
                        Email = ud.User.Email,
                        PhoneNumber = ud.User.PhoneNumber,
                        Mobile = ud.User.Mobile,
                        AlternatePhoneNumber = ud.User.AlternatePhoneNumber,
                        Address = ud.User.Address,
                        City = ud.User.City,
                        State = ud.User.State,
                        PinCode = ud.User.PinCode,
                        ProfileImageName = ud.User.ProfileImageName,
                        BloodGroup = ud.User.BloodGroup,
                        // PersonalEmail = ud.User.PersonalEmail,
                        PermanentAddress = ud.User.PermanentAddress,
                        HouseType = ud.User.HouseType,
                        StayingAtCurrentResidenceSince = ud.User.StayingAtCurrentResidenceSince,
                        LivingInCurrentCitySince = ud.User.LivingInCurrentCitySince,
                        MaritalStatus = ud.User.MaritalStatus,
                        Gender = ud.User.Gender,
                        DOB = ud.User.DOB,
                        DateOfJoin = ud.User.DateOfJoin,
                        SchoolId = ud.User.SchoolId,
                        Status = ud.User.Status,
                        WorkLocation = ud.User.WorkLocation,
                        EmployeeType = ud.User.EmployeeType,
                        CompanyType = ud.User.CompanyType,
                        ProbationPeriod = ud.User.ProbationPeriod,
                        JobTitle = ud.User.JobTitle,
                        StaffId = ud.User.StaffId,
                        LicenseNumber = ud.User.LicenseNumber,
                        LicenseExpireDate = ud.User.LicenseExpireDate
                        // WorkLocation = new WorkLocation { Location = ud.WorkLocationName }
                    };

                    return MapToResponseWithDepartmentDesignation(
                        appUser,
                        new List<string> { "transport_driver" },
                        ud.DepartmentId,
                        ud.DepartmentName,
                        ud.DesignationId,
                        ud.DesignationName,
                        manager?.ManagerId,
                        manager?.ManagerName
                    );
                }).ToList();

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {response.Count} transport drivers successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to fetch TRANSPORT_DRIVER users after {ElapsedMs}ms - SchoolId: {SchoolId}",
                    stopwatch.ElapsedMilliseconds, schoolId);

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching transport drivers",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("GetAllTransportDriversAsync completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        public async Task<ApiResult<IEnumerable<UserResponse>>> GetAllCaretakerAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all TRANSPORT_CARETAKER users for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Fetch all users with TRANSPORT_DRIVER role
                var driverUserIds = await (from userRole in _context.UserRoles
                                           join role in _context.Roles on userRole.RoleId equals role.Id
                                           where role.Name == "transport_caretaker"
                                           select userRole.UserId)
                                          .Distinct()
                                          .ToListAsync(cancellationToken);

                if (!driverUserIds.Any())
                {
                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = "No transport drivers found",
                        Data = new List<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                var usersQuery = from user in _context.Users.AsNoTracking()
                                 where user.SchoolId == schoolId && driverUserIds.Contains(user.Id) && !user.IsDeleted
                                 select new
                                 {
                                     User = new
                                     {
                                         user.Id,
                                         user.FirstName,
                                         user.MiddleName,
                                         user.LastName,
                                         user.Email,
                                         user.PhoneNumber,
                                         user.Mobile,
                                         user.AlternatePhoneNumber,
                                         user.Address,
                                         user.City,
                                         user.State,
                                         user.PinCode,
                                         user.ProfileImageName,
                                         user.BloodGroup,
                                         //  user.PersonalEmail,
                                         user.PermanentAddress,
                                         user.HouseType,
                                         user.StayingAtCurrentResidenceSince,
                                         user.LivingInCurrentCitySince,
                                         user.MaritalStatus,
                                         user.Gender,
                                         user.DOB,
                                         user.DateOfJoin,
                                         user.SchoolId,
                                         user.Status,
                                         user.WorkLocation,
                                         user.EmployeeType,
                                         user.CompanyType,
                                         user.ProbationPeriod,
                                         user.JobTitle,
                                         user.StaffId,
                                         user.DepartmentId,
                                         user.DesignationId
                                     },
                                     DepartmentId = user.DepartmentId,
                                     DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                                     DesignationId = user.DesignationId,
                                     DesignationName = user.Designation != null ? user.Designation.Name : null,
                                     WorkLocation = user.WorkLocation
                                 };

                var usersWithDetails = await usersQuery.ToListAsync(cancellationToken);

                // Batch fetch all managers
                var userIds = usersWithDetails.Select(u => u.User.Id).ToList();

                var managers = await (from rm in _context.ReportingManagers
                                      join m in _context.Users on rm.ManagerId.ToString() equals m.Id
                                      where userIds.Contains(rm.EmployeeId.ToString())
                                      select new
                                      {
                                          EmployeeId = rm.EmployeeId.ToString(),
                                          ManagerId = m.Id,
                                          ManagerFirstName = m.FirstName,
                                          ManagerLastName = m.LastName
                                      })
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);

                var managersByUser = managers
                    .GroupBy(m => m.EmployeeId)
                    .ToDictionary(g => g.Key, g =>
                    {
                        var first = g.First();
                        return new { first.ManagerId, ManagerName = $"{first.ManagerFirstName} {first.ManagerLastName}".Trim() };
                    });

                var response = usersWithDetails.Select(ud =>
                {
                    var manager = managersByUser.GetValueOrDefault(ud.User.Id);

                    var appUser = new Applicationuser
                    {
                        Id = ud.User.Id,
                        FirstName = ud.User.FirstName,
                        MiddleName = ud.User.MiddleName,
                        LastName = ud.User.LastName,
                        Email = ud.User.Email,
                        PhoneNumber = ud.User.PhoneNumber,
                        Mobile = ud.User.Mobile,
                        AlternatePhoneNumber = ud.User.AlternatePhoneNumber,
                        Address = ud.User.Address,
                        City = ud.User.City,
                        State = ud.User.State,
                        PinCode = ud.User.PinCode,
                        ProfileImageName = ud.User.ProfileImageName,
                        BloodGroup = ud.User.BloodGroup,
                        // PersonalEmail = ud.User.PersonalEmail,
                        PermanentAddress = ud.User.PermanentAddress,
                        HouseType = ud.User.HouseType,
                        StayingAtCurrentResidenceSince = ud.User.StayingAtCurrentResidenceSince,
                        LivingInCurrentCitySince = ud.User.LivingInCurrentCitySince,
                        MaritalStatus = ud.User.MaritalStatus,
                        Gender = ud.User.Gender,
                        DOB = ud.User.DOB,
                        DateOfJoin = ud.User.DateOfJoin,
                        SchoolId = ud.User.SchoolId,
                        Status = ud.User.Status,
                        WorkLocation = ud.User.WorkLocation,
                        EmployeeType = ud.User.EmployeeType,
                        CompanyType = ud.User.CompanyType,
                        ProbationPeriod = ud.User.ProbationPeriod,
                        JobTitle = ud.User.JobTitle,
                        StaffId = ud.User.StaffId,
                        // WorkLocation = new WorkLocation { Location = ud.WorkLocationName }
                    };

                    return MapToResponseWithDepartmentDesignation(
                        appUser,
                        new List<string> { "transport_caretaker" },
                        ud.DepartmentId,
                        ud.DepartmentName,
                        ud.DesignationId,
                        ud.DesignationName,
                        manager?.ManagerId,
                        manager?.ManagerName
                    );
                }).ToList();

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {response.Count} transport caretaker successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to fetch TRANSPORT_CARETAKER users after {ElapsedMs}ms - SchoolId: {SchoolId}",
                    stopwatch.ElapsedMilliseconds, schoolId);

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching transport drivers",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("GetAllTransportDriversAsync completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        /// <summary>
        /// Performs a soft delete on a user by marking them as deleted without removing from database.
        /// Sets the IsDeleted flag to true and updates the lastUpdatedDate timestamp.
        /// </summary>
        /// <param name="userId">Unique identifier of the user to delete</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure of the delete operation</returns>
        /// 

        public async Task<ApiResult<IEnumerable<UserResponse>>> GetAllActiveTransportDriversAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all ACTIVE TRANSPORT_DRIVER users for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Fetch all users with TRANSPORT_DRIVER role
                var driverUserIds = await (from userRole in _context.UserRoles
                                           join role in _context.Roles on userRole.RoleId equals role.Id
                                           where role.Name == "transport_driver"
                                           select userRole.UserId)
                                          .Distinct()
                                          .ToListAsync(cancellationToken);

                if (!driverUserIds.Any())
                {
                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = "No active transport drivers found",
                        Data = new List<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                // Filter only active users
                var usersQuery = from user in _context.Users.AsNoTracking()
                                 where user.SchoolId == schoolId
                                       && driverUserIds.Contains(user.Id)
                                       && !user.IsDeleted
                                       && user.Status == UserStatus.Active
                                 select new
                                 {
                                     User = new
                                     {
                                         user.Id,
                                         user.FirstName,
                                         user.MiddleName,
                                         user.LastName,
                                         user.Email,
                                         user.PhoneNumber,
                                         user.Mobile,
                                         user.AlternatePhoneNumber,
                                         user.Address,
                                         user.City,
                                         user.State,
                                         user.PinCode,
                                         user.ProfileImageName,
                                         user.BloodGroup,
                                         //  user.PersonalEmail,
                                         user.PermanentAddress,
                                         user.HouseType,
                                         user.StayingAtCurrentResidenceSince,
                                         user.LivingInCurrentCitySince,
                                         user.MaritalStatus,
                                         user.Gender,
                                         user.DOB,
                                         user.DateOfJoin,
                                         user.SchoolId,
                                         user.Status,
                                         user.WorkLocation,
                                         user.EmployeeType,
                                         user.CompanyType,
                                         user.ProbationPeriod,
                                         user.JobTitle,
                                         user.StaffId,
                                         user.DepartmentId,
                                         user.DesignationId
                                     },
                                     DepartmentId = user.DepartmentId,
                                     DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                                     DesignationId = user.DesignationId,
                                     DesignationName = user.Designation != null ? user.Designation.Name : null,
                                     WorkLocation = user.WorkLocation
                                 };

                var usersWithDetails = await usersQuery.ToListAsync(cancellationToken);

                // Batch fetch managers
                var userIds = usersWithDetails.Select(u => u.User.Id).ToList();

                var managers = await (from rm in _context.ReportingManagers
                                      join m in _context.Users on rm.ManagerId.ToString() equals m.Id
                                      where userIds.Contains(rm.EmployeeId.ToString())
                                      select new
                                      {
                                          EmployeeId = rm.EmployeeId.ToString(),
                                          ManagerId = m.Id,
                                          ManagerFirstName = m.FirstName,
                                          ManagerLastName = m.LastName
                                      })
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);

                var managersByUser = managers
                    .GroupBy(m => m.EmployeeId)
                    .ToDictionary(g => g.Key, g =>
                    {
                        var first = g.First();
                        return new { first.ManagerId, ManagerName = $"{first.ManagerFirstName} {first.ManagerLastName}".Trim() };
                    });

                var response = usersWithDetails.Select(ud =>
                {
                    var manager = managersByUser.GetValueOrDefault(ud.User.Id);

                    var appUser = new Applicationuser
                    {
                        Id = ud.User.Id,
                        FirstName = ud.User.FirstName,
                        MiddleName = ud.User.MiddleName,
                        LastName = ud.User.LastName,
                        Email = ud.User.Email,
                        PhoneNumber = ud.User.PhoneNumber,
                        Mobile = ud.User.Mobile,
                        AlternatePhoneNumber = ud.User.AlternatePhoneNumber,
                        Address = ud.User.Address,
                        City = ud.User.City,
                        State = ud.User.State,
                        PinCode = ud.User.PinCode,
                        ProfileImageName = ud.User.ProfileImageName,
                        BloodGroup = ud.User.BloodGroup,
                        // PersonalEmail = ud.User.PersonalEmail,
                        PermanentAddress = ud.User.PermanentAddress,
                        HouseType = ud.User.HouseType,
                        StayingAtCurrentResidenceSince = ud.User.StayingAtCurrentResidenceSince,
                        LivingInCurrentCitySince = ud.User.LivingInCurrentCitySince,
                        MaritalStatus = ud.User.MaritalStatus,
                        Gender = ud.User.Gender,
                        DOB = ud.User.DOB,
                        DateOfJoin = ud.User.DateOfJoin,
                        SchoolId = ud.User.SchoolId,
                        Status = ud.User.Status,
                        WorkLocation = ud.User.WorkLocation,
                        EmployeeType = ud.User.EmployeeType,
                        CompanyType = ud.User.CompanyType,
                        ProbationPeriod = ud.User.ProbationPeriod,
                        JobTitle = ud.User.JobTitle,
                        StaffId = ud.User.StaffId,
                    };

                    return MapToResponseWithDepartmentDesignation(
                        appUser,
                        new List<string> { "transport_driver" },
                        ud.DepartmentId,
                        ud.DepartmentName,
                        ud.DesignationId,
                        ud.DesignationName,
                        manager?.ManagerId,
                        manager?.ManagerName
                    );
                }).ToList();

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {response.Count} active transport drivers successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to fetch ACTIVE TRANSPORT_DRIVER users after {ElapsedMs}ms - SchoolId: {SchoolId}",
                    stopwatch.ElapsedMilliseconds, schoolId);

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching active transport drivers",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("GetAllActiveTransportDriversAsync completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        public async Task<ApiResult<IEnumerable<UserResponse>>> GetAllActiveCaretakerAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all ACTIVE TRANSPORT_CARETAKER users for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Fetch all users with TRANSPORT_CARETAKER role
                var caretakerUserIds = await (from userRole in _context.UserRoles
                                              join role in _context.Roles on userRole.RoleId equals role.Id
                                              where role.Name == "transport_caretaker"
                                              select userRole.UserId)
                                             .Distinct()
                                             .ToListAsync(cancellationToken);

                if (!caretakerUserIds.Any())
                {
                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = "No active transport caretakers found",
                        Data = new List<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                // Filter only active caretakers
                var usersQuery = from user in _context.Users.AsNoTracking()
                                 where user.SchoolId == schoolId
                                       && caretakerUserIds.Contains(user.Id)
                                       && !user.IsDeleted
                                       && user.Status == UserStatus.Active
                                 select new
                                 {
                                     User = new
                                     {
                                         user.Id,
                                         user.FirstName,
                                         user.MiddleName,
                                         user.LastName,
                                         user.Email,
                                         user.PhoneNumber,
                                         user.Mobile,
                                         user.AlternatePhoneNumber,
                                         user.Address,
                                         user.City,
                                         user.State,
                                         user.PinCode,
                                         user.ProfileImageName,
                                         user.BloodGroup,
                                         //  user.PersonalEmail,
                                         user.PermanentAddress,
                                         user.HouseType,
                                         user.StayingAtCurrentResidenceSince,
                                         user.LivingInCurrentCitySince,
                                         user.MaritalStatus,
                                         user.Gender,
                                         user.DOB,
                                         user.DateOfJoin,
                                         user.SchoolId,
                                         user.Status,
                                         user.WorkLocation,
                                         user.EmployeeType,
                                         user.CompanyType,
                                         user.ProbationPeriod,
                                         user.JobTitle,
                                         user.StaffId,
                                         user.DepartmentId,
                                         user.DesignationId
                                     },
                                     DepartmentId = user.DepartmentId,
                                     DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                                     DesignationId = user.DesignationId,
                                     DesignationName = user.Designation != null ? user.Designation.Name : null,
                                     WorkLocation = user.WorkLocation
                                 };

                var usersWithDetails = await usersQuery.ToListAsync(cancellationToken);

                // Batch fetch all managers
                var userIds = usersWithDetails.Select(u => u.User.Id).ToList();

                var managers = await (from rm in _context.ReportingManagers
                                      join m in _context.Users on rm.ManagerId.ToString() equals m.Id
                                      where userIds.Contains(rm.EmployeeId.ToString())
                                      select new
                                      {
                                          EmployeeId = rm.EmployeeId.ToString(),
                                          ManagerId = m.Id,
                                          ManagerFirstName = m.FirstName,
                                          ManagerLastName = m.LastName
                                      })
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);

                var managersByUser = managers
                    .GroupBy(m => m.EmployeeId)
                    .ToDictionary(g => g.Key, g =>
                    {
                        var first = g.First();
                        return new { first.ManagerId, ManagerName = $"{first.ManagerFirstName} {first.ManagerLastName}".Trim() };
                    });

                var response = usersWithDetails.Select(ud =>
                {
                    var manager = managersByUser.GetValueOrDefault(ud.User.Id);

                    var appUser = new Applicationuser
                    {
                        Id = ud.User.Id,
                        FirstName = ud.User.FirstName,
                        MiddleName = ud.User.MiddleName,
                        LastName = ud.User.LastName,
                        Email = ud.User.Email,
                        PhoneNumber = ud.User.PhoneNumber,
                        Mobile = ud.User.Mobile,
                        AlternatePhoneNumber = ud.User.AlternatePhoneNumber,
                        Address = ud.User.Address,
                        City = ud.User.City,
                        State = ud.User.State,
                        PinCode = ud.User.PinCode,
                        ProfileImageName = ud.User.ProfileImageName,
                        BloodGroup = ud.User.BloodGroup,
                        // PersonalEmail = ud.User.PersonalEmail,
                        PermanentAddress = ud.User.PermanentAddress,
                        HouseType = ud.User.HouseType,
                        StayingAtCurrentResidenceSince = ud.User.StayingAtCurrentResidenceSince,
                        LivingInCurrentCitySince = ud.User.LivingInCurrentCitySince,
                        MaritalStatus = ud.User.MaritalStatus,
                        Gender = ud.User.Gender,
                        DOB = ud.User.DOB,
                        DateOfJoin = ud.User.DateOfJoin,
                        SchoolId = ud.User.SchoolId,
                        Status = ud.User.Status,
                        WorkLocation = ud.User.WorkLocation,
                        EmployeeType = ud.User.EmployeeType,
                        CompanyType = ud.User.CompanyType,
                        ProbationPeriod = ud.User.ProbationPeriod,
                        JobTitle = ud.User.JobTitle,
                        StaffId = ud.User.StaffId,
                    };

                    return MapToResponseWithDepartmentDesignation(
                        appUser,
                        new List<string> { "transport_caretaker" },
                        ud.DepartmentId,
                        ud.DepartmentName,
                        ud.DesignationId,
                        ud.DesignationName,
                        manager?.ManagerId,
                        manager?.ManagerName
                    );
                }).ToList();

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {response.Count} active transport caretakers successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to fetch ACTIVE TRANSPORT_CARETAKER users after {ElapsedMs}ms - SchoolId: {SchoolId}",
                    stopwatch.ElapsedMilliseconds, schoolId);

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching active transport caretakers",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("GetAllActiveCaretakerAsync completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }
        public async Task<ApiResult<string>> DeleteUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting user deletion process for UserId: {UserId}", userId);
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            var idStr = userId.ToString();
            var user = await _userManager.FindByIdAsync(idStr);
            if (user == null)
            {
                _logger.LogInformation("DeleteUserAsync: user {UserId} not found", idStr);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "User Not Found",
                    StatusCode = "404"
                };
            }

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                user.IsDeleted = true;
                user.lastUpdatedDate = DateTime.UtcNow;

                // 🚀 FIX: Add the missing SaveChangesAsync call
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    await tx.RollbackAsync();
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Failed to delete user",
                        Errors = updateResult.Errors.Select(e => e.Description),
                        StatusCode = "500"
                    };
                }

                await tx.CommitAsync();

                // Invalidate cache after successful user deletion
                InvalidateUserCache(user.SchoolId);

                stopwatch.Stop();

                _logger.LogInformation("User soft-deleted successfully. UserId: {UserId}, Email: {Email}, ExecutionTime: {ElapsedMs}ms",
                    userId, user.Email, stopwatch.ElapsedMilliseconds);
                _logger.LogWarning("Security Audit: User account soft-deleted - UserId: {UserId}, Email: {Email}, DeletedBy: System",
                    userId, user.Email);

                return new ApiResult<string>
                {
                    Success = true,
                    Message = "User Deleted Successfully",
                    Data = "User Deleted Successfully",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to delete user after {ElapsedMs}ms - UserId: {UserId}, Email: {Email}, ErrorType: {ErrorType}",
                    stopwatch.ElapsedMilliseconds, userId, user?.Email, ex.GetType().Name);
                await tx.RollbackAsync();
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"Error deleting user {idStr}",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("DeleteUserAsync completed in {ElapsedMs}ms for UserId: {UserId}",
                        stopwatch.ElapsedMilliseconds, userId);
                }
            }
        }

        /// <summary>
        /// Updates an existing user's information including personal details, profile image, and roles.
        /// Handles email changes by generating new passwords and sending notification emails.
        /// Uses database transactions to ensure data consistency across all operations.
        /// </summary>
        /// <param name="user">Update request containing the user ID and fields to update</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure with detailed error messages</returns>
        public async Task<ApiResult<string>> UpdateUserAsync(UpdateUserRequest user, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Starting user update process for UserId: {UserId}", user?.Id);

            if (user == null)
            {
                _logger.LogWarning("UpdateUserAsync called with null user request");
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "User request cannot be null",
                    StatusCode = "400"
                };
            }

            try
            {
                // Find existing user
                var existingUser = await _userManager.FindByIdAsync(user.Id.ToString());
                if (existingUser == null)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "User not found",
                        StatusCode = "404"
                    };
                }

                // Validate profile image file if provided
                if (user.ProfileImageFile != null)
                {
                    // Check if file is empty
                    if (user.ProfileImageFile.Length == 0)
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Profile image file cannot be empty",
                            StatusCode = "400"
                        };
                    }

                    // Check file size limit (e.g., 5MB)
                    const long maxFileSize = 5 * 1024 * 1024; // 5MB
                    if (user.ProfileImageFile.Length > maxFileSize)
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Profile image file size cannot exceed 5MB",
                            StatusCode = "400"
                        };
                    }

                    // Check file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                    var fileExtension = Path.GetExtension(user.ProfileImageFile.FileName?.ToLowerInvariant());
                    if (string.IsNullOrEmpty(fileExtension) || !allowedExtensions.Contains(fileExtension))
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Profile image must be a valid image file (jpg, jpeg, png, gif, bmp)",
                            StatusCode = "400"
                        };
                    }
                }

                // Check if email is being changed
                bool emailChanged = !string.IsNullOrEmpty(user.OfficialEmail) &&
                                  !user.OfficialEmail.Equals(existingUser.Email, StringComparison.OrdinalIgnoreCase);

                using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    // Process update operations
                    var updateResult = await ProcessUserUpdateAsync(existingUser, user, emailChanged, cancellationToken);
                    if (!updateResult.Success)
                        return updateResult;

                    await tx.CommitAsync(cancellationToken);

                    // Invalidate cache after successful user update
                    InvalidateUserCache(existingUser.SchoolId);

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "User updated successfully",
                        Data = existingUser.Id,
                        StatusCode = "204"
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating user {UserId}", user.Id);
                    await tx.RollbackAsync(cancellationToken);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Transaction failed during user update",
                        Errors = new[] { ex.Message },
                        StatusCode = "500"
                    };
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to update user after {ElapsedMs}ms - UserId: {UserId}, ErrorType: {ErrorType}",
                    stopwatch.ElapsedMilliseconds, user?.Id, ex.GetType().Name);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An error occurred while updating the user",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("UpdateUserAsync completed in {ElapsedMs}ms for UserId: {UserId}",
                        stopwatch.ElapsedMilliseconds, user?.Id);
                }
            }
        }

        /// <summary>
        /// Updates an existing user's profile using CreateUserRequest format by admin.
        /// This method accepts the same format as AddUserAsync but updates instead of creating.
        /// Handles personal details, department, designation, work location, and role updates.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to update</param>
        /// <param name="user">Update request containing user details in CreateUserRequest format</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure with detailed error messages</returns>
        /// 


        public async Task<ApiResult<string>> UpdateUserProfileByAdminAsync(Guid userId, UpdateUserByAdminRequest user, CancellationToken cancellationToken)
        {
            if (user == null)
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "User request cannot be null",
                    StatusCode = "400"
                };

            try
            {
                _logger.LogInformation("UpdateUserProfileByAdminAsync - UserId: {UserId}, DepartmentId: {DepartmentId}, DesignationId: {DesignationId}",
                    userId, user.DepartmentId, user.DesignationId);

                var idStr = userId.ToString();
                var existingUser = await _userManager.FindByIdAsync(idStr);
                if (existingUser == null)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "User not found",
                        StatusCode = "404"
                    };
                }

                // Check if email is being changed
                bool emailChanged = !string.IsNullOrEmpty(user.Email) &&
                                  !user.Email.Trim().Equals(existingUser.Email?.Trim() ?? string.Empty, StringComparison.OrdinalIgnoreCase);

                if (emailChanged)
                {
                    _logger.LogInformation("Email change detected for UserId: {UserId} - Old: {OldEmail}, New: {NewEmail}",
                        userId, existingUser.Email, user.Email);
                }

                using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    _logger.LogDebug("About to call UpdateUserPropertiesFromCreateRequest");

                    // Update basic properties from CreateUserRequest
                    var updateResult = await UpdateUserPropertiesFromCreateRequest(existingUser, user);
                    if (!updateResult.Success)
                    {
                        _logger.LogError("UpdateUserPropertiesFromCreateRequest failed: {Message}", updateResult.Message);
                        return updateResult;
                    }

                    _logger.LogDebug("UpdateUserPropertiesFromCreateRequest completed successfully");

                    // Update roles if provided and not empty
                    // Only update roles if the list is not null and contains at least one role
                    // This prevents accidentally removing all roles when an empty list is passed
                    if (user.Roles != null && user.Roles.Count > 0)
                    {
                        var roleResult = await UpdateUserRolesAsync(existingUser, user.Roles, cancellationToken);
                        if (!roleResult.Success)
                            return roleResult;
                    }

                    // Save changes
                    var saveResult = await _userManager.UpdateAsync(existingUser);
                    if (!saveResult.Succeeded)
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Failed to update user profile",
                            Errors = saveResult.Errors.Select(e => e.Description),
                            StatusCode = "400"
                        };
                    }

                    // Handle email change - send new password
                    if (emailChanged)
                    {
                        var emailResult = await HandleEmailChangeAsync(existingUser);
                        if (!emailResult.Success)
                        {
                            _logger.LogError("Failed to handle email change for UserId: {UserId}", userId);
                            await tx.RollbackAsync(cancellationToken);
                            return emailResult;
                        }

                        _logger.LogInformation("Successfully sent new password to updated email: {Email} for UserId: {UserId}",
                            existingUser.Email, userId);
                    }

                    await tx.CommitAsync(cancellationToken);

                    // Invalidate cache after successful user profile update
                    InvalidateUserCache(existingUser.SchoolId);

                    return new ApiResult<string>
                    {
                        Success = true,
                        Message = "User profile updated successfully",
                        Data = existingUser.Id,
                        StatusCode = "200"
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating user profile {UserId}", userId);
                    await tx.RollbackAsync(cancellationToken);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Transaction failed during user profile update",
                        Errors = new[] { ex.Message },
                        StatusCode = "500"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile {UserId}", userId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "An error occurred while updating the user profile",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Checks if a user exists in the system by their unique identifier.
        /// </summary>
        /// <param name="userId">Unique identifier of the user to check</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing boolean indicating if user exists</returns>
        public async Task<ApiResult<bool>> UserExistsAsync(Guid userId, CancellationToken cancellationToken)
        {
            var idStr = userId.ToString();
            var user = await _userManager.FindByIdAsync(idStr);
            return new ApiResult<bool>
            {
                Success = true,
                Message = user != null ? "User exists" : "User does not exist",
                Data = user != null,
                StatusCode = "200"
            };
        }

        /// <summary>
        /// Retrieves all users from the system with their assigned roles, department, and designation using optimized single-query approach.
        /// Excludes users with 'Parent' role to return only staff members.
        /// Uses a single complex query with joins to fetch all related data in one database round trip for maximum performance.
        /// Optimized to handle large datasets efficiently without N+1 query problems.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school to retrieve users for</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <param name="statusFilter">Optional filter by user status (Active/Inactive)</param>
        /// <returns>ApiResult containing collection of all users with their role assignments, department, and designation information</returns>
        public async Task<ApiResult<IEnumerable<UserResponse>>> GetAllUsersAsync(int schoolId, CancellationToken cancellationToken, UserStatus? statusFilter = null)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all non-parent users for SchoolId: {SchoolId}, StatusFilter: {StatusFilter}", schoolId, statusFilter?.ToString() ?? "All");

            try
            {
                // Check if data is cached
                // var cacheKey = $"Users_School_{schoolId}_{statusFilter?.ToString() ?? "All"}";
                // if (_memoryCache.TryGetValue(cacheKey, out IEnumerable<UserResponse>? cachedUsers) && cachedUsers != null)
                // {
                //     _logger.LogDebug("Retrieved {Count} users from cache for SchoolId: {SchoolId}", cachedUsers.Count(), schoolId);
                //     return new ApiResult<IEnumerable<UserResponse>>
                //     {
                //         Success = true,
                //         Message = $"Retrieved {cachedUsers.Count()} non-parent users from cache successfully",
                //         Data = cachedUsers,
                //         StatusCode = "200"
                //     };
                // }

                // Use a single optimized query with all necessary joins to avoid multiple database calls
                var usersQuery = from user in _context.Users.AsNoTracking()
                                 where user.SchoolId == schoolId
                                       && !user.IsDeleted
                                       //  Include users having at least one non-parent role
                                       && (
                                           from ur in _context.UserRoles
                                           join r in _context.Roles on ur.RoleId equals r.Id
                                           where ur.UserId == user.Id
                                           select r
                                       ).Any(r => r.NormalizedName != "PARENT")
                                 // Apply status filter if provided
                                 where !statusFilter.HasValue || user.Status == statusFilter.Value
                                 orderby user.CreatedDate descending
                                 select new
                                 {
                                     // User basic information
                                     UserId = user.Id,
                                     user.StaffPrefix,
                                     user.StaffId,
                                     user.FirstName,
                                     user.MiddleName,
                                     user.LastName,
                                     user.Email,
                                     user.PhoneNumber,
                                     user.Mobile,
                                     user.AlternatePhoneNumber,
                                     user.Address,
                                     user.City,
                                     user.State,
                                     user.PinCode,
                                     user.ProfileImageName,
                                     user.BloodGroup,
                                     //  user.PersonalEmail,
                                     user.PermanentAddress,
                                     user.HouseType,
                                     user.StayingAtCurrentResidenceSince,
                                     user.LivingInCurrentCitySince,
                                     user.MaritalStatus,
                                     user.Gender,
                                     user.DOB,
                                     user.DateOfJoin,
                                     user.SchoolId,
                                     user.Status,
                                     user.WorkLocation,
                                     user.EmployeeType,
                                     user.CompanyType,
                                     user.ProbationPeriod,
                                     user.JobTitle,
                                     user.DepartmentId,
                                     user.DesignationId,

                                     // Related entity information with null-safe navigation
                                     DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                                     DesignationName = user.Designation != null ? user.Designation.Name : null,
                                     //  WorkLocationName = user.WorkLocation != null ? user.WorkLocation.Location : null,

                                     // Get all roles for this user in a single subquery
                                     Roles = (from userRole in _context.UserRoles
                                              join role in _context.Roles on userRole.RoleId equals role.Id
                                              where userRole.UserId == user.Id && role.Name != null
                                              select role.Name).ToList(),

                                     // Get manager information in a single subquery
                                     // First check ReportingManagers, if not found check DirectReports
                                     ManagerInfo = (from rm in _context.ReportingManagers
                                                    join manager in _context.Users on rm.ManagerId.ToString() equals manager.Id
                                                    where rm.EmployeeId.ToString() == user.Id
                                                    select new
                                                    {
                                                        ManagerId = manager.Id,
                                                        ManagerName = (manager.FirstName + " " + manager.MiddleName + " " + manager.LastName).Trim()
                                                    }).FirstOrDefault()
                                                    ??
                                                    // If no ReportingManager found, check DirectReports table
                                                    (from dr in _context.DirectReports
                                                     join manager in _context.Users on dr.AdminId.ToString() equals manager.Id
                                                     where dr.UserId.ToString() == user.Id && dr.AdminId != null
                                                     select new
                                                     {
                                                         ManagerId = manager.Id,
                                                         ManagerName = (manager.FirstName + " " + manager.MiddleName + " " + manager.LastName).Trim()
                                                     }).FirstOrDefault()
                                 };

                var usersWithAllDetails = await usersQuery.ToListAsync(cancellationToken);

                if (!usersWithAllDetails.Any())
                {
                    var noUsersMessage = statusFilter.HasValue
                        ? $"No non-parent users found for this school with status: {statusFilter.Value}"
                        : "No non-parent users found for this school";

                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = noUsersMessage,
                        Data = new List<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                // Map directly to response DTOs without creating intermediate ApplicationUser objects
                var response = usersWithAllDetails.Select(ud => new UserResponse
                {
                    Id = Guid.TryParse(ud.UserId, out var parsedId) ? parsedId : Guid.Empty,
                    FirstName = ud.FirstName,
                    MiddleName = ud.MiddleName,
                    LastName = ud.LastName,
                    Email = ud.Email,
                    EmployeeId = ud.StaffId?.ToString(),
                    PhoneNumber = ud.PhoneNumber ?? ud.PhoneNumber,
                    DepartmentId = ud.DepartmentId,
                    DepartmentName = ud.DepartmentName,
                    DesignationId = ud.DesignationId,
                    DesignationName = ud.DesignationName,
                    AlternatePhoneNumber = ud.AlternatePhoneNumber,
                    Address = ud.Address,
                    // City = ud.City,
                    // State = ud.State,
                    // PinCode = ud.PinCode,
                    ProfileImageName = !string.IsNullOrEmpty(ud.ProfileImageName)
                        ? $"/Uploads/profile/{ud.ProfileImageName}"
                        : ud.ProfileImageName,
                    BloodGroup = ud.BloodGroup,
                    // PersonalEmail = ud.PersonalEmail,
                    PermanentAddress = ud.PermanentAddress,
                    HouseType = ud.HouseType,
                    StayingAtCurrentResidenceSince = ud.StayingAtCurrentResidenceSince?.ToDateTime(TimeOnly.MinValue),
                    LivingInCurrentCitySince = ud.LivingInCurrentCitySince?.ToDateTime(TimeOnly.MinValue),
                    MaritalStatus = ud.MaritalStatus,
                    Gender = ud.Gender?.ToString(),
                    DOB = ud.DOB?.ToDateTime(TimeOnly.MinValue),
                    DateOfJoin = ud.DateOfJoin?.ToDateTime(TimeOnly.MinValue),
                    SchoolId = ud.SchoolId,
                    Status = ud.Status,
                    Roles = ud.Roles,
                    // WorkLocationId = ud.WorkLocationId,
                    WorkLocation = ud.WorkLocation,
                    EmployeeType = ud.EmployeeType,
                    CompanyType = ud.CompanyType,
                    ProbationPeriod = ud.ProbationPeriod,
                    JobTitle = ud.JobTitle,

                    Manager = ud.ManagerInfo?.ManagerName,
                    ManagerId = ud.ManagerInfo?.ManagerId
                }).ToList();

                // Cache the results for 5 minutes to improve subsequent calls
                // var cacheOptions = new MemoryCacheEntryOptions
                // {
                //     AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                //     SlidingExpiration = TimeSpan.FromMinutes(2),
                //     Priority = CacheItemPriority.Normal
                // };
                // _memoryCache.Set(cacheKey, response, cacheOptions);

                stopwatch.Stop();
                _logger.LogInformation("Successfully retrieved {Count} non-parent users for SchoolId: {SchoolId} in {ElapsedMs}ms",
                    response.Count, schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = true,
                    Message = statusFilter.HasValue
                        ? $"Retrieved {response.Count} non-parent users with status '{statusFilter.Value}' successfully"
                        : $"Retrieved {response.Count} non-parent users with department and designation information successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to fetch non-parent users after {ElapsedMs}ms - SchoolId: {SchoolId}, ErrorType: {ErrorType}",
                    stopwatch.ElapsedMilliseconds, schoolId, ex.GetType().Name);
                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching all non-parent users",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("GetAllUsersAsync completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        /// <summary>
        /// Retrieves users with pagination support for better performance with large datasets.
        /// Optimized for external API calls with comprehensive data and internal API calls with minimal data.
        /// </summary>
        /// <param name="pageNumber">Page number (1-based)</param>
        /// <param name="pageSize">Number of users per page (max 100)</param>
        /// <param name="includeRoles">Whether to include role information (for external APIs)</param>
        /// <param name="searchTerm">Optional search term for filtering by name or email</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing paginated users with metadata</returns>
        public async Task<ApiResult<object>> GetUsersPagedAsync(int pageNumber = 1, int pageSize = 20, bool includeRoles = true, string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving paginated users - Page: {PageNumber}, Size: {PageSize}, IncludeRoles: {IncludeRoles}, SearchTerm: {SearchTerm}",
                pageNumber, pageSize, includeRoles, searchTerm ?? "None");

            try
            {
                // Validate pagination parameters
                pageNumber = Math.Max(1, pageNumber);
                pageSize = Math.Min(100, Math.Max(1, pageSize)); // Limit max page size

                var query = _context.Users.AsNoTracking().Where(u => !u.IsDeleted);

                // Apply search filter if provided
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var term = searchTerm.Trim().ToLower();
                    query = query.Where(u =>
                        (u.FirstName != null && u.FirstName.ToLower().Contains(term)) ||
                        (u.LastName != null && u.LastName.ToLower().Contains(term)) ||
                        (u.Email != null && u.Email.ToLower().Contains(term)));
                }

                // Get total count for pagination
                var countStopwatch = System.Diagnostics.Stopwatch.StartNew();
                var totalCount = await query.CountAsync(cancellationToken);
                countStopwatch.Stop();
                _logger.LogDebug("Count query completed in {CountTime}ms, total users: {TotalCount}",
                    countStopwatch.ElapsedMilliseconds, totalCount);

                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                // Get paginated users
                var queryStopwatch = System.Diagnostics.Stopwatch.StartNew();
                var users = await query
                    .Where(u => !u.IsDeleted)
                    .OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);
                queryStopwatch.Stop();
                _logger.LogDebug("User query completed in {QueryTime}ms, retrieved {UserCount} users",
                    queryStopwatch.ElapsedMilliseconds, users.Count);

                IEnumerable<UserResponse> response;

                if (includeRoles && users.Any())
                {
                    // Bulk load roles for all users in a single query
                    var userIds = users.Select(u => u.Id).ToList();
                    var userRoles = await (from userRole in _context.UserRoles
                                           join role in _context.Roles on userRole.RoleId equals role.Id
                                           where userIds.Contains(userRole.UserId)
                                           select new { userRole.UserId, role.Name })
                                         .ToListAsync(cancellationToken);

                    var rolesByUser = userRoles.GroupBy(ur => ur.UserId)
                                              .ToDictionary(g => g.Key, g => g.Select(ur => ur.Name).ToList());

                    response = users.Select(user => MapToResponse(user, rolesByUser.GetValueOrDefault(user.Id, new List<string>())));
                }
                else
                {
                    // Lightweight response without roles for internal APIs
                    response = users.Select(user => MapToResponse(user, Array.Empty<string>()));
                }

                var result = new
                {
                    Data = response,
                    Pagination = new
                    {
                        CurrentPage = pageNumber,
                        PageSize = pageSize,
                        TotalCount = totalCount,
                        TotalPages = totalPages,
                        HasNextPage = pageNumber < totalPages,
                        HasPreviousPage = pageNumber > 1
                    }
                };

                return new ApiResult<object>
                {
                    Success = true,
                    Message = $"Retrieved {users.Count} users (page {pageNumber} of {totalPages})",
                    Data = result,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching paged users");
                return new ApiResult<object>
                {
                    Success = false,
                    Message = "Error fetching paged users",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// 
        /// Retrieves a specific user by their unique identifier with optimized single-query approach.
        /// Uses bulk loading for roles and selective field projection for better performance.
        /// </summary>
        /// <param name="userId">Unique identifier of the user to retrieve</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing UserResponse with user details and roles, or error if not found</returns>
        public async Task<ApiResult<UserResponse>?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogDebug("Retrieving user by ID: {UserId}", userId);

            try
            {
                var idStr = userId.ToString();

                // Check if user is in cache
                // var cacheKey = $"User_{idStr}";
                // if (_memoryCache.TryGetValue(cacheKey, out UserResponse? cachedUser) && cachedUser != null)
                // {
                //     return new ApiResult<UserResponse>
                //     {
                //         Success = true,
                //         Message = "User retrieved successfully from cache",
                //         Data = cachedUser,
                //         StatusCode = "200"
                //     };
                // }

                // Single query to get user with roles and manager information
                var userWithRoles = await (from user in _context.Users.AsNoTracking()
                                           where user.Id == idStr && !user.IsDeleted
                                           select new
                                           {
                                               User = user,
                                               Roles = (from userRole in _context.UserRoles
                                                        join role in _context.Roles on userRole.RoleId equals role.Id
                                                        where userRole.UserId == user.Id
                                                        select role.Name).ToList(),
                                               DepartmentId = user.DepartmentId,
                                               DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                                               DesignationId = user.DesignationId,
                                               DesignationName = user.Designation != null ? user.Designation.Name : null,
                                               // First check ReportingManagers, if not found check DirectReports
                                               Manager = (from rm in _context.ReportingManagers
                                                          join m in _context.Users on rm.ManagerId.ToString() equals m.Id
                                                          where rm.EmployeeId.ToString() == user.Id
                                                          select new { m.Id, m.FirstName, MiddleName = (string?)null, m.LastName }).FirstOrDefault()
                                                          ??
                                                          // If no ReportingManager found, check DirectReports table
                                                          (from dr in _context.DirectReports
                                                           join m in _context.Users on dr.AdminId.ToString() equals m.Id
                                                           where dr.UserId.ToString() == user.Id && dr.AdminId != null
                                                           select new { m.Id, m.FirstName, m.MiddleName, m.LastName }).FirstOrDefault()
                                           }).FirstOrDefaultAsync(cancellationToken);

                if (userWithRoles?.User == null)
                {
                    return new ApiResult<UserResponse>
                    {
                        Success = false,
                        Message = "User not found",
                        StatusCode = "404"
                    };
                }

                var managerName = userWithRoles.Manager != null ? $"{userWithRoles.Manager.FirstName} {userWithRoles.Manager.MiddleName} {userWithRoles.Manager.LastName}".Trim() : null;
                var userResponse = MapToResponseWithDepartmentDesignation(
                    userWithRoles.User,
                    userWithRoles.Roles,
                    userWithRoles.DepartmentId,
                    userWithRoles.DepartmentName,
                    userWithRoles.DesignationId,
                    userWithRoles.DesignationName,
                    userWithRoles.Manager != null ? userWithRoles.Manager.Id : null,
                    managerName
                );

                // Add user to cache
                // _memoryCache.Set(cacheKey, userResponse, TimeSpan.FromMinutes(10));

                return new ApiResult<UserResponse>
                {
                    Success = true,
                    Message = "User retrieved successfully",
                    Data = userResponse,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user {UserId}", userId);
                return new ApiResult<UserResponse>
                {
                    Success = false,
                    Message = "Error fetching user",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Lightweight version for internal API calls - retrieves user without roles for faster performance.
        /// Optimized for scenarios where role information is not needed.
        /// </summary>
        /// <param name="userId">Unique identifier of the user to retrieve</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing basic user information without roles</returns>
        public async Task<ApiResult<UserResponse>?> GetUserByIdLightweightAsync(Guid userId, CancellationToken cancellationToken)
        {
            try
            {
                var idStr = userId.ToString();

                var user = await _context.Users.AsNoTracking()
                    .Where(u => u.Id == idStr && !u.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                {
                    return new ApiResult<UserResponse>
                    {
                        Success = false,
                        Message = "User not found",
                        StatusCode = "404"
                    };
                }

                var userResponse = MapToResponse(user, Array.Empty<string>());
                return new ApiResult<UserResponse>
                {
                    Success = true,
                    Message = "User retrieved successfully",
                    Data = userResponse,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user {UserId}", userId);
                return new ApiResult<UserResponse>
                {
                    Success = false,
                    Message = "Error fetching user",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Retrieves multiple users by their IDs in a single optimized query.
        /// Useful for bulk operations and reduces database round trips.
        /// </summary>
        /// <param name="userIds">Collection of user IDs to retrieve</param>
        /// <param name="includeRoles">Whether to include role information</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing collection of users matching the provided IDs</returns>
        public async Task<ApiResult<IEnumerable<UserResponse>>> GetUsersByIdsAsync(IEnumerable<Guid> userIds, bool includeRoles = true, CancellationToken cancellationToken = default)
        {
            try
            {
                var idStrings = userIds.Select(id => id.ToString()).ToList();

                if (!idStrings.Any())
                {
                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = "No user IDs provided",
                        Data = Array.Empty<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                if (includeRoles)
                {
                    var usersWithRoles = await (from user in _context.Users.AsNoTracking()
                                                where idStrings.Contains(user.Id) && !user.IsDeleted
                                                select new
                                                {
                                                    User = user,
                                                    Roles = (from userRole in _context.UserRoles
                                                             join role in _context.Roles on userRole.RoleId equals role.Id
                                                             where userRole.UserId == user.Id
                                                             select role.Name).ToList()
                                                }).ToListAsync(cancellationToken);

                    var response = usersWithRoles.Select(ur => MapToResponse(ur.User, ur.Roles)).ToList();

                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = $"Retrieved {response.Count} users successfully",
                        Data = response,
                        StatusCode = "200"
                    };
                }
                else
                {
                    var users = await _context.Users.AsNoTracking()
                        .Where(u => idStrings.Contains(u.Id) && !u.IsDeleted)
                        .ToListAsync(cancellationToken);

                    var response = users.Select(user => MapToResponse(user, Array.Empty<string>())).ToList();

                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = $"Retrieved {response.Count} users successfully",
                        Data = response,
                        StatusCode = "200"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users by IDs");
                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching users by IDs",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Retrieves all inactive users for a specific school with their assigned roles.
        /// Filters users by inactive status and excludes deleted users. Uses optimized bulk loading
        /// to minimize database round trips and includes role information for each user.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school to retrieve inactive users for</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing collection of inactive users with their role assignments, or empty collection if none found</returns>
        public async Task<ApiResult<IEnumerable<UserResponse>>> GetInactiveUsersAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Retrieving all INACTIVE users for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Fetch users and roles in a single query to minimize database round trips
                var usersWithRoles = await _context.Users
                    .Where(u => u.SchoolId == schoolId &&
                        u.Status == UserStatus.Inactive &&
                        !u.IsDeleted) // Only inactive and not deleted users
                    .Select(user => new
                    {
                        User = new
                        {
                            user.Id,
                            user.FirstName,
                            user.MiddleName,
                            user.LastName,
                            user.Status,
                            user.DateOfJoin,
                            user.StaffId,
                            user.Email,
                            user.DepartmentId,
                            user.DesignationId
                        },
                        DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                        DesignationName = user.Designation != null ? user.Designation.Name : null,
                        Roles = _context.UserRoles
                        .Where(userRole => userRole.UserId == user.Id)
                        .Join(_context.Roles,
                          userRole => userRole.RoleId,
                          role => role.Id,
                          (userRole, role) => role.Name)
                        .Where(roleName => roleName != null)
                        .Select(roleName => roleName!)
                        .ToList(),
                        ManagerInfo = (
                            (from rm in _context.ReportingManagers
                             join m in _context.Users on rm.ManagerId.ToString() equals m.Id
                             where rm.EmployeeId.ToString() == user.Id
                             select new { ManagerId = m.Id, ManagerName = (m.FirstName + " " + m.MiddleName + " " + m.LastName).Trim() }).FirstOrDefault()
                        )
                        ??
                        (
                            (from dr in _context.DirectReports
                             join m in _context.Users on dr.AdminId.ToString() equals m.Id
                             where dr.UserId.ToString() == user.Id && dr.AdminId != null
                             select new { ManagerId = m.Id, ManagerName = (m.FirstName + " " + m.MiddleName + " " + m.LastName).Trim() }).FirstOrDefault()
                        )
                    })
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                if (!usersWithRoles.Any())
                {
                    _logger.LogInformation("No inactive users found for SchoolId: {SchoolId}", schoolId);
                    return new ApiResult<IEnumerable<UserResponse>>
                    {
                        Success = true,
                        Message = "No data found",
                        Data = new List<UserResponse>(),
                        StatusCode = "200"
                    };
                }

                // Map results to response DTOs with all requested fields
                var response = usersWithRoles.Select(ur => new UserResponse
                {
                    Id = Guid.TryParse(ur.User.Id, out var parsedId) ? parsedId : Guid.Empty,
                    FirstName = ur.User.FirstName,
                    MiddleName = ur.User.MiddleName,
                    LastName = ur.User.LastName,
                    Email = ur.User.Email,
                    EmployeeId = ur.User.StaffId?.ToString(),
                    Status = ur.User.Status,
                    DateOfJoin = ur.User.DateOfJoin?.ToDateTime(TimeOnly.MinValue),
                    DepartmentId = ur.User.DepartmentId,
                    DepartmentName = ur.DepartmentName,
                    DesignationId = ur.User.DesignationId,
                    DesignationName = ur.DesignationName,
                    ManagerId = ur.ManagerInfo?.ManagerId,
                    Manager = ur.ManagerInfo?.ManagerName,
                    Roles = ur.Roles
                }).ToList();

                stopwatch.Stop();
                _logger.LogInformation("Successfully retrieved {Count} inactive users for SchoolId: {SchoolId} in {ElapsedMs}ms",
                    response.Count, schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {response.Count} inactive users successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to fetch inactive users after {ElapsedMs}ms - SchoolId: {SchoolId}, ErrorType: {ErrorType}",
                    stopwatch.ElapsedMilliseconds, schoolId, ex.GetType().Name);
                return new ApiResult<IEnumerable<UserResponse>>
                {
                    Success = false,
                    Message = "Error fetching inactive users",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("GetInactiveUsersAsync completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }



        /// <summary>
        /// Retrieves all teaching staff with 'teacher_academic_admin' role for a specific school.
        /// Optimized method that fetches users with their class assignments, subject assignments, and comprehensive details.
        /// Uses bulk loading and optimized queries to minimize database round trips.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school to retrieve teaching staff for</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing TeachingStaffListResponseDto with comprehensive teaching staff information</returns>
        public async Task<ApiResult<TeachingStaffListResponseDto>> ListTeachingStaffAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Starting optimized retrieval of teaching staff for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Single optimized query to get all required data in one database roundtrip
                var teachingStaffData = await (
                    from userRole in _context.UserRoles
                    join role in _context.Roles on userRole.RoleId equals role.Id
                    join user in _context.Users on userRole.UserId equals user.Id
                    where role.NormalizedName == "TEACHER_ACADEMIC_ADMIN"
                          && user.SchoolId == schoolId
                          && !user.IsDeleted
                          && user.Status == UserStatus.Active
                    select new
                    {
                        // User basic info
                        UserId = user.Id,
                        FirstName = user.FirstName,
                        MiddleName = user.MiddleName,
                        LastName = user.LastName,
                        Email = user.Email,
                        EmployeeId = user.StaffId,
                        Mobile = user.Mobile,
                        PhoneNumber = user.PhoneNumber,
                        DateOfJoin = user.DateOfJoin,
                        CreatedDate = user.CreatedDate,
                        Status = user.Status,
                        StaffId = user.StaffId,
                        ProfileImageName = user.ProfileImageName,
                        DepartmentName = user.Department != null ? user.Department.DepartmentName : null,
                        DesignationName = user.Designation != null ? user.Designation.Name : null,
                        JobType = user.EmployeeType
                    }
                ).AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);

                if (!teachingStaffData.Any())
                {
                    _logger.LogInformation("No teaching staff found for SchoolId: {SchoolId}", schoolId);
                    return new ApiResult<TeachingStaffListResponseDto>
                    {
                        Success = true,
                        Message = "No teaching staff found",
                        Data = new TeachingStaffListResponseDto
                        {
                            TotalCount = 0,
                            TeachingStaff = new List<TeachingStaffResponseDto>(),
                            Success = true,
                            Message = "No teaching staff found"
                        },
                        StatusCode = "200"
                    };
                }

                var userIds = teachingStaffData.Select(ts => ts.UserId).ToList();

                // Get class allocations from TeacherAllocation table
                var classAllocations = await (
                    from ta in _context.TeacherAllocations
                    join c in _context.Classes on ta.ClassId equals c.ClassId
                    join d in _context.Divisions on ta.DivisionId equals d.DivisionId
                    join stage in _context.AcademicsStage on ta.AcademicStageId equals stage.Id into stageGroup
                    from stage in stageGroup.DefaultIfEmpty()
                    where userIds.Contains(ta.TeacherId)
                    select new
                    {
                        TeacherId = ta.TeacherId,
                        ClassId = c.ClassId,
                        ClassName = c.Name,
                        DivisionId = d.DivisionId,
                        DivisionName = d.Name,
                        AcademicStageId = stage != null ? stage.Id : 0,
                        AcademicStageName = stage != null ? stage.levelName : ""
                    }
                ).AsNoTracking().ToListAsync(cancellationToken);

                // Get subject assignments from TeacherSubject table
                var subjectAssignments = await (
                    from ts in _context.TeacherSubjects
                    join s in _context.Subject on ts.subjectId equals s.SubjectId
                    join stage in _context.AcademicsStage on ts.AcademicStageId equals stage.Id into stageGroup
                    from stage in stageGroup.DefaultIfEmpty()
                    where userIds.Contains(ts.TeacherId)
                    select new
                    {
                        TeacherId = ts.TeacherId,
                        SubjectId = s.SubjectId,
                        SubjectName = s.Name,
                        AcademicStageId = stage != null ? stage.Id : 0,
                        AcademicStageName = stage != null ? stage.levelName : ""
                    }
                ).AsNoTracking().ToListAsync(cancellationToken);

                // Get class teacher assignments from AssignTeacher table
                var classTeacherAssignments = await (
                    from at in _context.Assignteachers
                    join c in _context.Classes on at.class_id equals c.ClassId
                    join d in _context.Divisions on at.div_id equals d.DivisionId
                    join stage in _context.AcademicsStage on at.AcademicStageId equals stage.Id into stageGroup
                    from stage in stageGroup.DefaultIfEmpty()
                    where userIds.Contains(at.teacher_id)
                    select new
                    {
                        TeacherId = at.teacher_id,
                        ClassId = c.ClassId,
                        ClassName = c.Name,
                        DivisionId = d.DivisionId,
                        DivisionName = d.Name,
                        AcademicStageId = stage != null ? stage.Id : 0,
                        AcademicStageName = stage != null ? stage.levelName : ""
                    }
                ).AsNoTracking().ToListAsync(cancellationToken);

                // Group data by teacher for efficient lookup
                var classAllocationsByTeacher = classAllocations.GroupBy(ca => ca.TeacherId)
                    .ToDictionary(g => g.Key, g => g.ToList());
                var subjectsByTeacher = subjectAssignments.GroupBy(sa => sa.TeacherId)
                    .ToDictionary(g => g.Key, g => g.ToList());
                var classTeacherByTeacher = classTeacherAssignments.GroupBy(cta => cta.TeacherId)
                    .ToDictionary(g => g.Key, g => g.FirstOrDefault()); // First class teacher assignment

                // Map to response DTOs with optimized processing
                var responseList = teachingStaffData.Select((ts, index) =>
                {
                    // Build full name efficiently
                    var fullName = string.Join(" ", new[] { ts.FirstName, ts.MiddleName, ts.LastName }
                        .Where(part => !string.IsNullOrWhiteSpace(part)));

                    // Get class allocations
                    var assignedClasses = classAllocationsByTeacher.TryGetValue(ts.UserId, out var allocations)
                        ? allocations.Select(ca => new AssignedClassInfo
                        {
                            ClassId = ca.ClassId,
                            ClassName = ca.ClassName,
                            DivisionId = ca.DivisionId,
                            DivisionName = ca.DivisionName
                        }).ToList()
                        : new List<AssignedClassInfo>();

                    // Get subject assignments
                    var subjectsHandling = subjectsByTeacher.TryGetValue(ts.UserId, out var subjects)
                        ? subjects.Select(sa => new SubjectHandlingInfo
                        {
                            AcademicStageId = sa.AcademicStageId,
                            AcademicStageName = sa.AcademicStageName,
                            SubjectId = sa.SubjectId,
                            SubjectName = sa.SubjectName
                        }).ToList()
                        : new List<SubjectHandlingInfo>();

                    // Get class teacher info
                    var classTeacherInfo = classTeacherByTeacher.TryGetValue(ts.UserId, out var classTeacher)
                        ? classTeacher : null;

                    // Get academic stage info (prioritize from class teacher assignment, fallback to allocations)
                    var academicStageId = classTeacherInfo?.AcademicStageId ??
                                         (allocations?.Count > 0 ? allocations[0].AcademicStageId : 0);
                    var academicStageName = classTeacherInfo?.AcademicStageName ??
                                           (allocations?.Count > 0 ? allocations[0].AcademicStageName : "");

                    // Safe conversion of JobType enum with null handling
                    var jobTypeString = ts.JobType.HasValue && Enum.IsDefined(typeof(JobType), ts.JobType.Value)
                        ? ((JobType)ts.JobType.Value).ToString()
                        : "Unknown";

                    return new TeachingStaffResponseDto
                    {
                        TeacherId = ts.UserId,
                        AcademicStageId = academicStageId,
                        AcademicStage = academicStageName,
                        Name = fullName,
                        EmployeeId = ts.StaffId?.ToString() ?? string.Empty,
                        DateOfJoining = ts.DateOfJoin?.ToDateTime(TimeOnly.MinValue),
                        CreatedDate = ts.CreatedDate,
                        ClassTeacherClassId = classTeacherInfo?.ClassId ?? 0,
                        ClassTeacherClassName = classTeacherInfo?.ClassName ?? string.Empty,
                        ClassTeacherDivisionId = classTeacherInfo?.DivisionId ?? 0,
                        ClassTeacherDivisionName = classTeacherInfo?.DivisionName ?? string.Empty,
                        AssignedClassesCount = assignedClasses.Count,
                        AssignedClasses = assignedClasses,
                        SubjectsHandlingCount = subjectsHandling.Count,
                        SubjectsHandling = subjectsHandling,
                        MobileNumber = ts.Mobile ?? ts.PhoneNumber ?? string.Empty,
                        Email = ts.Email ?? string.Empty,
                        Status = ts.Status.ToString(),
                        Department = ts.DepartmentName ?? string.Empty,
                        Designation = ts.DesignationName ?? string.Empty,
                        JobType = jobTypeString,
                        ProfileImage = !string.IsNullOrEmpty(ts.ProfileImageName)
                            ? $"/Uploads/profile/{ts.ProfileImageName}"
                            : null
                    };
                }).ToList();

                stopwatch.Stop();
                _logger.LogInformation("Successfully retrieved {Count} teaching staff members for SchoolId: {SchoolId} in {ElapsedMs}ms",
                    responseList.Count, schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<TeachingStaffListResponseDto>
                {
                    Success = true,
                    Message = $"Retrieved {responseList.Count} teaching staff members successfully",
                    Data = new TeachingStaffListResponseDto
                    {
                        TotalCount = responseList.Count,
                        TeachingStaff = responseList,
                        Success = true,
                        Message = $"Retrieved {responseList.Count} teaching staff members"
                    },
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error retrieving teaching staff for SchoolId: {SchoolId} after {ElapsedMs}ms", schoolId, stopwatch.ElapsedMilliseconds);
                return new ApiResult<TeachingStaffListResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving teaching staff",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                }
            }
        }

        /// <summary>
        /// Retrieves all non-teaching staff (excluding 'teacher_academic_admin' and 'parent' roles) for a specific school.
        /// OPTIMIZED: Single-query approach with comprehensive joins to achieve <50ms response time.
        /// Uses efficient NOT EXISTS pattern, pre-computed string concatenations, and consolidated role fetching.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school to retrieve non-teaching staff for</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing NonTeachingStaffListResponseDto with comprehensive non-teaching staff information</returns>
        public async Task<ApiResult<NonTeachingStaffListResponseDto>> ListNonTeachingStaffAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Starting OPTIMIZED retrieval of non-teaching staff for SchoolId: {SchoolId}", schoolId);

            try
            {
                // Check cache first for frequently accessed school data
                // var cacheKey = $"NonTeachingStaff_School_{schoolId}";
                // if (_memoryCache.TryGetValue(cacheKey, out List<NonTeachingStaffResponseDto>? cachedResult))
                // {
                //     stopwatch.Stop();
                //     _logger.LogInformation("Cache HIT: Retrieved {Count} non-teaching staff from cache for SchoolId: {SchoolId} in {ElapsedMs}ms",
                //         cachedResult?.Count ?? 0, schoolId, stopwatch.ElapsedMilliseconds);

                //     return new ApiResult<NonTeachingStaffListResponseDto>
                //     {
                //         Success = true,
                //         Message = $"Retrieved {cachedResult?.Count ?? 0} non-teaching staff members successfully (cached)",
                //         Data = new NonTeachingStaffListResponseDto
                //         {
                //             NonTeachingStaff = cachedResult ?? new List<NonTeachingStaffResponseDto>(),
                //             Success = true,
                //             Message = $"Retrieved {cachedResult?.Count ?? 0} non-teaching staff members (cached)"
                //         },
                //         StatusCode = "200"
                //     };
                // }

                // OPTIMIZED: Single complex query with comprehensive joins and role aggregation
                var nonTeachingStaffQuery = from user in _context.Users
                                            join dept in _context.Departments on user.DepartmentId equals dept.Id into deptGroup
                                            from department in deptGroup.DefaultIfEmpty()
                                            join desig in _context.Designations on user.DesignationId equals desig.DesignationId into desigGroup
                                            from designation in desigGroup.DefaultIfEmpty()
                                            where user.SchoolId == schoolId
                                                  && !user.IsDeleted
                                                  && user.Status == UserStatus.Active
                                                  // OPTIMIZED: Use NOT EXISTS instead of IN clause with exclusion list
                                                  && !_context.UserRoles
                                                      .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.NormalizedName })
                                                      .Where(x => x.UserId == user.Id &&
                                                                 (x.NormalizedName == "TEACHER_ACADEMIC_ADMIN" || x.NormalizedName == "PARENT"))
                                                      .Any()
                                            select new
                                            {
                                                UserId = user.Id,
                                                FirstName = user.FirstName ?? "",
                                                MiddleName = user.MiddleName ?? "",
                                                LastName = user.LastName ?? "",
                                                user.Email,
                                                Mobile = user.Mobile ?? "",
                                                PhoneNumber = user.PhoneNumber ?? "",
                                                user.DateOfJoin,
                                                user.DOB,
                                                user.Status,
                                                user.StaffId,
                                                user.ProfileImageName,
                                                DepartmentName = department != null ? department.DepartmentName : "Not Assigned",
                                                DesignationName = designation != null ? designation.Name : "Not Assigned",
                                                user.WorkLocation,
                                                user.EmployeeType,
                                                user.CompanyType,
                                                user.CreatedDate
                                            };

                var nonTeachingStaffData = await nonTeachingStaffQuery
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync(cancellationToken);

                if (!nonTeachingStaffData.Any())
                {
                    stopwatch.Stop();
                    _logger.LogInformation("No non-teaching staff found for SchoolId: {SchoolId} in {ElapsedMs}ms",
                        schoolId, stopwatch.ElapsedMilliseconds);

                    return new ApiResult<NonTeachingStaffListResponseDto>
                    {
                        Success = true,
                        Message = "No non-teaching staff found",
                        Data = new NonTeachingStaffListResponseDto
                        {
                            NonTeachingStaff = new List<NonTeachingStaffResponseDto>(),
                            Success = true,
                            Message = "No non-teaching staff found"
                        },
                        StatusCode = "200"
                    };
                }

                // OPTIMIZED: Get all roles for these users in a single efficient query
                var userIds = nonTeachingStaffData.Select(x => x.UserId).ToList();
                var userRolesData = await (from userRole in _context.UserRoles
                                           join role in _context.Roles on userRole.RoleId equals role.Id
                                           where userIds.Contains(userRole.UserId)
                                           select new { userRole.UserId, role.Name })
                                         .AsNoTracking()
                                         .ToListAsync(cancellationToken);

                // Create efficient lookup dictionary
                var rolesByUser = userRolesData
                    .Where(ur => !string.IsNullOrEmpty(ur.Name))
                    .GroupBy(ur => ur.UserId)
                    .ToDictionary(g => g.Key, g => g.Select(ur => ur.Name!).ToList());

                // OPTIMIZED: Direct mapping with pre-computed values
                var responseList = nonTeachingStaffData.Select((nts, index) =>
                {
                    var userRolesList = rolesByUser.GetValueOrDefault(nts.UserId, new List<string>());
                    var primaryRole = userRolesList.FirstOrDefault() ?? "Staff";

                    // Pre-compute full name efficiently
                    var nameParts = new[] { nts.FirstName, nts.MiddleName, nts.LastName }
                        .Where(part => !string.IsNullOrWhiteSpace(part));
                    var fullName = string.Join(" ", nameParts);

                    return new NonTeachingStaffResponseDto
                    {
                        StaffId = nts.UserId,
                        SlNo = index + 1,
                        Name = fullName,
                        DateOfJoining = nts.DateOfJoin?.ToDateTime(TimeOnly.MinValue),
                        DateOfBirth = nts.DOB?.ToDateTime(TimeOnly.MinValue),
                        Department = nts.DepartmentName,
                        Designation = nts.DesignationName,
                        MobileNumber = !string.IsNullOrEmpty(nts.Mobile) ? nts.Mobile : nts.PhoneNumber,
                        Email = nts.Email ?? string.Empty,
                        EmployeeId = nts.StaffId?.ToString(),
                        Status = nts.Status.ToString(),
                        WorkLocation = nts.WorkLocation,
                        JobType = nts.EmployeeType.HasValue
    ? Enum.GetName(typeof(JobType), nts.EmployeeType) ?? string.Empty
    : string.Empty,

                        CompanyType = nts.CompanyType,
                        ProfileImage = !string.IsNullOrEmpty(nts.ProfileImageName)
                            ? $"/Uploads/profile/{nts.ProfileImageName}"
                            : null,
                        Role = primaryRole,
                        Roles = userRolesList,
                        CreatedDate = nts.CreatedDate
                    };
                }).ToList();

                // Cache the results for 3 minutes to improve subsequent calls
                // _memoryCache.Set(cacheKey, responseList, TimeSpan.FromMinutes(3));

                stopwatch.Stop();
                _logger.LogInformation("OPTIMIZED: Successfully retrieved {Count} non-teaching staff for SchoolId: {SchoolId} in {ElapsedMs}ms",
                    responseList.Count, schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<NonTeachingStaffListResponseDto>
                {
                    Success = true,
                    Message = $"Retrieved {responseList.Count} non-teaching staff members successfully",
                    Data = new NonTeachingStaffListResponseDto
                    {
                        NonTeachingStaff = responseList,
                        Success = true,
                        Message = $"Retrieved {responseList.Count} non-teaching staff members"
                    },
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "OPTIMIZED query failed after {ElapsedMs}ms - SchoolId: {SchoolId}, ErrorType: {ErrorType}",
                    stopwatch.ElapsedMilliseconds, schoolId, ex.GetType().Name);

                return new ApiResult<NonTeachingStaffListResponseDto>
                {
                    Success = false,
                    Message = "Error retrieving non-teaching staff",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                    _logger.LogDebug("ListNonTeachingStaffAsync OPTIMIZED completed in {ElapsedMs}ms for SchoolId: {SchoolId}",
                        stopwatch.ElapsedMilliseconds, schoolId);
                }
            }
        }

        /// <summary>
        /// Only Update Employee Stauts
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userStatus"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="adminId"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> UserStatusUpdateAsync(string userId, UserStatusDto userStatus, CancellationToken cancellationToken, string? adminId = null)
        {

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResult<string> { Success = false, Message = "User not found", StatusCode = "404" };

            user.Status = userStatus.Status;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return new ApiResult<string> { Success = false, Message = "Error updating user status", StatusCode = "500", Errors = result.Errors.Select(e => e.Description).ToArray() };
            }

            return new ApiResult<string> { Success = true, Message = "User status updated successfully", StatusCode = "200" };
        }


        /// <summary>
        /// Imports users from Excel file with full validation, user creation, and welcome email sending.
        /// Processes users synchronously with detailed error reporting and ensures data integrity.
        /// All validation errors are returned to the client for immediate feedback.
        /// </summary>
        /// <param name="file">Excel file containing user data</param>
        /// <param name="schoolId">School ID for the users</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>ApiResult with import summary including success/failure counts and detailed errors</returns>
        public async Task<ApiResult<string>> ImportUsersAsync(IFormFile file, int schoolId, CancellationToken cancellationToken)
        {
            var correlationId = Guid.NewGuid().ToString("N")[..8];
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            _logger.LogInformation("[{CorrelationId}] Starting bulk user import - SchoolId: {SchoolId}, FileName: {FileName}",
                correlationId, schoolId, file?.FileName);

            try
            {
                // Input validation
                if (file == null || file.Length == 0)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "File is required",
                        StatusCode = "400"
                    };
                }

                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (extension != ".xlsx" && extension != ".xls")
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Only Excel files (.xlsx, .xls) are allowed",
                        StatusCode = "400"
                    };
                }

                const int maxFileSize = 10 * 1024 * 1024; // 10MB
                if (file.Length > maxFileSize)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "File size cannot exceed 10MB",
                        StatusCode = "400"
                    };
                }

                // Validate school exists
                var school = await _context.Schools
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);

                if (school == null)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "School not found",
                        StatusCode = "404"
                    };
                }

                // Set EPPlus license context
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                // Parse Excel file
                var (users, parseErrors) = await ParseUsersFromFileAsync(file, correlationId, cancellationToken);

                if (parseErrors.Any())
                {
                    _logger.LogWarning("[{CorrelationId}] File parsing failed - {ErrorCount} errors", correlationId, parseErrors.Count);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "File parsing failed. Please check the errors below.",
                        Errors = parseErrors.ToArray(),
                        StatusCode = "400"
                    };
                }

                if (!users.Any())
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "No valid user data found in the Excel file",
                        StatusCode = "400"
                    };
                }

                _logger.LogInformation("[{CorrelationId}] Parsed {Count} users from Excel", correlationId, users.Count);

                // Pre-fetch lookup data for validation
                var lookupData = await PreFetchLookupDataOptimizedAsync(schoolId, users, correlationId, _context, cancellationToken);

                // Validate users
                var (validUsers, validationErrors) = await ValidateUsersInBatchAsync(
                    users, schoolId, lookupData, correlationId, _context, cancellationToken);

                if (validationErrors.Any())
                {
                    _logger.LogWarning("[{CorrelationId}] Validation failed - {ValidCount}/{TotalCount} users valid, {ErrorCount} errors",
                        correlationId, validUsers.Count, users.Count, validationErrors.Count);
                }

                if (!validUsers.Any())
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "No valid users found after validation. Please fix the errors below.",
                        Errors = validationErrors.ToArray(),
                        StatusCode = "400"
                    };
                }

                // Process users in batches with transactions
                var importResult = await ImportUsersInBatchesOptimizedAsync(
                    validUsers, school, lookupData, correlationId, _context, _userManager, _welcomemail, _entityConfigurationRepository, cancellationToken);

                stopwatch.Stop();

                // Prepare result summary
                var totalProcessed = validUsers.Count;
                var totalParsed = users.Count;
                var successCount = importResult.SuccessCount;
                var failedCount = importResult.FailedCount;
                var emailsSent = importResult.EmailsSent;
                var validationErrorCount = validationErrors.Count;

                var resultMessage = new System.Text.StringBuilder();
                resultMessage.AppendLine($"Import completed in {stopwatch.ElapsedMilliseconds}ms:");
                resultMessage.AppendLine($"• Total records found: {totalParsed}");
                resultMessage.AppendLine($"• Successfully created: {successCount}");
                resultMessage.AppendLine($"• Failed: {failedCount}");
                resultMessage.AppendLine($"• Welcome emails sent: {emailsSent}");

                if (validationErrorCount > 0)
                {
                    resultMessage.AppendLine($"• Validation errors: {validationErrorCount}");
                }

                var allErrors = new List<string>();
                if (validationErrors.Any())
                {
                    allErrors.AddRange(validationErrors);
                }
                if (importResult.FailedUsers.Any())
                {
                    allErrors.AddRange(importResult.FailedUsers);
                }

                _logger.LogInformation("[{CorrelationId}] Import completed - Success: {Success}, Failed: {Failed}, Emails: {Emails}, Duration: {Duration}ms",
                    correlationId, successCount, failedCount, emailsSent, stopwatch.ElapsedMilliseconds);

                return new ApiResult<string>
                {
                    Success = successCount > 0,
                    Message = resultMessage.ToString(),
                    Data = $"Successfully imported {successCount} users out of {totalParsed} total records",
                    Errors = allErrors.Any() ? allErrors.ToArray() : null,
                    StatusCode = successCount > 0 ? "200" : "400"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "[{CorrelationId}] Import failed after {Duration}ms", correlationId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Import failed due to an unexpected error",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }



        public async Task<ApiResult<EventListResponse>> GetUserEventsAsync(int schoolId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Fetching today's birthdays and anniversaries for SchoolId: {SchoolId}", schoolId);

            try
            {
                var events = new List<EventResponse>();
                var today = DateTime.Today; // local server date
                int todayMonth = today.Month;
                int todayDay = today.Day;

                // Get birthdays that fall today
                var birthdayEvents = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.SchoolId == schoolId
                                && !u.IsDeleted
                                && u.DOB != null
                                && (
                                    // Handle DateOnly type
                                    (u.DOB.Value.Month == todayMonth && u.DOB.Value.Day == todayDay)
                                ))
                    .Select(u => new EventResponse
                    {
                        Type = "Birthday",
                        Name = (u.FirstName + " " + u.MiddleName + " " + u.LastName).Trim(),
                        OriginalDate = u.DOB.HasValue ? u.DOB.Value.ToDateTime(TimeOnly.MinValue) : null,
                        ProfileImage = !string.IsNullOrEmpty(u.ProfileImageName)
                            ? (u.ProfileImageName.StartsWith("/Uploads/profile/")
                                ? u.ProfileImageName
                                : $"/Uploads/profile/{u.ProfileImageName}")
                            : "/Uploads/profile/default.png"
                    })
                    .ToListAsync(cancellationToken);

                events.AddRange(birthdayEvents);

                // Get anniversaries that fall today
                var anniversaryEvents = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.SchoolId == schoolId
                                && !u.IsDeleted
                                && u.DateOfJoin != null
                                 && (
    u.DateOfJoin.Value.Month == todayMonth
    && u.DateOfJoin.Value.Day == todayDay
    && u.DateOfJoin.Value.Year < today.Year
))
                    .Select(u => new EventResponse
                    {
                        Type = "Anniversary",
                        Name = (u.FirstName + " " + u.MiddleName + " " + u.LastName).Trim(),
                        OriginalDate = u.DateOfJoin.HasValue ? u.DateOfJoin.Value.ToDateTime(TimeOnly.MinValue) : null,
                        ProfileImage = !string.IsNullOrEmpty(u.ProfileImageName)
                            ? (u.ProfileImageName.StartsWith("/Uploads/profile/")
                                ? u.ProfileImageName
                                : $"/Uploads/profile/{u.ProfileImageName}")
                            : "/Uploads/profile/default.png"
                    })
                    .ToListAsync(cancellationToken);

                events.AddRange(anniversaryEvents);

                // Company founding day check
                var companyFoundingDay = new DateTime(2015, 6, 5);
                if (companyFoundingDay.Month == todayMonth && companyFoundingDay.Day == todayDay)
                {
                    events.Add(new EventResponse
                    {
                        Type = "Anniversary",
                        Name = "Company Founding Day",
                        OriginalDate = companyFoundingDay,
                        ProfileImage = "https://example.com/images/company_logo.svg"
                    });
                }

                stopwatch.Stop();
                _logger.LogInformation("Retrieved {Count} events for today ({Date}) for SchoolId: {SchoolId} in {ElapsedMs}ms",
                    events.Count, today.ToString("dd-MM-yyyy"), schoolId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<EventListResponse>
                {
                    Success = true,
                    Message = events.Any()
                        ? $"Retrieved {events.Count} events for today ({today:dd-MM-yyyy}) successfully"
                        : $"No birthdays or anniversaries found for today ({today:dd-MM-yyyy})",
                    Data = new EventListResponse { Events = events },
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error retrieving today's events for SchoolId: {SchoolId}", schoolId);
                return new ApiResult<EventListResponse>
                {
                    Success = false,
                    Message = "Failed to fetch today's events",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        public async Task<ApiResult<string>> SendBulkEMailAsync(int schoolId, BulkUserMailSentRequest emails, CancellationToken cancellationToken, string? adminId = null)
        {
            var correlationId = Guid.NewGuid().ToString("N")[..8];
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            _logger.LogInformation("[{CorrelationId}] Starting bulk email send for SchoolId: {SchoolId}", correlationId, schoolId);

            try
            {
                // Input validation
                if (emails == null || emails.UserEmails == null || !emails.UserEmails.Any())
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Email list is required and cannot be empty",
                        StatusCode = "400"
                    };
                }

                // Validate school exists
                var school = await _context.Schools
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);

                if (school == null)
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "School not found",
                        StatusCode = "404"
                    };
                }

                _logger.LogInformation("[{CorrelationId}] Processing {Count} email addresses", correlationId, emails.UserEmails.Count);

                // Get eligible users for bulk email (exclude Parent role, Inactive, Onboarding, and deleted users)
                var eligibleUsers = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.SchoolId == schoolId
                                && emails.UserEmails.Contains(u.Email)
                                && !u.IsDeleted
                                && u.Status == UserStatus.Active)  // Only Active users
                    .Where(u => !_context.UserRoles
                        .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.NormalizedName })
                        .Where(x => x.UserId == u.Id && x.NormalizedName == "PARENT")
                        .Any())  // Exclude users with Parent role
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.MiddleName,
                        u.LastName,
                        u.Email,
                        u.Status
                    })
                    .ToListAsync(cancellationToken);

                if (!eligibleUsers.Any())
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "No eligible users found for sending emails. Users must be Active.",
                        StatusCode = "404"
                    };
                }

                _logger.LogInformation("[{CorrelationId}] Found {EligibleCount} eligible users out of {TotalCount} requested",
                    correlationId, eligibleUsers.Count, emails.UserEmails.Count);

                // Generate passwords for users and prepare for email sending
                var emailTasks = new List<Task<(bool success, string message)>>();
                var successCount = 0;
                var failedEmails = new List<string>();

                foreach (var user in eligibleUsers)
                {
                    // Generate new password for each user
                    var newPassword = PasswordGenerator.GeneratePassword();

                    // Find the ApplicationUser to update password
                    var appUser = await _userManager.FindByIdAsync(user.Id);
                    if (appUser == null)
                    {
                        failedEmails.Add($"{user.Email}: User not found in UserManager");
                        continue;
                    }

                    // Reset password
                    try
                    {
                        // Check if user has existing password before removing
                        if (await _userManager.HasPasswordAsync(appUser))
                        {
                            await _userManager.RemovePasswordAsync(appUser);
                        }

                        var passwordResult = await _userManager.AddPasswordAsync(appUser, newPassword);

                        if (!passwordResult.Succeeded)
                        {
                            failedEmails.Add($"{user.Email}: Failed to reset password - {string.Join(", ", passwordResult.Errors.Select(e => e.Description))}");
                            continue;
                        }

                        // Create email sending task - FIX: Remove correlationId parameter
                        var emailTask = _welcomemail.SendWelcomeEmailAsync(appUser, school, newPassword);
                        emailTasks.Add(emailTask);
                    }
                    catch (Exception ex)
                    {
                        failedEmails.Add($"{user.Email}: Password reset error - {ex.Message}");
                        _logger.LogError(ex, "[{CorrelationId}] Failed to reset password for user {Email}", correlationId, user.Email);
                    }
                }

                // Execute all email sending tasks in parallel with timeout
                if (emailTasks.Any())
                {
                    _logger.LogInformation("[{CorrelationId}] Sending {Count} welcome emails in parallel", correlationId, emailTasks.Count);

                    var completedTasks = await Task.WhenAll(emailTasks.Select(async t =>
                    {
                        try
                        {
                            // Add timeout for each email task
                            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
                            var completedTask = await Task.WhenAny(t, timeoutTask);

                            if (completedTask == timeoutTask)
                            {
                                return (false, "Email sending timeout");
                            }

                            return await t;
                        }
                        catch (Exception ex)
                        {
                            return (false, ex.Message);
                        }
                    }));

                    // Process results - FIX: Use correct tuple item access
                    foreach (var result in completedTasks)
                    {
                        if (result.Item1)  // Item1 is the bool success
                        {
                            successCount++;
                        }
                        else
                        {
                            failedEmails.Add($"Email error: {result.Item2}");  // Item2 is the string message
                        }
                    }
                }

                stopwatch.Stop();

                // Prepare result summary
                var resultMessage = new System.Text.StringBuilder();
                resultMessage.AppendLine($"Bulk email operation completed in {stopwatch.ElapsedMilliseconds}ms:");
                resultMessage.AppendLine($"• Total emails requested: {emails.UserEmails.Count}");
                resultMessage.AppendLine($"• Eligible users found: {eligibleUsers.Count}");
                resultMessage.AppendLine($"• Welcome emails sent successfully: {successCount}");
                resultMessage.AppendLine($"• Failed: {failedEmails.Count}");

                _logger.LogInformation("[{CorrelationId}] Bulk email completed - Success: {Success}, Failed: {Failed}, Duration: {Duration}ms",
                    correlationId, successCount, failedEmails.Count, stopwatch.ElapsedMilliseconds);

                return new ApiResult<string>
                {
                    Success = successCount > 0,
                    Message = resultMessage.ToString(),
                    Data = $"Successfully sent welcome emails to {successCount} users",
                    Errors = failedEmails.Any() ? failedEmails.ToArray() : null,
                    StatusCode = successCount > 0 ? "200" : "400"
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "[{CorrelationId}] Bulk email operation failed after {Duration}ms", correlationId, stopwatch.ElapsedMilliseconds);

                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Bulk email operation failed due to an unexpected error",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }





        #region Private Classes
        // =========================================== Private Class =====================================

        /// <summary>
        /// Assigns a reporting manager to a user by creating an entry in the ReportingManagers table.
        /// Validates that the manager exists and is from the same school before assignment.
        /// Handles both new assignments and updates to existing assignments.
        /// </summary>
        /// <param name="employeeId">The ID of the employee to assign a manager to</param>
        /// <param name="managerId">The ID of the manager to assign</param>
        /// <param name="adminId">The ID of the admin performing the assignment</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure with detailed error messages</returns>
        private async Task<ApiResult<string>> AssignReportingManagerAsync(string employeeId, string managerId, string adminId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogDebug("Assigning reporting manager {ManagerId} to employee {EmployeeId}", managerId, employeeId);

                // Validate that the manager exists and get their details
                var manager = await _userManager.FindByIdAsync(managerId);
                if (manager == null)
                {
                    _logger.LogWarning("Reporting manager {ManagerId} not found", managerId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Reporting manager not found",
                        StatusCode = "404"
                    };
                }

                // Get the employee to check school ID
                var employee = await _userManager.FindByIdAsync(employeeId);
                if (employee == null)
                {
                    _logger.LogWarning("Employee {EmployeeId} not found for reporting manager assignment", employeeId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Employee not found",
                        StatusCode = "404"
                    };
                }

                // Validate that both manager and employee are from the same school
                if (manager.SchoolId != employee.SchoolId)
                {
                    _logger.LogWarning("Reporting manager {ManagerId} (School: {ManagerSchool}) and employee {EmployeeId} (School: {EmployeeSchool}) are not from the same school",
                        managerId, manager.SchoolId, employeeId, employee.SchoolId);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Reporting manager must be from the same school as the employee",
                        StatusCode = "400"
                    };
                }

                // Check if there's already a reporting manager assignment
                var existingAssignment = await _context.ReportingManagers
                    .FirstOrDefaultAsync(rm => rm.EmployeeId.ToString() == employeeId, cancellationToken);

                if (existingAssignment != null)
                {
                    // Update existing assignment
                    existingAssignment.ManagerId = Guid.Parse(managerId);
                    // existingAssignment.AdminId = Guid.Parse(adminId);
                    _context.ReportingManagers.Update(existingAssignment);

                    _logger.LogInformation("Updated reporting manager assignment: Employee {EmployeeId} now reports to {ManagerId}",
                        employeeId, managerId);
                }
                else
                {
                    // Create new assignment
                    var reportingManagerAssignment = new ReportingManager
                    {
                        EmployeeId = Guid.Parse(employeeId),
                        ManagerId = Guid.Parse(managerId),
                        ManagerType = ManagerType.Primary, // Default to Primary, can be made configurable if needed
                        // AdminId = Guid.Parse(adminId)
                    };

                    await _context.ReportingManagers.AddAsync(reportingManagerAssignment, cancellationToken);

                    _logger.LogInformation("Created new reporting manager assignment: Employee {EmployeeId} now reports to {ManagerId}",
                        employeeId, managerId);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                return new ApiResult<string> { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning reporting manager {ManagerId} to employee {EmployeeId}",
                    managerId, employeeId);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to assign reporting manager",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Maps an ApplicationUser entity to a UserResponse DTO with role information.
        /// Handles safe conversion of user properties and includes the first assigned role as position.
        /// Optimized for performance with null-safe operations and efficient memory usage.
        /// </summary>
        /// <param name="user">The ApplicationUser entity to map</param>
        /// <param name="roles">Collection of role names assigned to the user</param>
        /// <returns>UserResponse DTO with mapped user information</returns>
        // Helper mapper
        private static UserResponse MapToResponse(Applicationuser user, IEnumerable<string> roles)
        {
            var rolesList = roles?.ToList();
            var response = new UserResponse();

            if (Guid.TryParse(user.Id, out var parsedId))
                response.Id = parsedId;

            response.FirstName = user.FirstName;
            response.MiddleName = user.MiddleName;
            response.LastName = user.LastName;
            response.Email = user.Email;
            response.EmployeeId = user.StaffId?.ToString();
            response.PhoneNumber = user.PhoneNumber; // Map Mobile to PhoneNumber for the required field
            response.AlternatePhoneNumber = user.AlternatePhoneNumber;
            response.Address = user.Address;
            // response.City = user.City;
            // response.State = user.State;
            // response.PinCode = user.PinCode;
            response.ProfileImageName = !string.IsNullOrEmpty(user.ProfileImageName)
                ? $"/Uploads/profile/{user.ProfileImageName}"
                : user.ProfileImageName;
            response.BloodGroup = user.BloodGroup;
            // response.PersonalEmail = user.PersonalEmail;
            response.PermanentAddress = user.PermanentAddress;
            response.HouseType = user.HouseType;
            response.StayingAtCurrentResidenceSince = user.StayingAtCurrentResidenceSince?.ToDateTime(TimeOnly.MinValue);
            response.LivingInCurrentCitySince = user.LivingInCurrentCitySince?.ToDateTime(TimeOnly.MinValue);
            response.MaritalStatus = user.MaritalStatus;
            response.Gender = user.Gender?.ToString();
            response.DOB = user.DOB?.ToDateTime(TimeOnly.MinValue);
            response.DateOfJoin = user.DateOfJoin?.ToDateTime(TimeOnly.MinValue);
            response.SchoolId = user.SchoolId;
            response.Status = user.Status;
            response.Roles = rolesList;
            response.Workexperience = user.Workexperience;
            // response.WorkLocationId = user.WorkLocationId;
            response.WorkLocation = user.WorkLocation;
            response.EmployeeType = user.EmployeeType;
            response.CompanyType = user.CompanyType;
            response.ProbationPeriod = user.ProbationPeriod;
            response.JobTitle = user.JobTitle;
            response.EmployeeId = user.StaffId?.ToString();
            return response;
        }

        /// <summary>
        /// Enhanced mapper that includes department and designation information for lightweight queries.
        /// Maps ApplicationUser entity to UserResponse DTO with department and designation details.
        /// Optimized for performance with null-safe operations and efficient memory usage.
        /// </summary>
        /// <param name="user">The ApplicationUser entity to map</param>
        /// <param name="roles">Collection of role names assigned to the user</param>
        /// <param name="departmentName">Name of the user's department</param>
        /// <param name="designationName">Name of the user's designation</param>
        /// <returns>UserResponse DTO with mapped user information including department and designation</returns>
        private static UserResponse MapToResponseWithDepartmentDesignation(Applicationuser user, IEnumerable<string> roles, int? departmentId, string? departmentName, int? designationId, string? designationName, string? managerId, string? managerName)
        {
            // Start with base mapping
            var response = MapToResponse(user, roles);

            // Add department and designation information
            response.DepartmentId = departmentId;
            response.DepartmentName = departmentName;
            response.DesignationId = designationId;
            response.DesignationName = designationName;
            response.Manager = managerName;
            response.ManagerId = managerId;
            response.EmployeeId = user.StaffId?.ToString();
            response.LicenseNumber = user.LicenseNumber;
            response.LicenseExpireDate = user.LicenseExpireDate;


            return response;
        }

        /// <summary>
        /// Validates the incoming CreateUserRequest to ensure required fields are present.
        /// Checks for null request object and validates that at least one role is specified.
        /// </summary>
        /// <param name="user">The user creation request to validate</param>
        /// <returns>ApiResult indicating validation success or specific error messages</returns>
        /// <summary>
        /// Validates user request data including basic validation and uniqueness checks for email and phone number.
        /// Ensures email and phone number are unique within the school before user creation.
        /// </summary>
        /// <param name="user">User creation request to validate</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating validation success or detailed error messages</returns>
        private async Task<ApiResult<string>> ValidateUserRequestAsync(CreateUserRequest user, CancellationToken cancellationToken)
        {
            if (user == null)
                return new ApiResult<string> { Success = false, Message = "User request cannot be null", StatusCode = "400" };

            if (user.Roles == null || !user.Roles.Any())
                return new ApiResult<string> { Success = false, Message = "At least one role must be specified", StatusCode = "400" };

            // Validate email uniqueness
            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                var emailValidation = await ValidateEmailUniquenessAsync(user.Email, null, user.SchoolId, cancellationToken);
                if (!emailValidation.Success)
                    return emailValidation;
            }

            // Validate phone number uniqueness
            if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                var phoneValidation = await ValidatePhoneUniquenessAsync(user.PhoneNumber, null, user.SchoolId, cancellationToken);
                if (!phoneValidation.Success)
                    return phoneValidation;
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Maps a CreateUserRequest DTO to an ApplicationUser entity.
        /// Sets up default values for creation and update timestamps, and converts date formats.
        /// Maps all available fields including work-related information and employee details.
        /// </summary>
        /// <param name="user">The user creation request containing user details</param>
        /// <returns>New ApplicationUser entity ready for database insertion</returns>
        private static Applicationuser MapToApplicationUser(CreateUserRequest user)
        {
            var applicationUser = new Applicationuser
            {
                // Basic Identity fields
                SchoolId = user.SchoolId,
                StaffId = user.EmployeeId,
                UserName = user.Email,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                // Personal Information
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                DOB = DateOnly.FromDateTime(user.DateOfBirth),
                Gender = user.Gender,
                DateOfJoin = user.DateOfJoining != default(DateTime) ? DateOnly.FromDateTime(user.DateOfJoining) : (DateOnly?)null,
                // Work Information
                JobTitle = user.JobTitle,
                WorkLocation = user.WorkLocation,
                CompanyType = user.CompanyType,
                // Convert ProbationPeriodInDays to string for ProbationPeriod field
                ProbationPeriod = user.ProbationPeriodInDays?.ToString(),
                // Directly assign EmployeeType since it's already a JobType? enum
                EmployeeType = user.EmployeeType,
                // System fields
                CreatedDate = DateTime.UtcNow,
                lastUpdatedDate = DateTime.UtcNow,
                Status = UserStatus.Onboarding,
                IsFirstLogin = true,
                IsDeleted = false
            };

            // Note: Department, Designation, WorkLocation, and ReportingManager are handled separately
            // in the AddUserAsync method through database lookups by name, as they require
            // foreign key relationships that need to be resolved against existing records

            return applicationUser;
        }

        /// <summary>
        /// Sets foreign key relationships for the user based on provided names.
        /// Handles Department, Designation, WorkLocation lookups by name and sets the corresponding IDs.
        /// </summary>
        /// <param name="appUser">The ApplicationUser entity to update with relationship IDs</param>
        /// <param name="user">The CreateUserRequest containing relationship names</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure</returns>
        private async Task<ApiResult<string>> SetUserRelationshipsAsync(Applicationuser appUser, CreateUserRequest user, CancellationToken cancellationToken)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("Setting user relationships - Email: {Email}, Department: {Department}, Designation: {Designation}, WorkLocation: {WorkLocation}",
                    user.Email, user.DepartmentId, user.DesignationId, user.WorkLocation);
            }

            try
            {
                // Set Department ID if department name is provided
                if (user.DepartmentId != 0)
                {
                    var department = await _context.Departments
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.Id == user.DepartmentId
                                                && d.schoolId == user.SchoolId, cancellationToken);

                    if (department != null)
                    {
                        appUser.DepartmentId = department.Id;
                        _logger.LogDebug("Assigned department {DepartmentId} '{DepartmentName}' to user {Email}",
                            department.Id, department.DepartmentName, user.Email);
                    }
                    else
                    {
                        _logger.LogWarning("Department '{DepartmentId}' not found in school {SchoolId} for user {Email}",
                            user.DepartmentId, user.SchoolId, user.Email);
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = $"Department '{user.DepartmentId}' not found in the specified school",
                            StatusCode = "404"
                        };
                    }
                }

                // Set Designation ID if designation name is provided
                if (user.DesignationId != 0)
                {
                    var designation = await _context.Designations
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.DesignationId == user.DesignationId
                                                && d.schoolid == user.SchoolId, cancellationToken);

                    if (designation != null)
                    {
                        appUser.DesignationId = designation.DesignationId;
                        _logger.LogDebug("Assigned designation {DesignationId} '{DesignationName}' to user {Email}",
                            designation.DesignationId, designation.Name, user.Email);
                    }
                    else
                    {
                        _logger.LogWarning("Designation '{Designation}' not found in school {SchoolId} for user {Email}",
                            user.DesignationId, user.SchoolId, user.Email);
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = $"Designation '{user.DesignationId}' not found in the specified school",
                            StatusCode = "404"
                        };
                    }
                }

                // // Set WorkLocation ID if work location name is provided
                // if (!string.IsNullOrWhiteSpace(user.WorkLocation))
                // {
                //     var workLocation = await _context.WorkLocation
                //         .AsNoTracking()
                //         .FirstOrDefaultAsync(wl => wl.Location.ToLower() == user.WorkLocation.ToLower(), cancellationToken);

                //     if (workLocation != null)
                //     {
                //         appUser.WorkLocationId = workLocation.Id;
                //     }
                //     else
                //     {
                //         _logger.LogWarning("Work Location '{WorkLocation}' not found for user {Email}", user.WorkLocation, user.Email);
                //     }
                // }


                return new ApiResult<string> { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting user relationships for {Email}", user.Email);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to set user relationships",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Creates a new user account using ASP.NET Core Identity UserManager.
        /// Handles password hashing and user creation with comprehensive error handling.
        /// </summary>
        /// <param name="appUser">The ApplicationUser entity to create</param>
        /// <param name="email">User's email address for logging purposes</param>
        /// <param name="password">Plain text password to be hashed and stored</param>
        /// <returns>ApiResult with user ID if successful, or detailed error information</returns>
        private async Task<ApiResult<string>> CreateUserAsync(Applicationuser appUser, string email, string password)
        {
            _logger.LogDebug("Creating user account for Email: {Email}, EmployeeId: {EmployeeId}", email, appUser.StaffId);
            var result = await _userManager.CreateAsync(appUser, password);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Failed to create user account - Email: {Email}, EmployeeId: {EmployeeId}, Errors: {@Errors}",
                    email, appUser.StaffId, result.Errors.Select(e => new { e.Code, e.Description }));
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to create user",
                    Errors = result.Errors.Select(e => e.Description),
                    StatusCode = "400"
                };
            }

            _logger.LogInformation("User account created successfully - UserId: {UserId}, Email: {Email}, EmployeeId: {EmployeeId}",
                appUser.Id, email, appUser.StaffId);
            return new ApiResult<string>
            {
                Success = true,
                Data = appUser.Id,
                Message = "User created successfully"
            };
        }

        /// <summary>
        /// Validates that all provided roles exist in the system and assigns them to the user.
        /// First checks role validity, then delegates to role assignment method.
        /// </summary>
        /// <param name="appUser">The user to assign roles to</param>
        /// <param name="roles">List of role IDs to assign</param>
        /// <param name="email">User's email for logging purposes</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or detailed error messages</returns>
        private async Task<ApiResult<string>> ValidateAndAssignRolesAsync(Applicationuser appUser, List<string> roles, string email, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Validating and assigning roles - UserId: {UserId}, Email: {Email}, Roles: {Roles}",
                appUser.Id, email, string.Join(",", roles));

            // Validate roles exist
            var invalidRoles = await GetInvalidRolesAsync(roles, cancellationToken);
            if (invalidRoles.Any())
            {
                _logger.LogWarning("Invalid roles detected - UserId: {UserId}, Email: {Email}, InvalidRoles: {InvalidRoles}, ValidRoles: {ValidRoles}",
                    appUser.Id, email, string.Join(",", invalidRoles), string.Join(",", roles.Except(invalidRoles)));
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"The following roles are invalid: {string.Join(", ", invalidRoles)}",
                    StatusCode = "400"
                };
            }

            // Assign roles
            var roleResult = await AssignRolesToUserAsync(appUser, roles, email, cancellationToken);
            if (roleResult.Success)
            {
                _logger.LogInformation("Security Audit: Roles assigned successfully - UserId: {UserId}, Email: {Email}, AssignedRoles: {Roles}",
                    appUser.Id, email, string.Join(",", roles));
            }
            return roleResult;
        }

        /// <summary>
        /// Checks which roles from the provided list do not exist in the database.
        /// Queries the Roles table to validate each role ID against existing records.
        /// </summary>
        /// <param name="roles">List of role IDs to validate</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>List of role IDs that were not found in the database</returns>
        private async Task<List<string>> GetInvalidRolesAsync(List<string> roles, CancellationToken cancellationToken)
        {
            var invalidRoles = new List<string>();
            foreach (var role in roles)
            {
                var roleExists = await _context.Roles.AnyAsync(r => r.Id == role, cancellationToken);
                if (!roleExists)
                {
                    invalidRoles.Add(role);
                }
            }
            return invalidRoles;
        }

        /// <summary>
        /// Assigns multiple roles to a user by converting role IDs to role names.
        /// Iterates through each role, retrieves the role name, and assigns it to the user.
        /// </summary>
        /// <param name="appUser">The user to assign roles to</param>
        /// <param name="roles">List of role IDs to assign</param>
        /// <param name="email">User's email for logging purposes</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or detailed error messages for failed assignments</returns>
        private async Task<ApiResult<string>> AssignRolesToUserAsync(Applicationuser appUser, List<string> roles, string email, CancellationToken cancellationToken)
        {
            foreach (var role in roles)
            {
                var roleName = await _context.Roles
                    .Where(r => r.Id == role)
                    .Select(r => r.Name)
                    .FirstOrDefaultAsync(cancellationToken);

                if (!string.IsNullOrEmpty(roleName))
                {
                    var roleAssignmentResult = await _userManager.AddToRoleAsync(appUser, roleName);
                    if (!roleAssignmentResult.Succeeded)
                    {
                        _logger.LogWarning("Failed to assign role {Role} to user {Email}: {Errors}", roleName, email, string.Join(',', roleAssignmentResult.Errors.Select(e => e.Description)));
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = $"Failed to assign role {roleName}",
                            Errors = roleAssignmentResult.Errors.Select(e => e.Description),
                            StatusCode = "400"
                        };
                    }
                }
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Orchestrates the user update process by coordinating multiple update operations.
        /// Handles property updates, profile image uploads, role changes, and email modifications
        /// in a structured sequence with proper error handling.
        /// IMPORTANT: Only supports single profile image upload per user.
        /// </summary>
        /// <param name="existingUser">The current user entity from database</param>
        /// <param name="request">Update request containing new values</param>
        /// <param name="emailChanged">Flag indicating if email address was modified</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating overall success or specific failure points</returns>
        private async Task<ApiResult<string>> ProcessUserUpdateAsync(Applicationuser existingUser, UpdateUserRequest request, bool emailChanged, CancellationToken cancellationToken)
        {
            // Update user properties
            var updateResult = await UpdateUserProperties(existingUser, request);
            if (!updateResult.Success)
                return updateResult;

            // Handle profile image if provided - Only single file allowed per user
            if (request.ProfileImageFile != null)
            {
                _logger.LogInformation("Processing single profile image upload for UserId: {UserId}, FileName: {FileName}",
                    existingUser.Id, request.ProfileImageFile.FileName);

                var imageResult = await HandleProfileImageAsync(existingUser, request.ProfileImageFile);
                if (!imageResult.Success)
                    return imageResult;
            }

            // // Update roles if provided
            // if (request.Roles != null && request.Roles.Any())
            // {
            //     var roleResult = await UpdateUserRolesAsync(existingUser, request.Roles, cancellationToken);
            //     if (!roleResult.Success)
            //         return roleResult;
            // }

            // Save changes
            var saveResult = await _userManager.UpdateAsync(existingUser);
            if (!saveResult.Succeeded)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to update user",
                    Errors = saveResult.Errors.Select(e => e.Description),
                    StatusCode = "400"
                };
            }
            // checking the uniquness validation
            if (emailChanged && !string.IsNullOrEmpty(request.OfficialEmail))
            {
                var emailValidation = await ValidateEmailUniquenessAsync(request.OfficialEmail, existingUser.Id, existingUser.SchoolId, cancellationToken);
                if (!emailValidation.Success)
                    return emailValidation;
            }
            // Handle email change - send new password
            if (emailChanged)
            {
                return await HandleEmailChangeAsync(existingUser);
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Handles email change scenarios by generating a new password and sending notification.
        /// Creates a new secure password, resets the user's password, and sends welcome email
        /// with the new credentials to the updated email address.
        /// </summary>
        /// <param name="existingUser">User whose email was changed</param>
        /// <returns>ApiResult indicating success or failure of the email change process</returns>
        private async Task<ApiResult<string>> HandleEmailChangeAsync(Applicationuser existingUser)
        {
            try
            {
                var school = await _context.Schools.FindAsync(existingUser.SchoolId);
                if (school != null)
                {
                    var newPassword = PasswordGenerator.GeneratePassword();

                    // Remove current password and set new one
                    await _userManager.RemovePasswordAsync(existingUser);
                    var passwordResult = await _userManager.AddPasswordAsync(existingUser, newPassword);

                    if (passwordResult.Succeeded)
                    {
                        // Send email with new password
                        var emailResult = await Task.Run(() =>
                            _welcomemail.SendPasswordUpdateEmailAsync(existingUser, school, newPassword));

                        if (!emailResult.success)
                        {
                            _logger.LogWarning("Failed to send email to updated user {Email}", existingUser.Email);
                            // Don't fail the update, just log the warning
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Failed to update password for user {Email}: {Errors}",
                            existingUser.Email, string.Join(',', passwordResult.Errors.Select(e => e.Description)));

                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Failed to update password for email change",
                            Errors = passwordResult.Errors.Select(e => e.Description),
                            StatusCode = "500"
                        };
                    }
                }

                return new ApiResult<string> { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling email change for user {UserId}", existingUser.Id);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to handle email change",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Updates basic user properties from the request, preserving existing values where new ones aren't provided.
        /// Handles email updates by setting all related Identity fields (Email, UserName, Normalized values).
        /// Updates timestamps and performs null-safe property assignments.
        /// </summary>
        /// <param name="existingUser">Current user entity to update</param>
        /// <param name="request">Request containing new property values</param>
        /// <returns>ApiResult indicating success or failure of property updates</returns>
        private async Task<ApiResult<string>> UpdateUserProperties(Applicationuser existingUser, UpdateUserRequest request)
        {
            try
            {
                // Update basic properties
                existingUser.FirstName = request.FirstName ?? existingUser.FirstName;
                existingUser.MiddleName = request.MiddleName ?? existingUser.MiddleName;
                existingUser.LastName = request.LastName ?? existingUser.LastName;
                existingUser.DOB = request.DateOfBirth != default(DateTime) ? DateOnly.FromDateTime(request.DateOfBirth) : existingUser.DOB;
                existingUser.Gender = request.Gender;
                existingUser.PhoneNumber = request.PhoneNumber ?? existingUser.PhoneNumber;
                existingUser.AlternatePhoneNumber = request.AlternatePhoneNumber ?? existingUser.AlternatePhoneNumber;
                existingUser.Workexperience = request.Workexperience ?? existingUser.Workexperience;

                // Update personal information
                existingUser.BloodGroup = request.BloodGroup ?? existingUser.BloodGroup;
                // existingUser.PersonalEmail = request.PersonalEmail ?? existingUser.PersonalEmail;

                // Update MaritalStatus - convert string to enum if provided

                existingUser.MaritalStatus = request.MaritalStatus;

                // Update address information
                existingUser.Address = request.CurrentAddress ?? existingUser.Address;
                existingUser.PermanentAddress = request.PermanentAddress ?? existingUser.PermanentAddress;
                existingUser.HouseType = request.HouseType ?? existingUser.HouseType;

                // Update residence dates
                existingUser.StayingAtCurrentResidenceSince = request.StayingAtCurrentResidenceSince.HasValue
                    ? DateOnly.FromDateTime(request.StayingAtCurrentResidenceSince.Value)
                    : existingUser.StayingAtCurrentResidenceSince;
                existingUser.LivingInCurrentCitySince = request.LivingInCurrentCitySince.HasValue
                    ? DateOnly.FromDateTime(request.LivingInCurrentCitySince.Value)
                    : existingUser.LivingInCurrentCitySince;

                // Update email if changed
                // OffcialEmail is the Email Column in Applicationuser model(tabke)
                if (!string.IsNullOrEmpty(request.OfficialEmail))
                {
                    var trimmedEmail = request.OfficialEmail.Trim();
                    var currentEmail = existingUser.Email?.Trim() ?? string.Empty;

                    // Only proceed if email is actually different
                    if (!trimmedEmail.Equals(currentEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        // Check if the new email is already taken by another user
                        var existingUserWithEmail = await _userManager.FindByEmailAsync(trimmedEmail);
                        if (existingUserWithEmail != null && !existingUserWithEmail.Id.Equals(existingUser.Id, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning("Email update blocked - Email '{Email}' is already taken by user {ExistingUserId}, current user is {CurrentUserId}",
                                trimmedEmail, existingUserWithEmail.Id, existingUser.Id);
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = $"Email '{trimmedEmail}' is already taken by another user",
                                StatusCode = "400"
                            };
                        }

                        _logger.LogInformation("Updating email for user {UserId} from '{OldEmail}' to '{NewEmail}'",
                            existingUser.Id, currentEmail, trimmedEmail);

                        // Use Identity methods to update email and username safely
                        var emailResult = await _userManager.SetEmailAsync(existingUser, trimmedEmail);
                        if (!emailResult.Succeeded)
                        {
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "Failed to update email",
                                Errors = emailResult.Errors.Select(e => e.Description),
                                StatusCode = "400"
                            };
                        }

                        var usernameResult = await _userManager.SetUserNameAsync(existingUser, trimmedEmail);
                        if (!usernameResult.Succeeded)
                        {
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "Failed to update username",
                                Errors = usernameResult.Errors.Select(e => e.Description),
                                StatusCode = "400"
                            };
                        }
                    }
                    else
                    {
                        _logger.LogDebug("Email update skipped - new email '{NewEmail}' is same as current email '{CurrentEmail}' for user {UserId}",
                            trimmedEmail, currentEmail, existingUser.Id);
                    }
                }

                existingUser.lastUpdatedDate = DateTime.UtcNow;

                return new ApiResult<string> { Success = true };
            }
            catch (Exception)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to update user properties",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Updates basic user properties from CreateUserRequest, preserving existing values where new ones aren't provided.
        /// Handles email updates, personal details, work information, and department/designation assignments.
        /// Updates timestamps and performs null-safe property assignments.
        /// </summary>
        /// <param name="existingUser">Current user entity to update</param>
        /// <param name="request">CreateUserRequest containing new property values</param>
        /// <returns>ApiResult indicating success or failure of property updates</returns>
        private async Task<ApiResult<string>> UpdateUserPropertiesFromCreateRequest(Applicationuser existingUser, UpdateUserByAdminRequest request)
        {
            try
            {
                _logger.LogDebug("UpdateUserPropertiesFromCreateRequest - Starting property updates");

                // ===== Basic fields =====
                existingUser.StaffId = request.EmployeeId ?? existingUser.StaffId;
                existingUser.FirstName = request.FirstName ?? existingUser.FirstName;
                existingUser.MiddleName = request.MiddleName ?? existingUser.MiddleName;
                existingUser.LastName = request.LastName ?? existingUser.LastName;

                if (request.DateOfBirth != default)
                    existingUser.DOB = DateOnly.FromDateTime(request.DateOfBirth);

                existingUser.Gender = request.Gender;

                existingUser.PhoneNumber = request.PhoneNumber ?? existingUser.PhoneNumber;

                if (request.DateOfJoining != default)
                    existingUser.DateOfJoin = DateOnly.FromDateTime(request.DateOfJoining);

                existingUser.JobTitle = request.JobTitle ?? existingUser.JobTitle;
                existingUser.EmployeeType = request.EmployeeType ?? existingUser.EmployeeType;
                existingUser.CompanyType = request.CompanyType ?? existingUser.CompanyType;
                existingUser.WorkLocation = request.WorkLocation ?? existingUser.WorkLocation;

                // ===== Email (keep your validations) =====
                if (!string.IsNullOrEmpty(request.Email))
                {
                    var trimmedEmail = request.Email.Trim();
                    var currentEmail = existingUser.Email?.Trim() ?? string.Empty;

                    if (!trimmedEmail.Equals(currentEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        var existingUserWithEmail = await _userManager.FindByEmailAsync(trimmedEmail);
                        if (existingUserWithEmail != null &&
                            !string.Equals(existingUserWithEmail.Id, existingUser.Id, StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning("Email update blocked - Email '{Email}' is already taken by user {ExistingUserId}, current user is {CurrentUserId}",
                                trimmedEmail, existingUserWithEmail.Id, existingUser.Id);

                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = $"Email '{trimmedEmail}' is already taken by another user",
                                StatusCode = "400"
                            };
                        }

                        _logger.LogInformation("Updating email for user {UserId} from '{OldEmail}' to '{NewEmail}'",
                            existingUser.Id, currentEmail, trimmedEmail);

                        var emailResult = await _userManager.SetEmailAsync(existingUser, trimmedEmail);
                        if (!emailResult.Succeeded)
                        {
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "Failed to update email",
                                Errors = emailResult.Errors.Select(e => e.Description),
                                StatusCode = "400"
                            };
                        }

                        var usernameResult = await _userManager.SetUserNameAsync(existingUser, trimmedEmail);
                        if (!usernameResult.Succeeded)
                        {
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "Failed to update username",
                                Errors = usernameResult.Errors.Select(e => e.Description),
                                StatusCode = "400"
                            };
                        }
                    }
                    else
                    {
                        _logger.LogDebug("Email update skipped - same as current for user {UserId}", existingUser.Id);
                    }
                }

                // ===== Reporting Manager (easy method) =====
                // Behavior:
                // - request.ReportingManager == null  => NO CHANGE
                // - request.ReportingManager == ""    => CLEAR (remove ReportingManagers row)
                // - request.ReportingManager is GUID  => SET/UPDATE (upsert ReportingManagers row)
                if (request.ReportingManager != null)
                {
                    // Parse current employee id (users table uses string id; RM table uses Guid)
                    if (!Guid.TryParse(existingUser.Id, out var employeeGuid))
                    {
                        _logger.LogError("User Id '{UserId}' is not a valid Guid; cannot update ReportingManagers row.", existingUser.Id);
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Invalid user Id format",
                            StatusCode = "500"
                        };
                    }

                    // Find existing RM row for this employee (if any)
                    var rmRow = await _context.ReportingManagers
                                              .FirstOrDefaultAsync(rm => rm.EmployeeId == employeeGuid);

                    if (request.ReportingManager.Length == 0)
                    {
                        // CLEAR
                        if (rmRow != null)
                        {
                            _context.ReportingManagers.Remove(rmRow);
                            _logger.LogInformation("Cleared reporting manager for employee {EmployeeId}", employeeGuid);
                        }
                        // else: nothing to clear
                    }
                    else if (Guid.TryParse(request.ReportingManager, out var managerGuid))
                    {
                        // Validate that the manager user exists
                        var managerUser = await _userManager.FindByIdAsync(request.ReportingManager);
                        if (managerUser == null)
                        {
                            return new ApiResult<string>
                            {
                                Success = false,
                                Message = "Given reporting manager not found",
                                StatusCode = "404"
                            };
                        }

                        if (rmRow != null)
                        {
                            // UPDATE
                            rmRow.ManagerId = managerGuid;
                            _context.ReportingManagers.Update(rmRow);
                            _logger.LogInformation("Updated reporting manager for employee {EmployeeId} -> {ManagerId}", employeeGuid, managerGuid);
                        }
                        else
                        {
                            // INSERT
                            var newRm = new ReportingManager
                            {
                                EmployeeId = employeeGuid,
                                ManagerId = managerGuid
                            };
                            await _context.ReportingManagers.AddAsync(newRm);
                            _logger.LogInformation("Assigned reporting manager for employee {EmployeeId} -> {ManagerId}", employeeGuid, managerGuid);
                        }
                    }
                    else
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "ReportingManager must be an empty string to clear or a valid GUID to set",
                            StatusCode = "400"
                        };
                    }

                    // IMPORTANT: persist RM table changes here (UserManager.UpdateAsync won't save this)
                    await _context.SaveChangesAsync();
                }

                // ===== Department =====
                if (request.DepartmentId.HasValue && request.DepartmentId.Value != 0)
                {
                    _logger.LogDebug("Updating department for user {UserId} to '{DepartmentId}' in school {SchoolId}",
                        existingUser.Id, request.DepartmentId.Value, existingUser.SchoolId);

                    var department = await _context.Departments
                        .FirstOrDefaultAsync(d => d.Id == request.DepartmentId.Value &&
                                                  d.schoolId == existingUser.SchoolId);

                    if (department != null)
                    {
                        _logger.LogDebug("Found department {DepartmentId} '{DepartmentName}' for user {UserId}",
                            department.Id, department.departmentId, existingUser.Id);

                        existingUser.DepartmentId = department.Id;
                    }
                    else
                    {
                        _logger.LogWarning("Department '{DepartmentId}' not found in school {SchoolId} for user {UserId}",
                            request.DepartmentId.Value, existingUser.SchoolId, existingUser.Id);

                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = $"Department '{request.DepartmentId.Value}' not found in the specified school",
                            StatusCode = "404"
                        };
                    }
                }

                // ===== Designation =====
                if (request.DesignationId.HasValue && request.DesignationId.Value != 0)
                {
                    _logger.LogDebug("Updating designation for user {UserId} to '{Designation}' in school {SchoolId}",
                        existingUser.Id, request.DesignationId.Value, existingUser.SchoolId);

                    var designation = await _context.Designations
                        .FirstOrDefaultAsync(d => d.DesignationId == request.DesignationId.Value &&
                                                  d.schoolid == existingUser.SchoolId);

                    if (designation != null)
                    {
                        _logger.LogDebug("Found designation {DesignationId} '{DesignationName}' for user {UserId}",
                            designation.DesignationId, designation.Name, existingUser.Id);

                        existingUser.DesignationId = designation.DesignationId;
                    }
                    else
                    {
                        _logger.LogWarning("Designation '{Designation}' not found in school {SchoolId} for user {UserId}",
                            request.DesignationId.Value, existingUser.SchoolId, existingUser.Id);

                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = $"Designation '{request.DesignationId.Value}' not found in the specified school",
                            StatusCode = "404"
                        };
                    }
                }

                // ===== Probation =====
                if (request.ProbationPeriodInDays.HasValue)
                    existingUser.ProbationPeriod = request.ProbationPeriodInDays.ToString();

                existingUser.lastUpdatedDate = DateTime.UtcNow;

                return new ApiResult<string> { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update user properties from CreateUserRequest");
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to update user properties",
                    StatusCode = "500",
                    Errors = new[] { ex.Message }
                };
            }
        }


        /// <summary>
        /// Handles profile image file upload and storage with unique filename generation.
        /// Validates file size (max 3MB), compresses images while maintaining quality,
        /// creates upload directories if they don't exist, generates timestamped filenames,
        /// saves the file to disk, and updates the user's ProfileImageName property.
        /// IMPORTANT: Only accepts a single profile image file per user.
        /// </summary>
        /// <param name="user">User entity to update with new profile image</param>
        /// <param name="profileImageFile">Uploaded image file from the request</param>
        /// <returns>ApiResult indicating success or failure of the image upload process</returns>
        private async Task<ApiResult<string>> HandleProfileImageAsync(Applicationuser user, IFormFile profileImageFile)
        {
            _logger.LogDebug("Processing profile image upload - UserId: {UserId}, FileName: {FileName}, FileSize: {FileSize}bytes",
                user.Id, profileImageFile.FileName, profileImageFile.Length);

            try
            {
                // Validate that file is not null or empty
                if (profileImageFile == null || profileImageFile.Length == 0)
                {
                    _logger.LogWarning("Profile image file is null or empty - UserId: {UserId}", user.Id);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Profile image file is required and cannot be empty",
                        StatusCode = "400"
                    };
                }
                // Validate file size (5MB = 5 * 1024 * 1024 bytes)
                const long maxFileSizeBytes = 5 * 1024 * 1024;
                if (profileImageFile.Length > maxFileSizeBytes)
                {
                    _logger.LogWarning("Profile image file size exceeds limit - UserId: {UserId}, FileSize: {FileSize}bytes, MaxSize: {MaxSize}bytes",
                        user.Id, profileImageFile.Length, maxFileSizeBytes);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Profile image file size must be less than 5MB",
                        StatusCode = "400"
                    };
                }

                // Validate file type (only allow image files)
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                var fileExtension = Path.GetExtension(profileImageFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    _logger.LogWarning("Invalid file type for profile image - UserId: {UserId}, FileExtension: {FileExtension}",
                        user.Id, fileExtension);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Only image files (JPG, JPEG, PNG, GIF, BMP, WEBP) are allowed",
                        StatusCode = "400"
                    };
                }

                // Delete old profile image if exists
                if (!string.IsNullOrEmpty(user.ProfileImageName))
                {
                    await DeleteOldProfileImageAsync(user.ProfileImageName);
                }

                if (profileImageFile.Length > 0)
                {
                    // Create user-specific folder name using firstname+lastname
                    var userFolderName = $"{user.FirstName?.Trim()}{user.LastName?.Trim()}".Replace(" ", "");

                    // Generate unique filename with .jpg extension for consistency
                    var fileName = $"{user.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}_profile.jpg";
                    var uploadsPath = Path.Combine("Uploads", "profile", userFolderName);

                    // Ensure directory exists
                    if (!Directory.Exists(uploadsPath))
                    {
                        Directory.CreateDirectory(uploadsPath);
                    }

                    var filePath = Path.Combine(uploadsPath, fileName);

                    // Compress and save the image
                    var compressionResult = await CompressAndSaveImageAsync(profileImageFile, filePath);
                    if (!compressionResult.Success)
                    {
                        return compressionResult;
                    }

                    // Store the relative path including the user folder for optimized retrieval
                    user.ProfileImageName = Path.Combine(userFolderName, fileName).Replace("\\", "/");

                    _logger.LogInformation("Profile image processed and saved successfully - UserId: {UserId}, Path: {Path}, OriginalSize: {OriginalSize}bytes, CompressedSize: {CompressedSize}bytes",
                        user.Id, user.ProfileImageName, profileImageFile.Length, new FileInfo(filePath).Length);
                }

                return new ApiResult<string> { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling profile image for user {UserId}", user.Id);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to upload profile image",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Deletes the old profile image file from the file system.
        /// </summary>
        /// <param name="profileImagePath">The relative path of the profile image to delete</param>
        /// <returns>Task representing the async operation</returns>
        private async Task DeleteOldProfileImageAsync(string profileImagePath)
        {
            try
            {
                var fullPath = Path.Combine("Uploads", "profile", profileImagePath);
                if (File.Exists(fullPath))
                {
                    await Task.Run(() => File.Delete(fullPath));
                    _logger.LogDebug("Old profile image deleted: {Path}", fullPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete old profile image: {Path}", profileImagePath);
                // Don't fail the update operation if old image deletion fails
            }
        }

        /// <summary>
        /// Compresses and saves the uploaded image while maintaining high quality.
        /// Uses JPEG format with 85% quality for optimal size-to-quality ratio.
        /// Resizes large images to maximum 1920x1920 while maintaining aspect ratio.
        /// </summary>
        /// <param name="imageFile">The uploaded image file</param>
        /// <param name="outputPath">The path where the compressed image will be saved</param>
        /// <returns>ApiResult indicating success or failure of the compression operation</returns>


        private async Task<ApiResult<string>> CompressAndSaveImageAsync(IFormFile imageFile, string outputPath)
        {
            try
            {
                using var image = await Image.LoadAsync(imageFile.OpenReadStream());

                const int maxWidth = 1920;
                const int maxHeight = 1920;

                // Resize if the image is larger than the maximum dimensions
                var resizeOptions = new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(maxWidth, maxHeight)
                };

                image.Mutate(x => x.Resize(resizeOptions));

                // Compress and save (85% quality)
                var encoder = new JpegEncoder
                {
                    Quality = 85
                };

                // Ensure the output directory exists
                var dir = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir!);

                await image.SaveAsync(outputPath, encoder);

                _logger.LogDebug("Image compressed successfully - OutputPath: {OutputPath}, NewSize: {Width}x{Height}",
                    outputPath, image.Width, image.Height);

                return new ApiResult<string> { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error compressing image - OutputPath: {OutputPath}", outputPath);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to process and compress image",
                    StatusCode = "500"
                };
            }
        }



        /// <summary>
        /// Updates a user's role assignments by removing all current roles and assigning new ones.
        /// Validates that all new roles exist, removes existing role assignments, and assigns the new roles.
        /// Provides comprehensive error handling for role validation and assignment failures.
        /// </summary>
        /// <param name="user">User whose roles are being updated</param>
        /// <param name="newRoles">List of new role IDs to assign</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or detailed error messages for role update failures</returns>
        private async Task<ApiResult<string>> UpdateUserRolesAsync(Applicationuser user, List<string> newRoles, CancellationToken cancellationToken)
        {
            try
            {
                // Validate roles exist
                var invalidRoles = await GetInvalidRolesAsync(newRoles, cancellationToken);
                if (invalidRoles.Any())
                {
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = $"Invalid roles: {string.Join(", ", invalidRoles)}",
                        StatusCode = "400"
                    };
                }

                // Get current roles
                var currentRoles = await _userManager.GetRolesAsync(user);

                // Remove user from all current roles
                if (currentRoles.Any())
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                    {
                        return new ApiResult<string>
                        {
                            Success = false,
                            Message = "Failed to remove existing roles",
                            Errors = removeResult.Errors.Select(e => e.Description),
                            StatusCode = "400"
                        };
                    }
                }

                // Assign new roles
                return await AssignRolesToUserAsync(user, newRoles, user.Email ?? string.Empty, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user roles for user {UserId}", user.Id);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to update user roles",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Validates the basic input parameters for verification requests.
        /// </summary>
        private static ApiResult<string> ValidateVerificationInput(List<VerifyFieldDto>? verifications, string? adminId)
        {
            if (verifications == null || !verifications.Any())
                return new ApiResult<string> { Success = false, Message = "No verification data provided", StatusCode = "400" };

            if (string.IsNullOrWhiteSpace(adminId))
                return new ApiResult<string> { Success = false, Message = "Admin ID is required", StatusCode = "400" };

            var invalidFields = verifications.Where(v => string.IsNullOrWhiteSpace(v.FieldName)).ToList();
            if (invalidFields.Any())
                return new ApiResult<string> { Success = false, Message = "Field names cannot be empty or null", StatusCode = "400" };

            // NEW: forbid unknown fields (after flattening we have string FieldName)
            var allowed = new HashSet<string>(GetVerifiableFieldsOptimized(), StringComparer.OrdinalIgnoreCase);
            var unknown = verifications
                .Select(v => v.FieldName?.Trim() ?? string.Empty)
                .Where(fn => !allowed.Contains(fn))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (unknown.Count > 0)
                return new ApiResult<string> { Success = false, Message = $"Invalid fields: {string.Join(", ", unknown)}", StatusCode = "400" };

            return new ApiResult<string> { Success = true };
        }


        /// <summary>
        /// Validates that the admin user exists with caching optimization.
        /// </summary>
        /// TODO: Uncomment and implement caching if needed
        // private async Task<ApiResult<string>> ValidateAdminUserAsync(string adminId)
        // {
        //     // Check cache first to avoid repeated admin lookups
        //     var cacheKey = $"AdminUser_{adminId}";
        //     if (!_memoryCache.TryGetValue(cacheKey, out bool adminExists))
        //     {
        //         var adminUser = await _userManager.FindByIdAsync(adminId);
        //         adminExists = adminUser != null;

        //         // Cache admin existence for 5 minutes
        //         _memoryCache.Set(cacheKey, adminExists, TimeSpan.FromMinutes(5));
        //     }

        //     if (!adminExists)
        //     {
        //         return new ApiResult<string>
        //         {
        //             Success = false,
        //             Message = "Admin user not found",
        //             StatusCode = "404"
        //         };
        //     }

        //     return new ApiResult<string> { Success = true };
        // }

        /// <summary>
        /// Validates that all user IDs in verification requests exist and are active.
        /// </summary>
        private async Task<ApiResult<string>> ValidateVerificationUsersAsync(List<VerifyFieldDto> verifications, CancellationToken cancellationToken)
        {
            var userIds = verifications.Select(v => v.UserId).Distinct().ToList();

            // Use a more efficient query with indexed columns
            var existingUserIds = await _context.Users
                .Where(u => userIds.Contains(u.Id) && !u.IsDeleted)
                .Select(u => u.Id)
                .ToListAsync(cancellationToken);

            var invalidUserIds = userIds.Except(existingUserIds).ToList();
            if (invalidUserIds.Any())
            {
                _logger.LogWarning("Invalid user IDs provided for verification: {InvalidUserIds}", string.Join(", ", invalidUserIds));
                return new ApiResult<string>
                {
                    Success = false,
                    Message = $"The following user IDs do not exist or are deleted: {string.Join(", ", invalidUserIds)}",
                    StatusCode = "400"
                };
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Processes verification requests in an optimized batch operation.
        /// </summary>
        private async Task<ApiResult<string>> ProcessVerificationsBatchAsync(List<VerifyFieldDto> verifications, string adminId, CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var currentTime = DateTime.UtcNow;

                // Extract user IDs and field names for EF-friendly querying
                var userIds = verifications.Select(v => v.UserId).Distinct().ToList();
                var fieldNames = verifications.Select(v => v.FieldName).Distinct().ToList();

                // Bulk load existing verification statuses with EF-friendly query
                var existingStatuses = await _context.VerificationStatuses
                    .Where(vs => userIds.Contains(vs.UserId) && fieldNames.Contains(vs.FieldName))
                    .ToListAsync(cancellationToken);

                // Create efficient lookup dictionary using composite key
                var existingStatusLookup = existingStatuses
                    .ToDictionary(vs => $"{vs.UserId}_{vs.FieldName}", vs => vs);

                var newStatuses = new List<VerificationStatus>();
                var updatedCount = 0;

                // Process verifications with optimized lookup
                foreach (var verification in verifications)
                {
                    var lookupKey = $"{verification.UserId}_{verification.FieldName}";

                    if (existingStatusLookup.TryGetValue(lookupKey, out var existingStatus))
                    {
                        // Update existing status only if values changed
                        if (existingStatus.IsVerified != verification.IsVerified ||
                            existingStatus.VerifiedByAdminId != adminId)
                        {
                            existingStatus.IsVerified = verification.IsVerified;
                            existingStatus.VerifiedByAdminId = adminId;
                            existingStatus.VerifiedDate = currentTime;
                            updatedCount++;
                        }
                    }
                    else
                    {
                        // Create new verification status
                        newStatuses.Add(new VerificationStatus
                        {
                            UserId = verification.UserId,
                            FieldName = verification.FieldName,
                            IsVerified = verification.IsVerified,
                            VerifiedByAdminId = adminId,
                            VerifiedDate = currentTime
                        });
                    }
                }

                // Bulk insert new statuses if any
                if (newStatuses.Any())
                {
                    await _context.VerificationStatuses.AddRangeAsync(newStatuses, cancellationToken);
                }

                // Save changes only if there are actual modifications
                var totalProcessed = updatedCount + newStatuses.Count;
                if (totalProcessed > 0)
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation(
                        "Admin {AdminId} processed {TotalCount} verification fields: {UpdatedCount} updated, {NewCount} created",
                        adminId, totalProcessed, updatedCount, newStatuses.Count);
                }
                else
                {
                    await transaction.CommitAsync(cancellationToken);
                    _logger.LogInformation("Admin {AdminId} verification request completed with no changes required", adminId);
                }

                return new ApiResult<string>
                {
                    Success = true,
                    Message = totalProcessed > 0
                        ? $"Successfully processed {totalProcessed} verification fields ({updatedCount} updated, {newStatuses.Count} created)"
                        : "Verification request completed - no changes were required",
                    Data = totalProcessed.ToString(),
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing verification batch for admin {AdminId}", adminId);
                await transaction.RollbackAsync(cancellationToken);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to process verification batch",
                    Errors = new[] { ex.Message },
                    StatusCode = "500"
                };
            }
        }



        /// <summary>
        /// Optimized version that returns a pre-computed list for better performance.
        /// Caches the verifiable fields list to avoid repeated allocations.
        /// </summary>
        /// <returns>List of verifiable field names</returns>
        private static readonly List<string> _cachedVerifiableFields = new List<string>
        {
            "PersonalEmail",
            "OfficialEmail",
            "PhoneNumber",
            "DateOfBirth",
            "PanNumber",
            "PermanentAddress",
            "CurrentAddress",
            "AlternatePhoneNumber",
            "BloodGroup",
            "MaritalStatus",
            "Education",
            "EmergencyContacts"
        };

        private static List<string> GetVerifiableFieldsOptimized()
        {
            return _cachedVerifiableFields;
        }




        private async Task GenerateEmployeeIdIfNeededAsync(Applicationuser appUser, IList<string> roles)
        {
            // Convert Role IDs to Role Names before comparison
            var roleNames = await _context.Roles
                .Where(r => roles.Contains(r.Id))
                .Select(r => r.Name)
                .ToListAsync();

            // Check if user has parent or guardian role (case-insensitive)
            var isParentOrGuardian = roleNames.Any(roleName =>
                string.Equals(roleName, "parent", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(roleName, "guardian", StringComparison.OrdinalIgnoreCase));

            // Skip EmployeeId generation for parents/guardians
            if (isParentOrGuardian)
            {
                _logger.LogDebug("Skipping EmployeeId generation for parent/guardian user: {Email}", appUser.Email);
                return;
            }

            _logger.LogDebug("Generating StaffId for user: {Email}, Roles: {Roles}",
                appUser.Email, string.Join(", ", roleNames));

            // AGGRESSIVE retry logic with duplicate detection - keep trying until success
            const int maxAttempts = 50; // Increased to 50 to handle out-of-sync scenarios
            const int baseDelayMs = 50;
            int attempt = 0;
            Exception? lastException = null;

            while (attempt < maxAttempts)
            {
                attempt++;
                try
                {
                    // Generate EmployeeId using EntityConfiguration for Employee type
                    var (prefix, number) = await _entityConfigurationRepository.GenerateCodeAsync(EntityTypeEnum.Employee);

                    // Store as string directly - no int parsing needed
                    var staffId = number;

                    // CRITICAL: Check if this StaffId already exists in database
                    var isDuplicate = await _context.Users
                        .AsNoTracking()
                        .AnyAsync(u => u.StaffId == staffId && !u.IsDeleted);

                    if (isDuplicate)
                    {
                        _logger.LogWarning(
                            "⚠️ StaffId {StaffId} already exists (counter out of sync). Attempt {Attempt}/{MaxAttempts}. Regenerating...",
                            staffId, attempt, maxAttempts);

                        // Don't delay on duplicate - immediately try next number
                        continue;
                    }

                    // Success - unique StaffId found
                    appUser.StaffPrefix = prefix;
                    appUser.StaffId = staffId;

                    if (attempt > 1)
                    {
                        _logger.LogInformation("✅ StaffId generated successfully after {Attempt} attempts: {StaffPrefix}{StaffId} for user: {Email}",
                            attempt, prefix, appUser.StaffId, appUser.Email);
                    }
                    else
                    {
                        _logger.LogDebug("✅ StaffId generated: {StaffPrefix}{StaffId} for user: {Email}",
                            prefix, appUser.StaffId, appUser.Email);
                    }

                    return; // Success - exit
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (attempt < maxAttempts)
                    {
                        // Exponential backoff with jitter for actual errors (not duplicates)
                        int delay = Math.Min(3000, (baseDelayMs * (int)Math.Pow(2, Math.Min(attempt - 1, 5)))) + Random.Shared.Next(0, 50);

                        _logger.LogWarning(ex,
                            "⚠️ StaffId generation attempt {Attempt}/{MaxAttempts} failed for user: {Email}. Retrying in {Delay}ms. Error: {Error}",
                            attempt, maxAttempts, appUser.Email, delay, ex.Message);

                        await Task.Delay(delay);
                    }
                }
            }

            // CRITICAL: All retries exhausted - MUST throw exception to prevent user creation without StaffId
            var errorMessage = $"CRITICAL: Failed to generate unique StaffId after {maxAttempts} attempts for user: {appUser.Email}";
            _logger.LogCritical(lastException,
                "🚨 {ErrorMessage}. User creation BLOCKED. Last error: {LastError}",
                errorMessage, lastException?.Message ?? "Unknown error");

            throw new InvalidOperationException(errorMessage, lastException);
        }

        /// <summary>
        /// Invalidates user-related cache entries for a specific school to ensure data consistency.
        /// Called after user creation, updates, or deletion to prevent stale cache data.
        /// </summary>
        /// <param name="schoolId">The school ID for which to invalidate cache entries</param>
        private void InvalidateUserCache(int schoolId)
        {
            try
            {
                // Clear all user cache entries for this school
                var cacheKeys = new[]
                {
                    $"Users_School_{schoolId}_All",
                    $"Users_School_{schoolId}_Active",
                    $"Users_School_{schoolId}_Inactive",
                    $"UserVerification_School_{schoolId}", // Add verification cache invalidation
                    $"TeachingStaff_School_{schoolId}", // Add teaching staff cache invalidation
                    $"NonTeachingStaff_School_{schoolId}" // Add non-teaching staff cache invalidation
                };

                foreach (var key in cacheKeys)
                {
                    _memoryCache.Remove(key);
                }

                _logger.LogDebug("Invalidated all user-related cache for SchoolId: {SchoolId}", schoolId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to invalidate user cache for SchoolId: {SchoolId}", schoolId);
                // Don't throw - cache invalidation failure shouldn't break the operation
            }
        }
        /// <summary>
        /// Validates that the email is not already taken by another user in the same school.
        /// </summary>
        /// <param name="email">Email to validate</param>
        /// <param name="currentUserId">Current user ID (for updates, null for creates)</param>
        /// <param name="schoolId">School ID to check within</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>ApiResult indicating if email is available</returns>
        private async Task<ApiResult<string>> ValidateEmailUniquenessAsync(string email, string? currentUserId, int schoolId, CancellationToken cancellationToken)
        {
            var existingUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower()
                                        && u.SchoolId == schoolId
                                        && !u.IsDeleted
                                        && (currentUserId == null || u.Id != currentUserId),
                                    cancellationToken);

            if (existingUser != null)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Email address is already in use by another user in this school",
                    StatusCode = "409"
                };
            }

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Validates that a phone number is unique within a school.
        /// Checks both PhoneNumber and Mobile fields to ensure no duplicate phone numbers exist.
        /// </summary>
        /// <param name="phoneNumber">Phone number to validate</param>
        /// <param name="currentUserId">Current user ID to exclude from check (for updates)</param>
        /// <param name="schoolId">School ID to check uniqueness within</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating if phone number is unique</returns>
        private async Task<ApiResult<string>> ValidatePhoneUniquenessAsync(string phoneNumber, string? currentUserId, int schoolId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return new ApiResult<string> { Success = true };

            var existingUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => (u.PhoneNumber == phoneNumber || u.Mobile == phoneNumber)
                                        && u.SchoolId == schoolId
                                        && !u.IsDeleted
                                        && (currentUserId == null || u.Id != currentUserId),
                                    cancellationToken);

            if (existingUser != null)
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Phone number is already in use by another user in this school",
                    StatusCode = "409"
                };
            }

            return new ApiResult<string> { Success = true };
        }

        #region BlukInsert private class
        /// <summary>
        /// Validates the uploaded Excel file format and size
        /// </summary>
        private ApiResult<string> ValidateImportFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new ApiResult<string> { Success = false, Message = "File is required", StatusCode = "400" };

            var allowedExtensions = new[] { ".xlsx", ".xls" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Only Excel files (.xlsx, .xls) are allowed",
                    StatusCode = "400"
                };

            const int maxFileSize = 10 * 1024 * 1024; // 10MB
            if (file.Length > maxFileSize)
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "File size cannot exceed 10MB",
                    StatusCode = "400"
                };

            return new ApiResult<string> { Success = true };
        }

        /// <summary>
        /// Parses users from Excel file with comprehensive error handling
        /// </summary>
        private async Task<(List<BulkUserImportDto> users, List<string> errors)> ParseUsersFromExcelAsync(
            IFormFile file, string correlationId, CancellationToken cancellationToken)
        {
            var users = new List<BulkUserImportDto>();
            var errors = new List<string>();

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream, cancellationToken);
                stream.Position = 0;

                using var package = new OfficeOpenXml.ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                {
                    errors.Add("No worksheet found in the Excel file");
                    return (users, errors);
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 2) // Header + at least one data row
                {
                    errors.Add("Excel file is empty or contains only headers");
                    return (users, errors);
                }

                _logger.LogDebug("[{CorrelationId}] Processing {RowCount} rows from Excel", correlationId, rowCount);

                // Expected columns (old format with 15 columns)
                var columnMapping = new Dictionary<string, int>
                {
                    ["FirstName"] = 1,
                    ["MiddleName"] = 2,
                    ["LastName"] = 3,
                    ["Email"] = 4,
                    ["PhoneNumber"] = 5,
                    ["DateOfBirth"] = 6,
                    ["Gender"] = 7,
                    ["DateOfJoining"] = 8,
                    ["DepartmentId"] = 9,
                    ["DesignationId"] = 10,
                    ["JobTitle"] = 11,
                    ["WorkLocation"] = 12,
                    ["EmployeeType"] = 13,
                    ["CompanyType"] = 14,
                    ["Roles"] = 15 // Comma-separated roles
                };

                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        var user = new BulkUserImportDto
                        {
                            RowNumber = row,
                            FirstName = worksheet.Cells[row, columnMapping["FirstName"]].Text.Trim(),
                            MiddleName = worksheet.Cells[row, columnMapping["MiddleName"]].Text.Trim(),
                            LastName = worksheet.Cells[row, columnMapping["LastName"]].Text.Trim(),
                            Email = worksheet.Cells[row, columnMapping["Email"]].Text.Trim(),
                            PhoneNumber = worksheet.Cells[row, columnMapping["PhoneNumber"]].Text.Trim(),
                            JobTitle = worksheet.Cells[row, columnMapping["JobTitle"]].Text.Trim(),
                            WorkLocation = worksheet.Cells[row, columnMapping["WorkLocation"]].Text.Trim()
                        };

                        // Parse DateOfBirth
                        if (DateTime.TryParse(worksheet.Cells[row, columnMapping["DateOfBirth"]].Text, out var dob))
                            user.DateOfBirth = dob;

                        // Parse DateOfJoining
                        if (DateTime.TryParse(worksheet.Cells[row, columnMapping["DateOfJoining"]].Text, out var doj))
                            user.DateOfJoining = doj;

                        // Parse Gender (0=Male, 1=Female, 2=Others)
                        var genderText = worksheet.Cells[row, columnMapping["Gender"]].Text.Trim();
                        if (int.TryParse(genderText, out var genderInt))
                        {
                            user.Gender = (Gender)genderInt;
                        }
                        else if (Enum.TryParse<Gender>(genderText, true, out var gender))
                        {
                            user.Gender = gender;
                        }

                        // Parse DepartmentId
                        if (int.TryParse(worksheet.Cells[row, columnMapping["DepartmentId"]].Text, out var deptId))
                            user.DepartmentId = deptId;

                        // Parse DesignationId (REQUIRED)
                        if (int.TryParse(worksheet.Cells[row, columnMapping["DesignationId"]].Text, out var desigId))
                            user.DesignationId = desigId;

                        // Parse EmployeeType (REQUIRED enum)
                        var empTypeText = worksheet.Cells[row, columnMapping["EmployeeType"]].Text.Trim();
                        if (Enum.TryParse<JobType>(empTypeText, true, out var empType))
                            user.EmployeeType = empType;

                        // Parse CompanyType
                        var compTypeText = worksheet.Cells[row, columnMapping["CompanyType"]].Text.Trim();
                        if (Enum.TryParse<CompanyType>(compTypeText, true, out var compType))
                            user.CompanyType = compType;

                        // Parse Roles (comma-separated RoleIds - REQUIRED)
                        var rolesText = worksheet.Cells[row, columnMapping["Roles"]].Text.Trim();
                        if (!string.IsNullOrEmpty(rolesText))
                        {
                            user.Roles = rolesText.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(r => r.Trim())
                                .ToList();
                        }

                        users.Add(user);
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Row {row}: Error parsing data - {ex.Message}");
                        _logger.LogWarning("[{CorrelationId}] Error parsing row {Row}: {Message}",
                            correlationId, row, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Error reading Excel file: {ex.Message}");
                _logger.LogError(ex, "[{CorrelationId}] Error reading Excel file", correlationId);
            }

            return (users, errors);
        }
        /// <summary>
        /// Pre-fetches lookup data to avoid N+1 queries
        /// </summary>
        private async Task<LookupDataCache> PreFetchLookupDataAsync(
            int schoolId, List<BulkUserImportDto> users, CancellationToken cancellationToken)
        {
            var departmentIds = users.Where(u => u.DepartmentId.HasValue).Select(u => u.DepartmentId!.Value).Distinct().ToList();
            var designationIds = users.Where(u => u.DesignationId.HasValue).Select(u => u.DesignationId!.Value).Distinct().ToList();
            var allRoles = users.SelectMany(u => u.Roles ?? new List<string>()).Distinct().ToList();

            var departments = await _context.Departments
                .AsNoTracking()
                .Where(d => departmentIds.Contains(d.Id) && d.schoolId == schoolId)
                .ToDictionaryAsync(d => d.Id, cancellationToken);

            var designations = await _context.Designations
                .AsNoTracking()
                .Where(d => designationIds.Contains(d.DesignationId) && d.schoolid == schoolId)
                .ToDictionaryAsync(d => d.DesignationId, cancellationToken);

            var roles = await _context.Roles
                .AsNoTracking()
                .Where(r => r.Name != null && allRoles.Contains(r.Name))
                .ToDictionaryAsync(r => r.Name!, StringComparer.OrdinalIgnoreCase, cancellationToken);

            // Fetch existing emails and phone numbers for duplicate detection
            var emails = users.Select(u => u.Email.ToLower()).ToList();
            var phones = users.Select(u => u.PhoneNumber).ToList();

            var existingEmails = await _context.Users
                .AsNoTracking()
                .Where(u => emails.Contains(u.Email.ToLower()) && u.SchoolId == schoolId && !u.IsDeleted)
                .Select(u => u.Email.ToLower())
                .ToListAsync(cancellationToken);

            var existingPhones = await _context.Users
                .AsNoTracking()
                .Where(u => phones.Contains(u.PhoneNumber) && u.SchoolId == schoolId && !u.IsDeleted)
                .Select(u => u.PhoneNumber)
                .ToListAsync(cancellationToken);

            return new LookupDataCache
            {
                Departments = departments,
                Designations = designations,
                Roles = roles,
                ExistingEmails = existingEmails.ToHashSet(),
                ExistingPhones = existingPhones.ToHashSet()
            };
        }
        /// <summary>
        /// Validates users in batches for better performance
        /// </summary>
        private async Task<(List<BulkUserImportDto> validUsers, List<string> errors)> ValidateUsersInBatchAsync(
            List<BulkUserImportDto> users, int schoolId, LookupDataCache lookupData,
            string correlationId, ApplicationDbContext context, CancellationToken cancellationToken)
        {
            var validUsers = new List<BulkUserImportDto>();
            var errors = new List<string>();

            foreach (var user in users)
            {
                var userErrors = new List<string>();

                // Required field validation
                if (string.IsNullOrWhiteSpace(user.FirstName))
                    userErrors.Add("FirstName is required");
                if (string.IsNullOrWhiteSpace(user.LastName))
                    userErrors.Add("LastName is required");
                if (string.IsNullOrWhiteSpace(user.Email))
                    userErrors.Add("EmailAddress is required");
                if (string.IsNullOrWhiteSpace(user.PhoneNumber))
                    userErrors.Add("PhoneNumber is required");
                if (user.DateOfBirth == default)
                    userErrors.Add("DateOfBirth is required");
                if (!user.Gender.HasValue)
                    userErrors.Add("Gender is required (0=Male, 1=Female, 2=Others)");
                if (user.DateOfJoining == default)
                    userErrors.Add("DateOfJoining is required");
                if (!user.DesignationId.HasValue)
                    userErrors.Add("DesignationId is required");
                if (string.IsNullOrWhiteSpace(user.JobTitle))
                    userErrors.Add("JobTitle is required");
                if (!user.EmployeeType.HasValue)
                    userErrors.Add("EmployeeType is required");
                if (user.Roles == null || !user.Roles.Any())
                    userErrors.Add("At least one role is required");

                // Email format validation
                if (!string.IsNullOrWhiteSpace(user.Email) && !new EmailAddressAttribute().IsValid(user.Email))
                    userErrors.Add("Invalid email format");

                // Phone format validation
                if (!string.IsNullOrWhiteSpace(user.PhoneNumber) && user.PhoneNumber.Length < 10)
                    userErrors.Add("Phone number must be at least 10 characters");

                // Age validation
                if (user.DateOfBirth != default)
                {
                    var age = DateTime.Today.Year - user.DateOfBirth.Year;
                    if (user.DateOfBirth > DateTime.Today.AddYears(-age)) age--;
                    if (age < 18 || age > 90)
                        userErrors.Add("User must be between 18 and 90 years old");
                }

                // Date of joining validation
                if (user.DateOfJoining != default)
                {
                    if (user.DateOfJoining > DateTime.Today)
                        userErrors.Add("Date of joining cannot be in the future");
                    if (user.DateOfJoining < DateTime.Today.AddYears(-90))
                        userErrors.Add("Date of joining cannot be more than 90 years ago");
                }

                // Duplicate detection
                if (!string.IsNullOrWhiteSpace(user.Email) && lookupData.ExistingEmails.Contains(user.Email.ToLower()))
                    userErrors.Add($"Email '{user.Email}' already exists in the system");

                if (!string.IsNullOrWhiteSpace(user.PhoneNumber) && lookupData.ExistingPhones.Contains(user.PhoneNumber))
                    userErrors.Add($"Phone number '{user.PhoneNumber}' already exists in the system");

                // Department validation (optional but if provided must exist)
                if (user.DepartmentId.HasValue && !lookupData.Departments.ContainsKey(user.DepartmentId.Value))
                    userErrors.Add($"Department ID {user.DepartmentId.Value} not found");

                // Designation validation (REQUIRED)
                if (user.DesignationId.HasValue && !lookupData.Designations.ContainsKey(user.DesignationId.Value))
                    userErrors.Add($"Designation ID {user.DesignationId.Value} not found");

                // Roles validation
                if (user.Roles != null && user.Roles.Any())
                {
                    var invalidRoles = user.Roles.Where(r => !lookupData.Roles.ContainsKey(r)).ToList();
                    if (invalidRoles.Any())
                        userErrors.Add($"Invalid roles: {string.Join(", ", invalidRoles)}");
                }

                if (userErrors.Any())
                {
                    errors.Add($"Row {user.RowNumber}: {string.Join("; ", userErrors)}");
                }
                else
                {
                    validUsers.Add(user);
                    // Add to lookup data to prevent duplicates within the same import
                    lookupData.ExistingEmails.Add(user.Email.ToLower());
                    lookupData.ExistingPhones.Add(user.PhoneNumber);
                }
            }

            return (validUsers, errors);
        }

        /// <summary>
        /// Imports users in optimized batches with parallel email sending
        /// </summary>
        private async Task<BulkImportResult> ImportUsersInBatchesAsync(
            List<BulkUserImportDto> validUsers, School school, LookupDataCache lookupData,
            string correlationId, CancellationToken cancellationToken)
        {
            const int batchSize = 100; // Process 100 users at a time
            var result = new BulkImportResult();

            var batches = validUsers
                .Select((user, index) => new { user, index })
                .GroupBy(x => x.index / batchSize)
                .Select(g => g.Select(x => x.user).ToList())
                .ToList();

            _logger.LogInformation("[{CorrelationId}] Processing {BatchCount} batches of users",
                correlationId, batches.Count);

            for (int i = 0; i < batches.Count; i++)
            {
                var batch = batches[i];
                _logger.LogDebug("[{CorrelationId}] Processing batch {Current}/{Total} ({Count} users)",
                    correlationId, i + 1, batches.Count, batch.Count);

                using var transaction = await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable, cancellationToken);

                try
                {
                    var batchResult = await ProcessUserBatchAsync(
                        batch, school.Id, lookupData, correlationId, cancellationToken);

                    result.SuccessCount += batchResult.SuccessCount;
                    result.FailedCount += batchResult.FailedCount;
                    result.FailedUsers.AddRange(batchResult.FailedUsers);

                    await transaction.CommitAsync(cancellationToken);

                    // Send emails in parallel for successful users (outside transaction)
                    var emailTasks = batchResult.SuccessfulUsers.Select(userInfo =>
                        SendWelcomeEmailInBackgroundAsync(userInfo.User, userInfo.Password, school, correlationId)
                    ).ToList();

                    // Wait for all emails with timeout
                    var completedTasks = await Task.WhenAll(emailTasks.Select(t =>
                        Task.WhenAny(t, Task.Delay(TimeSpan.FromSeconds(30), cancellationToken))
                    ));

                    result.EmailsSent += emailTasks.Count(t => t.IsCompletedSuccessfully);

                    _logger.LogInformation(
                        "[{CorrelationId}] Batch {Current}/{Total} completed - Success: {Success}, Failed: {Failed}, Emails: {Emails}",
                        correlationId, i + 1, batches.Count, batchResult.SuccessCount,
                        batchResult.FailedCount, result.EmailsSent);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    _logger.LogError(ex, "[{CorrelationId}] Batch {Current}/{Total} failed completely",
                        correlationId, i + 1, batches.Count);

                    result.FailedCount += batch.Count;
                    result.FailedUsers.AddRange(batch.Select(u =>
                        $"Row {u.RowNumber}: Batch processing failed - {ex.Message}"));
                }
            }

            return result;
        }

        /// <summary>
        /// Processes a single batch of users
        /// </summary>
        private async Task<BatchProcessResult> ProcessUserBatchAsync(
            List<BulkUserImportDto> batch, int schoolId, LookupDataCache lookupData,
            string correlationId, CancellationToken cancellationToken)
        {
            var result = new BatchProcessResult();

            foreach (var userDto in batch)
            {
                try
                {
                    // Generate password
                    var password = PasswordGenerator.GeneratePassword();

                    // Map to ApplicationUser
                    var appUser = new Applicationuser
                    {
                        SchoolId = schoolId,
                        UserName = userDto.Email,
                        Email = userDto.Email,
                        PhoneNumber = userDto.PhoneNumber,
                        FirstName = userDto.FirstName,
                        MiddleName = userDto.MiddleName,
                        LastName = userDto.LastName,
                        DOB = DateOnly.FromDateTime(userDto.DateOfBirth),
                        Gender = userDto.Gender.GetValueOrDefault(),  // Safe because validation ensures it's not null
                        DateOfJoin = DateOnly.FromDateTime(userDto.DateOfJoining),
                        JobTitle = userDto.JobTitle,
                        WorkLocation = userDto.WorkLocation,
                        CompanyType = userDto.CompanyType,
                        EmployeeType = userDto.EmployeeType,
                        DepartmentId = userDto.DepartmentId,
                        DesignationId = userDto.DesignationId,
                        CreatedDate = DateTime.UtcNow,
                        lastUpdatedDate = DateTime.UtcNow,
                        Status = UserStatus.Onboarding,
                        IsFirstLogin = true,
                        IsDeleted = false
                    };

                    // Generate EmployeeId for non-parent users
                    var isParentOrGuardian = userDto.Roles.Any(role =>
                        string.Equals(role, "parent", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(role, "guardian", StringComparison.OrdinalIgnoreCase));

                    if (!isParentOrGuardian)
                    {
                        var (prefix, number) = await _entityConfigurationRepository.GenerateCodeAsync(EntityTypeEnum.Employee);
                        if (int.TryParse(number, out int staffIdValue))
                        {
                            appUser.StaffPrefix = prefix;
                            appUser.StaffId = staffIdValue.ToString();
                        }
                    }

                    // Create user
                    var createResult = await _userManager.CreateAsync(appUser, password);
                    if (!createResult.Succeeded)
                    {
                        var errorMsg = string.Join("; ", createResult.Errors.Select(e => e.Description));
                        result.FailedCount++;
                        result.FailedUsers.Add($"Row {userDto.RowNumber}: {errorMsg}");
                        continue;
                    }

                    // Assign roles
                    foreach (var roleName in userDto.Roles)
                    {
                        if (lookupData.Roles.TryGetValue(roleName, out var role))
                        {
                            await _userManager.AddToRoleAsync(appUser, role.Name);
                        }
                    }

                    result.SuccessCount++;
                    result.SuccessfulUsers.Add(new UserCreationInfo
                    {
                        User = appUser,
                        Password = password
                    });

                    _logger.LogDebug("[{CorrelationId}] User created - Row: {Row}, Email: {Email}, StaffId: {StaffId}",
                        correlationId, userDto.RowNumber, appUser.Email, appUser.StaffId);
                }
                catch (Exception ex)
                {
                    result.FailedCount++;
                    result.FailedUsers.Add($"Row {userDto.RowNumber}: {ex.Message}");

                    _logger.LogError(ex, "[{CorrelationId}] Failed to create user - Row: {Row}, Email: {Email}",
                        correlationId, userDto.RowNumber, userDto.Email);
                }
            }

            return result;
        }
        /// <summary>
        /// Sends welcome email asynchronously without blocking
        /// </summary>
        private async Task SendWelcomeEmailInBackgroundAsync(
            Applicationuser user, string password, School school, string correlationId)
        {
            try
            {
                var emailResult = await _welcomemail.SendWelcomeEmailAsync(user, school, password);

                if (!emailResult.success)
                {
                    _logger.LogWarning("[{CorrelationId}] Failed to send welcome email - UserId: {UserId}, Email: {Email}, Reason: {Reason}",
                        correlationId, user.Id, user.Email, emailResult.message);
                }
                else
                {
                    _logger.LogDebug("[{CorrelationId}] Welcome email sent - UserId: {UserId}, Email: {Email}",
                        correlationId, user.Id, user.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{CorrelationId}] Exception sending welcome email - UserId: {UserId}, Email: {Email}",
                    correlationId, user.Id, user.Email);
            }
        }
        /// <summary>
        /// Processes the bulk import in the background with full validation and optimization.
        /// This method runs asynchronously after ImportUsersAsync returns to the caller.
        /// Creates a new DI scope to get fresh DbContext and UserManager instances.
        /// </summary>
        private async Task ProcessImportInBackgroundAsync(byte[] fileBytes, string fileName, int schoolId, string jobId, CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var correlationId = jobId[..8];

            _logger.LogInformation("[{CorrelationId}] Starting background import processing - SchoolId: {SchoolId}",
                correlationId, schoolId);

            // Create a new scope to get fresh DbContext and dependencies
            using var scope = _serviceProvider.CreateScope();
            var scopedContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var scopedUserManager = scope.ServiceProvider.GetRequiredService<UserManager<Applicationuser>>();
            var scopedWelcomemail = scope.ServiceProvider.GetRequiredService<Welcomemail>();
            var scopedEntityConfigRepo = scope.ServiceProvider.GetRequiredService<IEntityConfigurationRepository>();

            try
            {
                // Set EPPlus license context
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                // Parse Excel file
                var (users, parseErrors) = await ParseUsersFromBytesAsync(fileBytes, fileName, correlationId, cancellationToken);

                if (parseErrors.Any() || !users.Any())
                {
                    _logger.LogWarning("[{CorrelationId}] Import failed - ParseErrors: {ErrorCount}, Users: {UserCount}",
                        correlationId, parseErrors.Count, users.Count);
                    // TODO: Update job status in database/cache
                    return;
                }

                _logger.LogInformation("[{CorrelationId}] Parsed {Count} users from Excel", correlationId, users.Count);

                // Get school details using scoped context
                var school = await scopedContext.Schools
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);

                if (school == null)
                {
                    _logger.LogError("[{CorrelationId}] School not found: {SchoolId}", correlationId, schoolId);
                    return;
                }

                // Pre-fetch lookup data using scoped context
                var lookupData = await PreFetchLookupDataOptimizedAsync(schoolId, users, correlationId, scopedContext, cancellationToken);

                // Validate users using scoped context
                var (validUsers, validationErrors) = await ValidateUsersInBatchAsync(
                    users, schoolId, lookupData, correlationId, scopedContext, cancellationToken);

                if (!validUsers.Any())
                {
                    _logger.LogWarning("[{CorrelationId}] ❌ No valid users after validation - All {Total} records failed validation",
                        correlationId, users.Count);

                    // Log all validation errors for troubleshooting
                    _logger.LogError("[{CorrelationId}] Validation errors: {Errors}",
                        correlationId, string.Join(" | ", validationErrors.Take(10))); // Log first 10 errors

                    // TODO: Store validation errors in database/cache for user to retrieve via jobId
                    // Example: await _cache.SetAsync($"import_job_{jobId}", new { Status = "Failed", Errors = validationErrors });

                    return;
                }

                _logger.LogInformation("[{CorrelationId}] Validated {Count} users", correlationId, validUsers.Count);

                // Import users in optimized batches using scoped services
                var importResult = await ImportUsersInBatchesOptimizedAsync(
                    validUsers, school, lookupData, correlationId, scopedContext, scopedUserManager, scopedWelcomemail, scopedEntityConfigRepo, cancellationToken);

                stopwatch.Stop();

                _logger.LogInformation(
                    "[{CorrelationId}] ✅ Background import completed - Total: {Total}, Success: {Success}, " +
                    "Failed: {Failed}, Emails: {Emails}, Duration: {Duration}ms",
                    correlationId, users.Count, importResult.SuccessCount, importResult.FailedCount,
                    importResult.EmailsSent, stopwatch.ElapsedMilliseconds);

                // TODO: Update final job status in database/cache
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "[{CorrelationId}] ❌ Background import failed after {Duration}ms",
                    correlationId, stopwatch.ElapsedMilliseconds);
                // TODO: Update job status as failed in database/cache
            }
        }

        /// <summary>
        /// Quick validation of file structure before queueing job (< 100ms)
        /// Only checks if file is readable and has required columns
        /// </summary>
        private async Task<(bool isValid, List<string> errors)> QuickValidateFileStructureAsync(
            byte[] fileBytes, string fileName, string correlationId, CancellationToken cancellationToken)
        {
            var errors = new List<string>();

            try
            {
                using var stream = new MemoryStream(fileBytes);
                using var package = new OfficeOpenXml.ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                {
                    errors.Add("No worksheet found in the Excel file");
                    return (false, errors);
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 2)
                {
                    errors.Add("Excel file is empty or contains only headers");
                    return (false, errors);
                }

                // Check for required columns (header row) - Support old format with 15 columns
                // Old format: FirstName, MiddleName, LastName, Email, PhoneNumber, DateOfBirth, Gender, DateOfJoining, DepartmentId, DesignationId, JobTitle, WorkLocation, EmployeeType, CompanyType, Roles
                var requiredColumns = new Dictionary<int, string>
                {
                    [1] = "FirstName",
                    [3] = "LastName",
                    [4] = "Email",
                    [5] = "PhoneNumber",
                    [6] = "DateOfBirth",
                    [7] = "Gender",
                    [8] = "DateOfJoining",
                    [10] = "DesignationId",
                    [11] = "JobTitle",
                    [13] = "EmployeeType",
                    [15] = "Roles"
                };

                var missingColumns = new List<string>();
                foreach (var (colIndex, colName) in requiredColumns)
                {
                    var cellValue = worksheet.Cells[1, colIndex].Value?.ToString()?.Trim();
                    if (string.IsNullOrEmpty(cellValue))
                    {
                        missingColumns.Add($"{colName} (Column {colIndex})");
                    }
                }

                if (missingColumns.Any())
                {
                    errors.Add($"Missing required columns: {string.Join(", ", missingColumns)}");
                    return (false, errors);
                }

                // Check if file has too many rows (> 1000)
                const int maxRows = 1000;
                if (rowCount > maxRows + 1) // +1 for header
                {
                    errors.Add($"File contains {rowCount - 1} rows. Maximum allowed is {maxRows} rows per import.");
                    return (false, errors);
                }

                // ✅ Quick sample validation (check first 5 rows for obvious errors)
                var sampleRowsToCheck = Math.Min(5, rowCount - 1);
                var sampleErrors = new List<string>();

                for (int row = 2; row <= sampleRowsToCheck + 1; row++)
                {
                    var rowErrors = new List<string>();

                    // Check if required fields have values (old format columns)
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Text))
                        rowErrors.Add("FirstName is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 3].Text))
                        rowErrors.Add("LastName is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 4].Text))
                        rowErrors.Add("Email is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 5].Text))
                        rowErrors.Add("PhoneNumber is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 6].Text))
                        rowErrors.Add("DateOfBirth is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 7].Text))
                        rowErrors.Add("Gender is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 8].Text))
                        rowErrors.Add("DateOfJoining is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 10].Text))
                        rowErrors.Add("DesignationId is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 11].Text))
                        rowErrors.Add("JobTitle is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 13].Text))
                        rowErrors.Add("EmployeeType is empty");
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 15].Text))
                        rowErrors.Add("Roles is empty");

                    if (rowErrors.Any())
                    {
                        sampleErrors.Add($"Row {row}: {string.Join(", ", rowErrors)}");
                    }
                }

                if (sampleErrors.Any())
                {
                    errors.Add("Data validation errors found in first few rows:");
                    errors.AddRange(sampleErrors);
                    errors.Add("Please fix these errors and try again. Note: All rows will be validated during import.");
                    return (false, errors);
                }

                _logger.LogDebug("[{CorrelationId}] Quick validation passed - {RowCount} rows found",
                    correlationId, rowCount - 1);

                return (true, errors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{CorrelationId}] Quick validation failed", correlationId);
                errors.Add($"Failed to read Excel file: {ex.Message}");
                return (false, errors);
            }
        }

        /// <summary>
        /// Parses users from byte array (already in memory) for faster processing
        /// </summary>
        private async Task<(List<BulkUserImportDto> users, List<string> errors)> ParseUsersFromBytesAsync(
            byte[] fileBytes, string fileName, string correlationId, CancellationToken cancellationToken)
        {
            var users = new List<BulkUserImportDto>();
            var errors = new List<string>();

            try
            {
                using var stream = new MemoryStream(fileBytes);
                using var package = new OfficeOpenXml.ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                {
                    errors.Add("No worksheet found");
                    return (users, errors);
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 2)
                {
                    errors.Add("Excel file is empty");
                    return (users, errors);
                }

                // Column mapping (old format with 15 columns)
                var colMap = new Dictionary<string, int>
                {
                    ["FirstName"] = 1,
                    ["MiddleName"] = 2,
                    ["LastName"] = 3,
                    ["Email"] = 4,
                    ["PhoneNumber"] = 5,
                    ["DateOfBirth"] = 6,
                    ["Gender"] = 7,
                    ["DateOfJoining"] = 8,
                    ["DepartmentId"] = 9,
                    ["DesignationId"] = 10,
                    ["JobTitle"] = 11,
                    ["WorkLocation"] = 12,
                    ["EmployeeType"] = 13,
                    ["CompanyType"] = 14,
                    ["Roles"] = 15
                };

                // Parallel processing for large files
                var tasks = new List<Task<BulkUserImportDto?>>();

                for (int row = 2; row <= rowCount; row++)
                {
                    var currentRow = row;
                    tasks.Add(Task.Run(() => ParseRowAsync(worksheet, currentRow, colMap, correlationId), cancellationToken));
                }

                var results = await Task.WhenAll(tasks);
                users.AddRange(results.Where(u => u != null)!);

                _logger.LogDebug("[{CorrelationId}] Parsed {Count}/{Total} users successfully",
                    correlationId, users.Count, rowCount - 1);
            }
            catch (Exception ex)
            {
                errors.Add($"Error reading Excel: {ex.Message}");
                _logger.LogError(ex, "[{CorrelationId}] Excel parsing failed", correlationId);
            }

            return (users, errors);
        }

        /// <summary>
        /// Parses a single row from the Excel worksheet
        /// </summary>
        private BulkUserImportDto? ParseRowAsync(OfficeOpenXml.ExcelWorksheet worksheet, int row,
            Dictionary<string, int> colMap, string correlationId)
        {
            try
            {
                var user = new BulkUserImportDto
                {
                    RowNumber = row,
                    FirstName = worksheet.Cells[row, colMap["FirstName"]].Text.Trim(),
                    MiddleName = worksheet.Cells[row, colMap["MiddleName"]].Text.Trim(),
                    LastName = worksheet.Cells[row, colMap["LastName"]].Text.Trim(),
                    Email = worksheet.Cells[row, colMap["Email"]].Text.Trim(),
                    PhoneNumber = worksheet.Cells[row, colMap["PhoneNumber"]].Text.Trim(),
                    JobTitle = worksheet.Cells[row, colMap["JobTitle"]].Text.Trim(),
                    WorkLocation = worksheet.Cells[row, colMap["WorkLocation"]].Text.Trim()
                };

                // Parse dates
                if (DateTime.TryParse(worksheet.Cells[row, colMap["DateOfBirth"]].Text,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var dob))
                    user.DateOfBirth = dob;

                if (DateTime.TryParse(worksheet.Cells[row, colMap["DateOfJoining"]].Text,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var doj))
                    user.DateOfJoining = doj;

                // Parse Gender (0=Male, 1=Female, 2=Others)
                var genderText = worksheet.Cells[row, colMap["Gender"]].Text.Trim();
                if (int.TryParse(genderText, out var genderInt))
                {
                    user.Gender = (Gender)genderInt;
                }
                else if (Enum.TryParse<Gender>(genderText, true, out var gender))
                {
                    user.Gender = gender;
                }

                // Parse DepartmentId
                if (int.TryParse(worksheet.Cells[row, colMap["DepartmentId"]].Text, out var deptId))
                    user.DepartmentId = deptId;

                // Parse DesignationId (REQUIRED)
                if (int.TryParse(worksheet.Cells[row, colMap["DesignationId"]].Text, out var desigId))
                    user.DesignationId = desigId;

                // Parse EmployeeType (REQUIRED)
                if (Enum.TryParse<JobType>(worksheet.Cells[row, colMap["EmployeeType"]].Text.Trim(), true, out var empType))
                    user.EmployeeType = empType;

                // Parse CompanyType
                if (Enum.TryParse<CompanyType>(worksheet.Cells[row, colMap["CompanyType"]].Text.Trim(), true, out var compType))
                    user.CompanyType = compType;

                // Parse roles (REQUIRED - comma-separated RoleIds)
                var rolesText = worksheet.Cells[row, colMap["Roles"]].Text.Trim();
                if (!string.IsNullOrEmpty(rolesText))
                {
                    user.Roles = rolesText.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(r => r.Trim())
                        .ToList();
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("[{CorrelationId}] Failed to parse row {Row}: {Message}",
                    correlationId, row, ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Optimized lookup data prefetch with reduced queries
        /// </summary>
        private async Task<LookupDataCache> PreFetchLookupDataOptimizedAsync(
            int schoolId, List<BulkUserImportDto> users, string correlationId, ApplicationDbContext context, CancellationToken cancellationToken)
        {
            var departmentIds = users.Where(u => u.DepartmentId.HasValue).Select(u => u.DepartmentId!.Value).Distinct().ToList();
            var designationIds = users.Where(u => u.DesignationId.HasValue).Select(u => u.DesignationId!.Value).Distinct().ToList();
            var allRoles = users.SelectMany(u => u.Roles ?? new List<string>()).Distinct().ToList();
            var emails = users.Select(u => u.Email.ToLower()).ToList();
            var phones = users.Select(u => u.PhoneNumber).ToList();

            // Sequential data fetching to avoid DbContext concurrency issues
            var departments = await context.Departments
                .AsNoTracking()
                .Where(d => departmentIds.Contains(d.Id) && d.schoolId == schoolId)
                .ToDictionaryAsync(d => d.Id, cancellationToken);

            var designations = await context.Designations
                .AsNoTracking()
                .Where(d => designationIds.Contains(d.DesignationId) && d.schoolid == schoolId)
                .ToDictionaryAsync(d => d.DesignationId, cancellationToken);

            // Roles are GUIDs (as strings), so we need to lookup by Id not Name
            var rolesList = await context.Roles
                .AsNoTracking()
                .Where(r => allRoles.Contains(r.Id))
                .ToListAsync(cancellationToken);

            var existingEmails = await context.Users
                .AsNoTracking()
                .Where(u => emails.Contains(u.Email.ToLower()) && u.SchoolId == schoolId && !u.IsDeleted)
                .Select(u => u.Email.ToLower())
                .ToListAsync(cancellationToken);

            var existingPhones = await context.Users
                .AsNoTracking()
                .Where(u => phones.Contains(u.PhoneNumber) && u.SchoolId == schoolId && !u.IsDeleted)
                .Select(u => u.PhoneNumber)
                .ToListAsync(cancellationToken);

            return new LookupDataCache
            {
                Departments = departments,
                Designations = designations,
                Roles = rolesList.ToDictionary(r => r.Id, StringComparer.OrdinalIgnoreCase),
                ExistingEmails = existingEmails.ToHashSet(),
                ExistingPhones = existingPhones.ToHashSet()
            };
        }

        /// <summary>
        /// Optimized batch import with improved email sending and error handling
        /// </summary>
        private async Task<BulkImportResult> ImportUsersInBatchesOptimizedAsync(
            List<BulkUserImportDto> validUsers, School school, LookupDataCache lookupData,
            string correlationId, ApplicationDbContext context, UserManager<Applicationuser> userManager,
            Welcomemail welcomemail, IEntityConfigurationRepository entityConfigRepo, CancellationToken cancellationToken)
        {
            const int batchSize = 25; // Smaller batches for better error isolation
            var result = new BulkImportResult();
            int emailsSentCounter = 0; // Local counter for email tracking

            var batches = validUsers
                .Select((user, index) => new { user, index })
                .GroupBy(x => x.index / batchSize)
                .Select(g => g.Select(x => x.user).ToList())
                .ToList();

            _logger.LogInformation("[{CorrelationId}] Processing {BatchCount} batches of {BatchSize} users each",
                correlationId, batches.Count, batchSize);

            for (int batchIndex = 0; batchIndex < batches.Count; batchIndex++)
            {
                var batch = batches[batchIndex];
                _logger.LogInformation("[{CorrelationId}] Processing batch {BatchIndex}/{TotalBatches} with {UserCount} users",
                    correlationId, batchIndex + 1, batches.Count, batch.Count);

                // Process each batch in a transaction
                using var transaction = await context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted, cancellationToken);

                try
                {
                    var batchResult = await ProcessUserBatchOptimizedAsync(
                        batch, school.Id, lookupData, correlationId, context, userManager, entityConfigRepo, cancellationToken);

                    // Only commit if we have successful users
                    if (batchResult.SuccessCount > 0)
                    {
                        await transaction.CommitAsync(cancellationToken);

                        _logger.LogInformation("[{CorrelationId}] ✅ Batch {BatchIndex} committed - Success: {Success}, Failed: {Failed}",
                            correlationId, batchIndex + 1, batchResult.SuccessCount, batchResult.FailedCount);

                        // Send welcome emails for successfully created users
                        var emailTasks = batchResult.SuccessfulUsers.Select(async userInfo =>
                        {
                            try
                            {
                                await welcomemail.SendWelcomeEmailAsync(userInfo.User, school, userInfo.Password);
                                System.Threading.Interlocked.Increment(ref emailsSentCounter);

                                _logger.LogDebug("[{CorrelationId}] Welcome email sent to {Email}",
                                    correlationId, userInfo.User.Email);
                            }
                            catch (Exception emailEx)
                            {
                                _logger.LogWarning(emailEx, "[{CorrelationId}] Failed to send welcome email to {Email}",
                                    correlationId, userInfo.User.Email);
                            }
                        });

                        // Wait for all email sending tasks to complete
                        await Task.WhenAll(emailTasks);
                    }
                    else
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        _logger.LogWarning("[{CorrelationId}] ❌ Batch {BatchIndex} rolled back - no successful users",
                            correlationId, batchIndex + 1);
                    }

                    result.SuccessCount += batchResult.SuccessCount;
                    result.FailedCount += batchResult.FailedCount;
                    result.FailedUsers.AddRange(batchResult.FailedUsers);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(ex, "[{CorrelationId}] ❌ Batch {BatchIndex} processing failed, rolling back",
                        correlationId, batchIndex + 1);

                    result.FailedCount += batch.Count;
                    result.FailedUsers.Add($"Batch {batchIndex + 1} failed: {ex.Message}. All {batch.Count} users in this batch were not processed.");
                }
            }

            result.EmailsSent = emailsSentCounter;
            return result;
        }

        /// <summary>
        /// Optimized batch processing with minimal overhead
        /// </summary>
        private async Task<BatchProcessResult> ProcessUserBatchOptimizedAsync(
            List<BulkUserImportDto> batch, int schoolId, LookupDataCache lookupData,
            string correlationId, ApplicationDbContext context, UserManager<Applicationuser> userManager,
            IEntityConfigurationRepository entityConfigRepo, CancellationToken cancellationToken)
        {
            var result = new BatchProcessResult();

            // Get last used StaffId for sequencing (works with string)
            var lastStaffId = await context.Users
                .Where(u => !string.IsNullOrEmpty(u.StaffId) && !u.IsDeleted)
                .OrderByDescending(u => u.CreatedDate)
                .Select(u => u.StaffId)
                .FirstOrDefaultAsync(cancellationToken);

            _logger.LogDebug("[{CorrelationId}] Last used StaffId: {LastStaffId}", correlationId, lastStaffId ?? "None");

            foreach (var userDto in batch)
            {
                try
                {
                    var password = PasswordGenerator.GeneratePassword();

                    var appUser = new Applicationuser
                    {
                        SchoolId = schoolId,
                        UserName = userDto.Email,
                        Email = userDto.Email,
                        PhoneNumber = userDto.PhoneNumber,
                        FirstName = userDto.FirstName,
                        MiddleName = userDto.MiddleName,
                        LastName = userDto.LastName,
                        DOB = DateOnly.FromDateTime(userDto.DateOfBirth),
                        Gender = userDto.Gender.GetValueOrDefault(),  // Safe because validation ensures it's not null
                        DateOfJoin = DateOnly.FromDateTime(userDto.DateOfJoining),
                        JobTitle = userDto.JobTitle,
                        WorkLocation = userDto.WorkLocation,
                        CompanyType = userDto.CompanyType,
                        EmployeeType = userDto.EmployeeType,
                        DepartmentId = userDto.DepartmentId,
                        DesignationId = userDto.DesignationId,
                        CreatedDate = DateTime.UtcNow,
                        lastUpdatedDate = DateTime.UtcNow,
                        Status = UserStatus.Onboarding,
                        IsFirstLogin = true,
                        IsDeleted = false
                    };

                    // Generate StaffId for non-parents
                    var isParent = userDto.Roles.Any(r => string.Equals(r, "parent", StringComparison.OrdinalIgnoreCase));
                    if (!isParent)
                    {
                        try
                        {
                            // Generate code using entity configuration
                            var (prefix, number) = await entityConfigRepo.GenerateCodeAsync(EntityTypeEnum.Employee);

                            // Assign as string directly
                            appUser.StaffPrefix = prefix;
                            appUser.StaffId = number;

                            // Check for duplicates
                            var isDuplicate = await context.Users
                                .AsNoTracking()
                                .AnyAsync(u => u.StaffId == appUser.StaffId && !u.IsDeleted, cancellationToken);

                            if (isDuplicate)
                            {
                                _logger.LogWarning("[{CorrelationId}] Duplicate StaffId {StaffId} detected for Row {Row}, retrying...",
                                    correlationId, appUser.StaffId, userDto.RowNumber);

                                result.FailedCount++;
                                result.FailedUsers.Add($"Row {userDto.RowNumber}: Duplicate StaffId generated, please retry import");
                                continue;
                            }

                            _logger.LogDebug("[{CorrelationId}] Assigned StaffId {StaffPrefix}{StaffId} for Row {Row}",
                                correlationId, appUser.StaffPrefix, appUser.StaffId, userDto.RowNumber);
                        }
                        catch (Exception ex)
                        {
                            result.FailedCount++;
                            result.FailedUsers.Add($"Row {userDto.RowNumber}: Failed to generate Staff ID. Please contact system administrator.");
                            _logger.LogError(ex, "[{CorrelationId}] StaffId generation failed for Row {Row}",
                                correlationId, userDto.RowNumber);
                            continue;
                        }
                    }

                    var createResult = await userManager.CreateAsync(appUser, password);
                    if (!createResult.Succeeded)
                    {
                        result.FailedCount++;

                        // ✅ Enhanced user-friendly error messages
                        var errors = createResult.Errors.Select(e =>
                        {
                            // Transform technical errors into user-friendly messages
                            if (e.Code.Contains("DuplicateUserName", StringComparison.OrdinalIgnoreCase) ||
                                e.Code.Contains("DuplicateEmail", StringComparison.OrdinalIgnoreCase))
                                return $"Email '{userDto.Email}' is already registered";

                            if (e.Code.Contains("InvalidEmail", StringComparison.OrdinalIgnoreCase))
                                return $"Email '{userDto.Email}' is not valid";

                            if (e.Code.Contains("InvalidUserName", StringComparison.OrdinalIgnoreCase))
                                return "Username contains invalid characters";

                            if (e.Code.Contains("PasswordTooShort", StringComparison.OrdinalIgnoreCase))
                                return "Password is too short";

                            if (e.Code.Contains("PasswordRequires", StringComparison.OrdinalIgnoreCase))
                                return "Password does not meet complexity requirements";

                            // Return original description if no match
                            return e.Description;
                        }).ToList();

                        result.FailedUsers.Add($"Row {userDto.RowNumber}: {string.Join("; ", errors)}");
                        _logger.LogWarning("[{CorrelationId}] User creation failed - Row: {Row}, Email: {Email}, Errors: {Errors}",
                            correlationId, userDto.RowNumber, userDto.Email, string.Join("; ", errors));
                        continue;
                    }

                    // Assign roles - userDto.Roles contains role IDs (GUIDs as strings)
                    foreach (var roleId in userDto.Roles)
                    {
                        if (lookupData.Roles.ContainsKey(roleId))
                        {
                            var roleName = lookupData.Roles[roleId].Name;
                            if (!string.IsNullOrEmpty(roleName))
                            {
                                var roleResult = await userManager.AddToRoleAsync(appUser, roleName);
                                if (!roleResult.Succeeded)
                                {
                                    var roleErrors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                                    result.FailedCount++;
                                    result.FailedUsers.Add($"Row {userDto.RowNumber}: Failed to assign role '{roleName}' - {roleErrors}");
                                    _logger.LogError("[{CorrelationId}] Role assignment failed - Row: {Row}, Role: {Role}, Errors: {Errors}",
                                        correlationId, userDto.RowNumber, roleName, roleErrors);

                                    // Clean up the partially created user
                                    await userManager.DeleteAsync(appUser);
                                    continue;
                                }
                            }
                        }
                    }

                    result.SuccessCount++;
                    result.SuccessfulUsers.Add(new UserCreationInfo
                    {
                        User = appUser,
                        Password = password
                    });
                }
                catch (DbUpdateException dbEx)
                {
                    result.FailedCount++;
                    var errorMessage = dbEx.InnerException?.Message ?? dbEx.Message;

                    // User-friendly error messages for common database issues
                    if (errorMessage.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase) ||
                        errorMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
                    {
                        if (errorMessage.Contains("Email", StringComparison.OrdinalIgnoreCase))
                            result.FailedUsers.Add($"Row {userDto.RowNumber}: Email '{userDto.Email}' already exists in the system");
                        else if (errorMessage.Contains("StaffId", StringComparison.OrdinalIgnoreCase))
                            result.FailedUsers.Add($"Row {userDto.RowNumber}: Staff ID already exists");
                        else
                            result.FailedUsers.Add($"Row {userDto.RowNumber}: This user already exists in the system");
                    }
                    else if (errorMessage.Contains("foreign key", StringComparison.OrdinalIgnoreCase) ||
                             errorMessage.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase))
                    {
                        result.FailedUsers.Add($"Row {userDto.RowNumber}: Invalid department or designation selected");
                    }
                    else
                    {
                        result.FailedUsers.Add($"Row {userDto.RowNumber}: Database error - {errorMessage}");
                    }

                    _logger.LogError(dbEx, "[{CorrelationId}] Database error creating user - Row: {Row}",
                        correlationId, userDto.RowNumber);
                }
                catch (Exception ex)
                {
                    result.FailedCount++;
                    result.FailedUsers.Add($"Row {userDto.RowNumber}: {ex.Message}");
                    _logger.LogError(ex, "[{CorrelationId}] User creation failed - Row: {Row}",
                        correlationId, userDto.RowNumber);
                }
            }

            // ✅ OPTIMIZED: Single SaveChanges for entire batch (instead of per user)
            if (result.SuccessCount > 0)
            {
                try
                {
                    await context.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("[{CorrelationId}] ✅ Successfully saved {Count} users in batch",
                        correlationId, result.SuccessCount);
                }
                catch (DbUpdateException dbEx)
                {
                    _logger.LogError(dbEx, "[{CorrelationId}] ❌ Failed to save batch, all users in batch marked as failed", correlationId);

                    // Mark all successfully created users as failed since SaveChanges failed
                    var tempSuccessCount = result.SuccessCount;
                    result.FailedCount += tempSuccessCount;
                    result.SuccessCount = 0;
                    result.SuccessfulUsers.Clear();
                    result.FailedUsers.Add($"Batch save failed: {dbEx.InnerException?.Message ?? dbEx.Message}. All {tempSuccessCount} users in this batch were not saved.");
                }
            }

            return result;
        }
        private class LookupDataCache
        {
            public Dictionary<int, Department> Departments { get; set; } = new();
            public Dictionary<int, Designation> Designations { get; set; } = new();
            public Dictionary<string, IdentityRole> Roles { get; set; } = new();
            public HashSet<string> ExistingEmails { get; set; } = new();
            public HashSet<string> ExistingPhones { get; set; } = new();
        }

        private class BulkImportResult
        {
            public int SuccessCount { get; set; }
            public int FailedCount { get; set; }
            public int EmailsSent { get; set; }
            public List<string> FailedUsers { get; set; } = new();

            public override string ToString()
            {
                return $"Success: {SuccessCount}, Failed: {FailedCount}, Emails: {EmailsSent}";
            }
        }

        private class BatchProcessResult
        {
            public int SuccessCount { get; set; }
            public int FailedCount { get; set; }
            public List<UserCreationInfo> SuccessfulUsers { get; set; } = new();
            public List<string> FailedUsers { get; set; } = new();
        }

        private class UserCreationInfo
        {
            public required Applicationuser User { get; set; }
            public required string Password { get; set; }
        }
        #endregion

        /// <summary>
        /// Parses users directly from IFormFile for synchronous processing
        /// </summary>
        private async Task<(List<BulkUserImportDto> users, List<string> errors)> ParseUsersFromFileAsync(
            IFormFile file, string correlationId, CancellationToken cancellationToken)
        {
            var users = new List<BulkUserImportDto>();
            var errors = new List<string>();

            try
            {
                using var stream = file.OpenReadStream();
                using var package = new OfficeOpenXml.ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                {
                    errors.Add("No worksheet found in the Excel file");
                    return (users, errors);
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 2)
                {
                    errors.Add("Excel file is empty or contains only headers");
                    return (users, errors);
                }

                // Check for required columns first
                var requiredColumns = new Dictionary<int, string>
                {
                    [1] = "FirstName",
                    [3] = "LastName",
                    [4] = "Email",
                    [5] = "PhoneNumber",
                    [6] = "DateOfBirth",
                    [7] = "Gender",
                    [8] = "DateOfJoining",
                    [10] = "DesignationId",
                    [11] = "JobTitle",
                    [13] = "EmployeeType",
                    [15] = "Roles"
                };

                var missingColumns = new List<string>();
                foreach (var (colIndex, colName) in requiredColumns)
                {
                    var cellValue = worksheet.Cells[1, colIndex].Value?.ToString()?.Trim();
                    if (string.IsNullOrEmpty(cellValue))
                    {
                        missingColumns.Add($"{colName} (Column {colIndex})");
                    }
                }

                if (missingColumns.Any())
                {
                    errors.Add($"Missing required columns: {string.Join(", ", missingColumns)}");
                    return (users, errors);
                }

                // Column mapping for the old format with 15 columns
                var colMap = new Dictionary<string, int>
                {
                    ["FirstName"] = 1,
                    ["MiddleName"] = 2,
                    ["LastName"] = 3,
                    ["Email"] = 4,
                    ["PhoneNumber"] = 5,
                    ["DateOfBirth"] = 6,
                    ["Gender"] = 7,
                    ["DateOfJoining"] = 8,
                    ["DepartmentId"] = 9,
                    ["DesignationId"] = 10,
                    ["JobTitle"] = 11,
                    ["WorkLocation"] = 12,
                    ["EmployeeType"] = 13,
                    ["CompanyType"] = 14,
                    ["Roles"] = 15
                };

                // Parse each row
                for (int row = 2; row <= rowCount; row++)
                {
                    // Check if row is empty before parsing
                    if (IsRowEmpty(worksheet, row, colMap))
                    {
                        _logger.LogDebug("[{CorrelationId}] Skipping empty row {Row}", correlationId, row);
                        continue;
                    }

                    var user = ParseRowFromWorksheet(worksheet, row, colMap, correlationId);
                    if (user != null)
                    {
                        users.Add(user);
                    }
                    else
                    {
                        errors.Add($"Failed to parse row {row}");
                    }
                }

                _logger.LogInformation("[{CorrelationId}] Parsed {Count}/{Total} users successfully",
                    correlationId, users.Count, rowCount - 1);
            }
            catch (Exception ex)
            {
                errors.Add($"Error reading Excel file: {ex.Message}");
                _logger.LogError(ex, "[{CorrelationId}] Excel parsing failed", correlationId);
            }

            return (users, errors);
        }

        /// <summary>
        /// Checks if a row is empty by examining key required fields
        /// </summary>
        private bool IsRowEmpty(OfficeOpenXml.ExcelWorksheet worksheet, int row, Dictionary<string, int> colMap)
        {
            try
            {
                // Check if all key required fields are empty
                var firstName = worksheet.Cells[row, colMap["FirstName"]].Text?.Trim();
                var lastName = worksheet.Cells[row, colMap["LastName"]].Text?.Trim();
                var email = worksheet.Cells[row, colMap["Email"]].Text?.Trim();
                var phoneNumber = worksheet.Cells[row, colMap["PhoneNumber"]].Text?.Trim();

                // If all these key fields are empty, consider the row empty
                return string.IsNullOrEmpty(firstName) &&
                       string.IsNullOrEmpty(lastName) &&
                       string.IsNullOrEmpty(email) &&
                       string.IsNullOrEmpty(phoneNumber);
            }
            catch (Exception)
            {
                // If there's an error accessing cells, consider the row empty
                return true;
            }
        }

        /// <summary>
        /// Parses a single row from the Excel worksheet with comprehensive error handling
        /// </summary>
        private BulkUserImportDto? ParseRowFromWorksheet(OfficeOpenXml.ExcelWorksheet worksheet, int row,
            Dictionary<string, int> colMap, string correlationId)
        {
            try
            {
                var user = new BulkUserImportDto
                {
                    RowNumber = row,
                    FirstName = worksheet.Cells[row, colMap["FirstName"]].Text.Trim(),
                    MiddleName = worksheet.Cells[row, colMap["MiddleName"]].Text.Trim(),
                    LastName = worksheet.Cells[row, colMap["LastName"]].Text.Trim(),
                    Email = worksheet.Cells[row, colMap["Email"]].Text.Trim(),
                    PhoneNumber = worksheet.Cells[row, colMap["PhoneNumber"]].Text.Trim(),
                    JobTitle = worksheet.Cells[row, colMap["JobTitle"]].Text.Trim(),
                    WorkLocation = worksheet.Cells[row, colMap["WorkLocation"]].Text.Trim()
                };

                // Parse dates with better error handling
                var dobText = worksheet.Cells[row, colMap["DateOfBirth"]].Text.Trim();
                if (!string.IsNullOrEmpty(dobText))
                {
                    if (DateTime.TryParse(dobText, System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out var dob))
                    {
                        user.DateOfBirth = dob;
                    }
                    else
                    {
                        _logger.LogWarning("[{CorrelationId}] Invalid DateOfBirth format in row {Row}: {Value}",
                            correlationId, row, dobText);
                        return null;
                    }
                }

                var dojText = worksheet.Cells[row, colMap["DateOfJoining"]].Text.Trim();
                if (!string.IsNullOrEmpty(dojText))
                {
                    if (DateTime.TryParse(dojText, System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out var doj))
                    {
                        user.DateOfJoining = doj;
                    }
                    else
                    {
                        _logger.LogWarning("[{CorrelationId}] Invalid DateOfJoining format in row {Row}: {Value}",
                            correlationId, row, dojText);
                        return null;
                    }
                }

                // Parse Gender with multiple format support
                var genderText = worksheet.Cells[row, colMap["Gender"]].Text.Trim();
                if (!string.IsNullOrEmpty(genderText))
                {
                    if (int.TryParse(genderText, out var genderInt) && Enum.IsDefined(typeof(Gender), genderInt))
                    {
                        user.Gender = (Gender)genderInt;
                    }
                    else if (Enum.TryParse<Gender>(genderText, true, out var gender))
                    {
                        user.Gender = gender;
                    }
                    else
                    {
                        _logger.LogWarning("[{CorrelationId}] Invalid Gender format in row {Row}: {Value}",
                            correlationId, row, genderText);
                        return null;
                    }
                }

                // Parse DepartmentId (optional)
                var deptText = worksheet.Cells[row, colMap["DepartmentId"]].Text.Trim();
                if (!string.IsNullOrEmpty(deptText) && int.TryParse(deptText, out var deptId))
                {
                    user.DepartmentId = deptId;
                }

                // Parse DesignationId (required)
                var desigText = worksheet.Cells[row, colMap["DesignationId"]].Text.Trim();
                if (!string.IsNullOrEmpty(desigText) && int.TryParse(desigText, out var desigId))
                {
                    user.DesignationId = desigId;
                }

                // Parse EmployeeType (required)
                var empTypeText = worksheet.Cells[row, colMap["EmployeeType"]].Text.Trim();
                if (!string.IsNullOrEmpty(empTypeText))
                {
                    if (Enum.TryParse<JobType>(empTypeText, true, out var empType))
                    {
                        user.EmployeeType = empType;
                    }
                    else
                    {
                        _logger.LogWarning("[{CorrelationId}] Invalid EmployeeType format in row {Row}: {Value}",
                            correlationId, row, empTypeText);
                        return null;
                    }
                }

                // Parse CompanyType (optional)
                var compTypeText = worksheet.Cells[row, colMap["CompanyType"]].Text.Trim();
                if (!string.IsNullOrEmpty(compTypeText) && Enum.TryParse<CompanyType>(compTypeText, true, out var compType))
                {
                    user.CompanyType = compType;
                }

                // Parse roles (required - comma-separated role IDs)
                var rolesText = worksheet.Cells[row, colMap["Roles"]].Text.Trim();
                if (!string.IsNullOrEmpty(rolesText))
                {
                    user.Roles = rolesText.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(r => r.Trim())
                        .Where(r => !string.IsNullOrEmpty(r))
                        .ToList();
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[{CorrelationId}] Failed to parse row {Row}", correlationId, row);
                return null;
            }
        }
        #endregion

    }
}