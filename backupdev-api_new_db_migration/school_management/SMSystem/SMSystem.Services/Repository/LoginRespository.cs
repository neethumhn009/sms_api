using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminDTO;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.TokenService;
using SMSystem.Services.Service.Utility;

namespace SMSystem.Services.Repository
{
    public class LoginRespository : ILoginRepository
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LoginRespository> _logger;
        private readonly IUserDeviceRepository _userDeviceService;
        private readonly IEmailService _emailService;

        // Constants for better maintainability
        private const string DEFAULT_ACADEMIC_YEAR = "N/A";
        private const string INVALID_CREDENTIALS_MESSAGE = "Invalid credentials provided";
        private const string INVALID_DATA_MESSAGE = "Invalid login data provided";
        private const string ACCOUNT_CONFIG_MESSAGE = "User account is not properly configured. Please contact administrator.";
        private const string AUTH_FAILED_MESSAGE = "Authentication failed";
        private const string LOGIN_SUCCESS_MESSAGE = "Login successful";

        public LoginRespository(
            UserManager<Applicationuser> userManager,
            ITokenService tokenService,
            SignInManager<Applicationuser> signInManager,
            ApplicationDbContext context,
            ILogger<LoginRespository> logger,
            IUserDeviceRepository userDeviceService,
            IEmailService emailService)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _userDeviceService = userDeviceService ?? throw new ArgumentNullException(nameof(userDeviceService));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        }

        /// <summary>
        /// Authenticates a user and returns a comprehensive login response with user details, academic year information, and JWT token.
        /// Supports login via email or phone number with optimized database queries and comprehensive error handling.
        /// </summary>
        /// <param name="loginRequest">Login credentials containing email/phone and password</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult containing login response with user details, token, and academic year information</returns>
        public async Task<ApiResult<LoginResponse>> LoginAsync(LoginDTO loginRequest, CancellationToken cancellationToken)
        {
            // Input validation - quick fail for invalid data
            if (loginRequest == null || string.IsNullOrWhiteSpace(loginRequest.EmailorPhone) || string.IsNullOrWhiteSpace(loginRequest.Password))
            {
                return new ApiResult<LoginResponse>
                {
                    Success = false,
                    Message = "Invalid login data provided",
                    StatusCode = "400"
                };
            }

            try
            {
                // Find user with minimal query
                var user = await FindUserAsync(loginRequest.EmailorPhone, cancellationToken);
                if (user == null || user.Status == UserStatus.Inactive)
                {
                    return new ApiResult<LoginResponse>
                    {
                        Success = false,
                        Message = "Invalid credentials provided",
                        StatusCode = "401"
                    };
                }

                // Direct password verification
                var passwordCheckResult = await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, lockoutOnFailure: false);
                if (!passwordCheckResult.Succeeded)
                {
                    return new ApiResult<LoginResponse>
                    {
                        Success = false,
                        Message = "Invalid credentials provided",
                        StatusCode = "401"
                    };
                }

                // Get roles and generate token - token generation is usually fast, do it synchronously
                var token = _tokenService.CreateToken(user);
                var allRoles = await _userManager.GetRolesAsync(user);

                if (allRoles == null || allRoles.Count == 0)
                {
                    return new ApiResult<LoginResponse>
                    {
                        Success = false,
                        Message = "User account is not properly configured. Please contact administrator.",
                        StatusCode = "403"
                    };
                }

                // Filter roles based on RoleContext if both Teacher and Parent roles exist
                List<string> roles;
                if (!string.IsNullOrWhiteSpace(loginRequest.RoleContext) && allRoles.Count > 1)
                {
                    var roleContext = loginRequest.RoleContext.Trim();
                    
                    // Check if user has both teacher and parent roles
                    var hasTeacherRole = allRoles.Any(r => r.Contains("teacher", StringComparison.OrdinalIgnoreCase));
                    var hasParentRole = allRoles.Any(r => r.Equals("Parent", StringComparison.OrdinalIgnoreCase));
                    
                    if (hasTeacherRole && hasParentRole)
                    {
                        // Filter roles based on the context passed from frontend
                        if (roleContext.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                        {
                            roles = allRoles.Where(r => r.Contains("teacher", StringComparison.OrdinalIgnoreCase)).ToList();
                        }
                        else if (roleContext.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                        {
                            roles = allRoles.Where(r => r.Equals("Parent", StringComparison.OrdinalIgnoreCase)).ToList();
                        }
                        else
                        {
                            roles = allRoles.ToList();
                        }
                    }
                    else
                    {
                        roles = allRoles.ToList();
                    }
                }
                else
                {
                    roles = allRoles.ToList();
                }

                if (roles.Count == 0 || string.IsNullOrEmpty(token))
                {
                    return new ApiResult<LoginResponse>
                    {
                        Success = false,
                        Message = "User account is not properly configured. Please contact administrator.",
                        StatusCode = "403"
                    };
                }

                // Determine academic year for the user's school. Prefer the currently active academic year,
                // otherwise fall back to the most recent academic year for that school.
                int? academicYearId = null;
                string academicYearName = "N/A";

                try
                {
                    var academicYear = await _context.AcademicYear
                        .AsNoTracking()
                        .Where(a => a.SchoolId == user.SchoolId)
                        .OrderByDescending(a => a.IsCurrentlyActive) // true first
                        .ThenByDescending(a => a.EndDate)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (academicYear != null)
                    {
                        academicYearId = academicYear.AcademicYearId;
                        // Keep the string format consistent with other parts of the codebase where StartDate and EndDate are used
                        academicYearName = $"{academicYear.StartDate} - {academicYear.EndDate}";
                    }
                }
                catch
                {
                    // If anything goes wrong with academic year lookup, continue with defaults (null / "N/A").
                }

                // Check if user is assigned as a class teacher (only for teacher role context)
                bool isClassTeacher = false;
                object? classTeacherData = null;

                // Only fetch class teacher data if user is logging in with teacher context
                bool shouldFetchClassTeacherData = roles.Any(r => r.Contains("teacher", StringComparison.OrdinalIgnoreCase));

                if (shouldFetchClassTeacherData)
                {
                    try
                    {
                        var classTeacherAssignment = await _context.Assignteachers
                            .AsNoTracking()
                            .Include(at => at.Class)
                            .Include(at => at.division)
                            .Where(at => at.teacher_id == user.Id && at.SchoolId == user.SchoolId)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (classTeacherAssignment != null)
                        {
                            isClassTeacher = true;
                            classTeacherData = classTeacherAssignment;
                        }
                    }
                    catch
                    {
                        // If anything goes wrong with class teacher lookup, continue with defaults (false / null).
                    }
                }

                // Create response with class teacher details
                var response = new LoginResponse
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    AcademicYearId = academicYearId,
                    AcademicYear = academicYearName,
                    Token = token,
                    SchoolId = user.SchoolId,
                    FirstName = user.FirstName ?? string.Empty,
                    MiddleName = user.MiddleName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    Mobile = user.PhoneNumber,
                    IsFirstLogin = user.IsFirstLogin ?? true,
                    Roles = roles.ToList(),
                    ProfileImage = user.ProfileImageName,
                    IsClassTeacher = isClassTeacher
                };

                // Set the private classTeacher field using reflection if class teacher assignment exists
                if (classTeacherData != null)
                {
                    var classTeacherField = typeof(LoginResponse).GetField("classTeacher",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    classTeacherField?.SetValue(response, classTeacherData);
                }

                // Track device login synchronously to avoid context disposal issues
                if (!string.IsNullOrWhiteSpace(loginRequest.DeviceId))
                {
                    try
                    {
                        await _userDeviceService.TrackDeviceAsync(user.Id, loginRequest.DeviceId, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Failed to track device for user {UserId}: {Error}", user.Id, ex.Message);
                    }
                }

                return new ApiResult<LoginResponse>
                {
                    Data = response,
                    Success = true,
                    Message = "Login successful",
                    StatusCode = "200"
                };
            }
            catch (Exception)
            {
                return new ApiResult<LoginResponse>
                {
                    Success = false,
                    Message = "Authentication failed",
                    StatusCode = "500"
                };
            }
        }

        /// <summary>
        /// Resends user credentials via email with optimized database queries and comprehensive validation.
        /// Uses a single join query to fetch user and school data efficiently.
        /// </summary>
        /// <param name="resendCredentialsDto">Email address to resend credentials to</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>ApiResult indicating success or failure of the credential resend operation</returns>
        public async Task<ApiResult<string>> ResendCredentials(ResendCredentialsDto resendCredentialsDto, CancellationToken cancellationToken)
        {
            // Input validation - quick fail for invalid data
            if (resendCredentialsDto == null || string.IsNullOrWhiteSpace(resendCredentialsDto.Email))
            {
                return new ApiResult<string>
                {
                    Success = false,
                    Message = INVALID_DATA_MESSAGE,
                    StatusCode = "400"
                };
            }

            try
            {
                // Single optimized query with join to get both user and school data
                var userWithSchool = await _context.Users
                    .AsNoTracking()
                    .Include(u => u.School)
                    .Where(u => u.Email == resendCredentialsDto.Email &&
                               !u.IsDeleted &&
                               u.Status != UserStatus.Inactive)
                    .Select(u => new
                    {
                        User = u,
                        School = u.School
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                // Single validation check for both user and school
                if (userWithSchool?.User == null || userWithSchool.School == null)
                {
                    _logger.LogWarning("ResendCredentials failed: User not found or inactive for email {Email}", resendCredentialsDto.Email);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Unauthorized",
                        StatusCode = "401"
                    };
                }

                var userData = userWithSchool.User;
                var school = userWithSchool.School;

                // Get a fresh tracked instance of the user for updating
                var user = await _userManager.FindByIdAsync(userData.Id);
                if (user == null)
                {
                    _logger.LogWarning("ResendCredentials failed: User not found during update for email {Email}", resendCredentialsDto.Email);
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Unauthorized",
                        StatusCode = "401"
                    };
                }

                // Generate new password and update user
                var newPassword = PasswordGenerator.GeneratePassword();
                var newPasswordHash = _userManager.PasswordHasher.HashPassword(user, newPassword);
                user.PasswordHash = newPasswordHash;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    _logger.LogWarning("ResendCredentials failed: Password update failed for email {Email}. Errors: {Errors}", 
                        resendCredentialsDto.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
                    return new ApiResult<string>
                    {
                        Success = false,
                        Message = "Password reset failed",
                        StatusCode = "500"
                    };
                }

                // Create optimized email content
                var emailContent = new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = "New Credentials",
                    Body = $"""
                        <p>Dear {user.FirstName ?? "User"},</p>
                        <p>Username: {user.Email}<br>Password: {newPassword}</p>
                        """,
                    IsHtml = true,
                    ToEmail = user.Email
                };

                // Send email asynchronously
                await _emailService.SendEmailAsync(emailContent);

                _logger.LogInformation("Credentials successfully resent to {Email}", resendCredentialsDto.Email);

                return new ApiResult<string>
                {
                    Data = "Password reset email sent",
                    Success = true,
                    Message = "Password reset email sent",
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while resending credentials for email {Email}", resendCredentialsDto.Email);
                return new ApiResult<string>
                {
                    Success = false,
                    Message = "Failed to resend credentials. Please try again later.",
                    StatusCode = "500"
                };
            }
        }

        #region Helper Methods
        /// <summary>
        /// Finds a user by email or phone number with minimal database query for performance.
        /// </summary>
        /// <param name="loginIdentifier">Email or phone number to search for</param>
        /// <param name="cancellationToken">Cancellation token for async operations</param>
        /// <returns>User if found, null otherwise</returns>
        private async Task<Applicationuser?> FindUserAsync(string loginIdentifier, CancellationToken cancellationToken)
        {
            var isEmail = loginIdentifier.Contains('@');

            return isEmail
                ? await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Email == loginIdentifier && !u.IsDeleted, cancellationToken)
                : await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.PhoneNumber == loginIdentifier && !u.IsDeleted, cancellationToken);
        }

        #endregion
    }
}