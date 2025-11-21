using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminDTO;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.OtpServices;
using SMSystem.Services.Service.TokenService;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private const string DefaultFromEmail = "edshiptechnologies2000@gmail.com";
        private const string DefaultFromName = "Edship";

        private static readonly Dictionary<string, (string Otp, DateTime Expiry)> _otpStore = new();

        private readonly UserManager<Applicationuser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly OtpService _otpService;
        private readonly ILoginRepository _loginRepository;
        private readonly IUserDeviceRepository _userDeviceRepository;

        public LoginController(UserManager<Applicationuser> userManager, ITokenService tokenService, SignInManager<Applicationuser> signInManager, ApplicationDbContext context, IEmailService emailService, OtpService otpService, ILoginRepository loginRepository, IUserDeviceRepository userDeviceRepository)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _signInManager = signInManager;
            _context = context;
            _emailService = emailService;
            _otpService = otpService;
            _loginRepository = loginRepository;
            _userDeviceRepository = userDeviceRepository;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginModel, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool isEmail = loginModel.EmailorPhone.Contains('@');

            Applicationuser user = isEmail
                ? await _userManager.FindByEmailAsync(loginModel.EmailorPhone)
                : await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == loginModel.EmailorPhone);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid Credentials!" });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginModel.Password, false);

            if (!result.Succeeded)
            {
                return Unauthorized((new { message = "Username or password does not match, try again" }));
            }
            // Check if this is the user's first login

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault(); // Assuming the user has only one role

            if (role == null)
            {
                return Unauthorized(new { message = "User not found" });
            }

            var school = await _context.Schools
                            .Include(s => s.AcademicYear)
                            .FirstOrDefaultAsync(s => s.Id == user.SchoolId);

            var academicyear = school?.AcademicYear.FirstOrDefault(ay => ay.SchoolId == school.Id && ay.IsCurrentlyActive);

            // Centralized device tracking for all user types
            if (!string.IsNullOrWhiteSpace(loginModel.DeviceId))
            {
                try
                {
                    await _userDeviceRepository.TrackDeviceAsync(user.Id, loginModel.DeviceId, cancellationToken);
                }
                catch (Exception ex)
                {
                    // Log but don't fail login for device tracking issues
                    Console.WriteLine($"⚠️ Device tracking failed for User {user.Id}, DeviceId {loginModel.DeviceId}: {ex.Message}");
                }
            }

            var response = new
            {
                Id = user.Id,
                Email = user.Email,
                AcademicYearId = academicyear?.AcademicYearId,
                AcademicYear = academicyear?.StartDate + " - " + academicyear?.EndDate,
                Token = _tokenService.CreateToken(user),
                schoolId = school?.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsFirstLogin = user.IsFirstLogin,
                mobile = user.PhoneNumber,

            };

            await _userManager.SetAuthenticationTokenAsync(user, "Login", "LoginToken", response.Token);

            switch (role)
            {
                case "Admin":
                    // Customize response for Admin
                    return Ok(new
                    {
                        response.Id,
                        response.Email,
                        response.FirstName,
                        response.LastName,
                        response.Token,
                        Role = "Admin",
                        response.AcademicYearId,
                        response.AcademicYear,
                        response.schoolId,
                        IsFirstLogin = user.IsFirstLogin ?? false

                    });

                case "Teacher":
                    AssignTeacher? classTeacher = await _context.Assignteachers
                        .Include(at => at.Class)
                        .Include(at => at.division)
                        .FirstOrDefaultAsync(t => t.teacher_id == response.Id, cancellationToken);

                    var teacherDetails = new
                    {
                        schoolId = user.SchoolId,
                        Name = user?.FirstName + " " + user?.LastName,  // Added null checks for user
                        ProfileImage = user?.ProfileImageName,
                        Phone = user?.PhoneNumber,
                        ClassTeacher = classTeacher == null ? null : new
                        {
                            classId = classTeacher?.class_id,
                            ClassName = classTeacher?.Class?.Name,
                            divisionId = classTeacher?.div_id,
                            DivisionName = classTeacher?.division?.Name
                        }
                    };

                    // Customize response for Teacher
                    return Ok(new
                    {
                        response.Id,
                        response.Email,
                        response.Token,
                        Role = "Teacher",
                        response.AcademicYearId,
                        response.AcademicYear,
                        response.schoolId,
                        IsClassTeacher = classTeacher != null,            // Check if classTeacher is not null
                        ClassTeacherDetails = classTeacher != null ? teacherDetails : null,
                        IsFirstLogin = user.IsFirstLogin ?? false
                    });

                case "Parent":
                    var parent = user as Parent;
                    if (parent?.isParentLoginRequired == true)
                    {
                        // Customize response for Parent with additional checks
                        return Ok(new
                        {
                            response.Id,
                            response.Email,
                            response.Token,
                            Role = "Parent",
                            Name = parent.FirstName + " " + parent.LastName,
                            ProfileImage = parent.ProfileImageName,
                            response.schoolId,
                            response.AcademicYearId,
                            response.AcademicYear,
                            IsFirstLogin = user.IsFirstLogin ?? false,
                            response.mobile

                        });
                    }
                    else
                    {
                        return Unauthorized(new { message = "User not found or login not required" });
                    }

                case "TransportAdmin":
                    var transportationAdmin = user as TransportAdmin;

                    if (transportationAdmin != null)
                    {
                        return Ok(new
                        {
                            response.Id,
                            response.Email,
                            response.Token,
                            Role = "TransportationAdmin",
                            Name = transportationAdmin.FirstName + " " + transportationAdmin.LastName,
                            ProfileImage = transportationAdmin.ProfileImageName,
                            response.schoolId,
                            response.AcademicYearId,
                            response.AcademicYear,
                            IsFirstLogin = user.IsFirstLogin ?? false
                        });
                    }
                    else
                    {
                        return Unauthorized(new { message = "User not found" });
                    }

                case "Driver":
                    var driver = await _context.Users
                                    .FirstOrDefaultAsync(d => d.Id == user.Id);

                    if (driver != null)
                    {
                        return Ok(new
                        {
                            UserId = response.Id,
                            response.Email,
                            response.Token,
                            Role = "Driver",
                            Name = driver.FirstName + " " + driver.LastName,
                            ProfileImage = driver.ProfileImageName,
                            response.schoolId,
                            response.AcademicYearId,
                            response.AcademicYear,
                            IsFirstLogin = user.IsFirstLogin ?? false
                        });
                    }
                    else
                    {
                        return Unauthorized(new { message = "Driver record not found" });
                    }
                //var accountant = user as Accountant;
                //if (accountant != null)
                //{
                //    return Ok(new
                //    {
                //        response.Id,
                //        response.Email,
                //        response.Token,
                //        Role = "Accountant",
                //        Name = accountant.FirstName + " " + accountant.LastName,
                //        response.schoolId,
                //        response.AcademicYearId,
                //        response.AcademicYear,
                //        IsFirstLogin = user.IsFirstLogin ?? false
                //    });
                //}
                //else
                //{
                //    return Unauthorized(new { message = "Accountant record not found" });
                //}

                default:
                    return Unauthorized(new { message = "User not found or role is invalid" });
            }

        }

        [HttpPost("login/v2")]
        public async Task<IActionResult> LoginV2([FromBody] LoginDTO loginRequest, CancellationToken cancellationToken)
        {
            var result = await _loginRepository.LoginAsync(loginRequest, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        // [HttpPost("generate-password-reset-token")]
        // public async Task<IActionResult> GeneratePasswordResetToken([FromBody] ResetPasswordRequestDto request)
        // {
        //     var user = await _userManager.FindByEmailAsync(request.Email);
        //     if (user == null)
        //     {
        //         return NotFound("User not found.");
        //     }

        //     var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        //      TODO: Send token via email (for now, return it in response)
        //     return Ok(new { ResetToken = token });
        // }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.NewPassword != request.ConformPassword)
            {
                return BadRequest(new { message = "New Password and Confirm password do not match" });
            }

            try
            {
                // ✅ Find user by email - handle multiple or no results
                var users = await _userManager.Users
                    .Where(u => u.Email == request.Email)
                    .ToListAsync();

                if (!users.Any())
                {
                    return NotFound(new { message = "User details not found" });
                }

                if (users.Count > 1)
                {
                    // ⚠️ Multiple users found - need to handle this case
                    return BadRequest(new
                    {
                        message = "Multiple users found with this email. Please contact support.",
                        error = "DUPLICATE_EMAIL"
                    });
                }

                var user = users.First();

                // ✅ Validate password strength
                var passwordValidator = new PasswordValidator<Applicationuser>();
                var validationResult = await passwordValidator.ValidateAsync(_userManager, user, request.NewPassword);

                if (!validationResult.Succeeded)
                {
                    return BadRequest(new
                    {
                        message = "Password does not meet requirements",
                        errors = validationResult.Errors.Select(e => e.Description)
                    });
                }

                // ✅ Check if the new password is same as the current password
                var passwordVerificationResult = _userManager.PasswordHasher
                    .VerifyHashedPassword(user, user.PasswordHash, request.NewPassword);

                if (passwordVerificationResult == PasswordVerificationResult.Success)
                {
                    return BadRequest(new { message = "You are already using this password. Please choose a new one." });
                }

                // ✅ Update password
                var newPasswordHash = _userManager.PasswordHasher.HashPassword(user, request.NewPassword);
                user.PasswordHash = newPasswordHash;
                user.IsFirstLogin = false;
                user.SecurityStamp = Guid.NewGuid().ToString(); // ✅ Update security stamp for better security

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return BadRequest(new
                    {
                        message = "Failed to reset password",
                        errors = result.Errors.Select(e => e.Description)
                    });
                }

                // ✅ Log the password reset for audit purposes
                Console.WriteLine($"Password reset successful for user: {user.Email} at {DateTime.UtcNow}");

                return Ok(new
                {
                    message = "Password has been reset successfully.",
                    success = true
                });
            }
            catch (Exception ex)
            {
                // ✅ Log the actual error for debugging
                Console.WriteLine($"Error in ResetPassword: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                return StatusCode(500, new
                {
                    message = "An error occurred while resetting password. Please try again.",
                    error = ex.Message
                });
            }
        }


        [HttpPost("reset-password-by-phone")]
        public async Task<IActionResult> ResetPasswordByPhone([FromBody] PasswordResetByPhoneDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.NewPassword != request.ConfirmPassword)
                return BadRequest(new { message = "New Password and Confirm password do not match" });

            // 🔍 Find user by Phone Number
            Applicationuser? user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

            if (user is null)
                return NotFound(new { message = "User details not found for this phone number" });

            // ✅ Check if the new password is same as the current password
            var passwordVerificationResult = _userManager.PasswordHasher
                .VerifyHashedPassword(user, user.PasswordHash, request.NewPassword);

            if (passwordVerificationResult == PasswordVerificationResult.Success)
            {
                return BadRequest(new { message = "You are already using this password. Please choose a new one." });
            }

            // 🔑 Update password
            var newPasswordHash = _userManager.PasswordHasher.HashPassword(user, request.NewPassword);
            user.PasswordHash = newPasswordHash;
            user.IsFirstLogin = false;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Password has been reset successfully using phone number.");
        }


        [HttpPost("forgot-password-otp")]
        public async Task<IActionResult> ForgotPasswordOtp([FromBody] ForgotPasswordOtpRequestDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return NotFound(new { message = $"No user found with the email address '{request.Email}'." });
            }

            var otpValidTimeInMinutes = 10;
            var otp = new Random().Next(100000, 999999).ToString(); // 6 digit - OTP
            _otpStore[user.Email!] = (otp, DateTime.UtcNow.AddMinutes(otpValidTimeInMinutes));

            Console.WriteLine($"OTP for {user.Email}: {otp}");

            var emailContent = new EmailRequest
            {
                FromEmail = DefaultFromEmail,
                FromName = DefaultFromName,
                Subject = "Password Reset OTP",
                Body = $@"
                        <p>Dear {user.FirstName} {user.LastName},</p>
                        <p>Please use the following OTP to reset your password:</p>
                        <h2 style='color:blue;'>{otp}</h2>
                        <p>This OTP is valid for {otpValidTimeInMinutes} minutes.</p>
                        <p>If you didn’t request this, please ignore it.</p>
                        <br>
                        <p>Best regards,</p>
                        <p><b>{DefaultFromName}</b></p>",
                IsHtml = true,
                ToEmail = user.Email!
            };

            await _emailService.SendEmailAsync(emailContent);

            return Ok(new { message = "An OTP has been sent to the requested email address." });
        }

        [HttpPost("verify-change-password-otp")]
        public async Task<IActionResult> VerifyChangePasswordOtp([FromBody] VerifyOtpAndResetPasswordDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return NotFound(new { message = $"No user found with the email address '{request.Email}'." });
            }

            if (!_otpStore.TryGetValue(request.Email, out var otpEntry))
            {
                return BadRequest(new { message = "Invalid or expired OTP." });
            }

            if (otpEntry.Expiry < DateTime.UtcNow)
            {
                _otpStore.Remove(request.Email);
                return BadRequest(new { message = "OTP has expired." });
            }

            if (otpEntry.Otp != request.Otp)
            {
                return BadRequest(new { message = "Invalid OTP." });
            }

            _otpStore.Remove(request.Email); // Clean up OTP

            return Ok(new { message = "OTP has been verified successfully." });
        }

        [HttpPost("forgot-password-otp-phone")]
        public async Task<IActionResult> ForgotPasswordOtpPhone([FromBody] ForgotPasswordOtpPhoneRequestDto request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);
            if (user == null)
            {
                return NotFound(new { message = $"No user found with the phone number '{request.PhoneNumber}'." });
            }

            var otpValidTimeInMinutes = 10;
            var otp = new Random().Next(100000, 999999).ToString(); // 6 digit OTP
            _otpStore[user.PhoneNumber!] = (otp, DateTime.UtcNow.AddMinutes(otpValidTimeInMinutes));

            Console.WriteLine($"OTP for {user.PhoneNumber}: {otp}");

            // ✅ Send OTP via SMS
            var message = $"Your OTP for School App login is {otp}. Do not share this code with anyone. -Edship Technologies";
            await _otpService.SendOtpAsync(user.PhoneNumber!, otp);

            return Ok(new { message = "An OTP has been sent to the registered mobile number." });
        }

        [HttpPost("verify-change-password-otp-phone")]
        public async Task<IActionResult> VerifyChangePasswordOtpPhone([FromBody] VerifyOtpPhoneRequestDto request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);
            if (user == null)
            {
                return NotFound(new { message = $"No user found with the phone number '{request.PhoneNumber}'." });
            }

            if (!_otpStore.TryGetValue(request.PhoneNumber, out var otpEntry))
            {
                return BadRequest(new { message = "Invalid or expired OTP." });
            }

            if (otpEntry.Expiry < DateTime.UtcNow)
            {
                _otpStore.Remove(request.PhoneNumber);
                return BadRequest(new { message = "OTP has expired." });
            }

            if (otpEntry.Otp != request.Otp)
            {
                return BadRequest(new { message = "Invalid OTP." });
            }

            _otpStore.Remove(request.PhoneNumber);

            return Ok(new { message = "OTP has been verified successfully." });
        }


        [HttpPost("resend-credentials")]
        public async Task<IActionResult> ResendCredentials([FromBody] ResendCredentialsDto request, CancellationToken cancellationToken = default)
        {
            var result = await _loginRepository.ResendCredentials(request, cancellationToken);
            if (!result.Success)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(new { message = result.Message });
        }
    }
}
