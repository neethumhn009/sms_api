using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.UserDTO.AdminLoginDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Service.FileServices;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminLoginController : ControllerBase
    {
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;


        public AdminLoginController(UserManager<Applicationuser> userManager,
            SignInManager<Applicationuser> signInManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context, IFileService fileService)
        {
            this._userManager = userManager;
            this._fileService = fileService;
            this._signInManager = signInManager;
            this._roleManager = roleManager;
            this._context = context;
        }

        //[HttpGet]
        //[Route("Listusers")]
        //public IActionResult ListUser()
        //{
        //    var users = _userManager.Users;
        //    return Ok(users);

        //}

        [HttpPost]
        [Route("register-admin")]
        public async Task<IActionResult> Register([FromBody] CreateAdminRegistrationDTO userDetails)
        {
            try
            {
                if (userDetails == null)
                    return BadRequest(new { Message = "User Registration Failed. User details cannot be null." });

                if (!ModelState.IsValid)
                    return BadRequest(new { Message = "User Registration Failed", Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

                if (string.IsNullOrWhiteSpace(userDetails.Email) ||
                    string.IsNullOrWhiteSpace(userDetails.Password) ||
                    string.IsNullOrWhiteSpace(userDetails.ConfirmPassword) ||
                    string.IsNullOrWhiteSpace(userDetails.Mobile) ||
                    string.IsNullOrWhiteSpace(userDetails.SchoolName) ||
                    string.IsNullOrWhiteSpace(userDetails.SchoolAddress))
                {
                    return BadRequest(new { Message = "User Registration Failed. All fields must be filled." });
                }

                if (userDetails.Email.Contains(" "))
                    return BadRequest(new { Message = "User Registration Failed. Email cannot contain blank spaces." });


                if (userDetails.Password != userDetails.ConfirmPassword)
                    return BadRequest(new { Message = "User Registration Failed. Password and Confirm Password do not match." });

                if (userDetails.Password.Contains(" ") ||
                    userDetails.Password.Length < 7 ||
                    !userDetails.Password.Any(ch => "!@#$%^&*()_+{}[]:;<>?,./".Contains(ch)))
                {
                    return BadRequest(new { Message = "User Registration Failed. Password must be at least 7 characters long and contain at least one special character." });
                }

                var existingUserByEmail = await _userManager.FindByEmailAsync(userDetails.Email);
                // existingUserByEmail.PhoneNumber = userDetails.Mobile;
                if (existingUserByEmail != null)
                    return BadRequest(new { Message = "Email is already registered." });

                var existingUserByMobile = await _userManager.Users.FirstOrDefaultAsync(u => u.Mobile == userDetails.Mobile);
                if (existingUserByMobile != null)
                    return BadRequest(new { Message = "Mobile number is already registered." });

                if (!IsValidMobileNumber(userDetails.Mobile))
                    return BadRequest(new { Message = "User Registration Failed. Invalid mobile number format." });

                // ✅ Check or Create School
                var school = await _context.Schools
                    .FirstOrDefaultAsync(s => s.SchoolName.ToLower() == userDetails.SchoolName.ToLower());

                if (school == null)
                {
                    school = new School
                    {
                        SchoolName = userDetails.SchoolName.Trim(),
                        Address = userDetails.SchoolAddress.Trim()
                    };

                    _context.Schools.Add(school);
                    await _context.SaveChangesAsync();
                }

                // ✅ Create Admin User
                var user = new Applicationuser
                {
                    Email = userDetails.Email,
                    UserName = userDetails.Email, // required by Identity even if not shown in response
                    FirstName = userDetails.FirstName,
                    MiddleName = userDetails.MiddleName,
                    LastName = userDetails.LastName,
                    Mobile = userDetails.Mobile,
                    SchoolId = school.Id
                };

                var result = await _userManager.CreateAsync(user, userDetails.Password);
                if (result.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "super_admin");
                    if (roleResult.Succeeded)
                    {
                        var loadedSchool = await _context.Schools
                            .Include(s => s.AcademicYear)
                            .FirstOrDefaultAsync(s => s.Id == user.SchoolId);

                        var activeAcademicYear = loadedSchool?.AcademicYear
                            .FirstOrDefault(ay => ay.SchoolId == loadedSchool.Id && ay.IsCurrentlyActive);

                        var response = new
                        {
                            Id = user.Id,
                            Email = user.Email,
                            Mobile = user.Mobile,
                            SchoolId = school.Id,
                            SchoolName = school.SchoolName,
                            SchoolAddress = school.Address,
                            AcademicYearId = activeAcademicYear?.AcademicYearId
                        };

                        return Ok(response);
                    }

                    return BadRequest(new { Message = "User Registration Failed", Errors = roleResult.Errors });
                }

                return BadRequest(new { Message = "User Registration Failed", Errors = result.Errors });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }

        private bool IsValidMobileNumber(string mobile)
        {
            return mobile.All(char.IsDigit) && mobile.Length == 10; // Adjust this based on your requirements
        }

        private bool IsInvalidMobileNumber(string mobile)
        {
            return mobile == "0000000000"; // Adjust as necessary for other invalid number patterns
        }


        // [HttpPost]
        //[Route("login")]
        //public async Task<IActionResult> Login([FromBody] LoginDTO model )
        //{
        //    var user = await _userManager.FindByNameAsync(model.UserName);

        //    if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
        //    {
        //        var claims = new List<Claim>
        //{
        //    new Claim(ClaimTypes.NameIdentifier, user.Id),
        //    new Claim(ClaimTypes.Name, user.UserName)


        //    // Add more claims as needed
        //};

        //        //var token = _tokenService.GenerateToken(claims); // Generate JWT token

        //        return Ok(new { Message = "Login Successfully" });
        //    }

        //    return Unauthorized();

        //[HttpPost]
        //[Route("Login")]
        //public async Task<IActionResult> Login([FromBody] LoginDTO model)
        //{
        //   // var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, isPersistent: true, lockoutOnFailure: false);
        //    var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, false,false);
        //    var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        //    if (result.Succeeded)
        //    {
        //        return Ok(new { Message = "Login Successfully" });
        //    }

        //    return Unauthorized();
        //}

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] CreateAdminLoginDTO model)
        {
            // Check if the username is an email format
            var isEmail = model.UserName.Contains("@");

            // Find user by email or username
            var user = isEmail ? await _userManager.FindByEmailAsync(model.UserName) : await _userManager.FindByNameAsync(model.UserName);

            if (user == null)
            {
                return Unauthorized();
            }

            // Check password for the found user
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (result.Succeeded)
            {
                var LoginUser = await _userManager.FindByNameAsync(model.UserName);
                if (LoginUser == null) return NotFound(new { message = "Invalid Creatdentials" });
                return Ok(new Applicationuser { Id = LoginUser.Id, Email = LoginUser.Email });
            }

            return Unauthorized();
        }


        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new { Message = "Log out" });
        }
        //[HttpPost("reset-password/{userId}")]
        //public async Task<IActionResult> ResetPassword(string userId, [FromBody] ResetPasswordDto resetPasswordDto)
        //{
        //    var user = await _userManager.FindByIdAsync(userId);
        //    if (user == null)
        //    {
        //        return NotFound(new { message = "User not found" });
        //    }

        //    // Remove the current password
        //    var removePasswordResult = await _userManager.RemovePasswordAsync(user);
        //    if (!removePasswordResult.Succeeded)
        //    {
        //        return BadRequest(new { message = "Failed to remove current password" });
        //    }

        //    // Add the new password
        //    var addPasswordResult = await _userManager.AddPasswordAsync(user, resetPasswordDto.NewPassword);
        //    if (!addPasswordResult.Succeeded)
        //    {
        //        return BadRequest(new { message = "Failed to set new password", errors = addPasswordResult.Errors });
        //    }

        //    return Ok(new { message = "Password has been successfully updated" });
        //}





        [HttpGet]
        [Route("get-admin-by-id/{id}")]
        public async Task<IActionResult> GetAdminById(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);


                if (user == null)
                {
                    return NotFound(new { Message = "Admin not found." });
                }

                // Optional: Check if user has 'Admin' role
                var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                if (!isAdmin)
                {
                    return BadRequest(new { Message = "The user is not an Admin." });
                }

                // Optionally include School and AcademicYear info
                var school = await _context.Schools
                    .Include(s => s.AcademicYear)
                    .FirstOrDefaultAsync(s => s.Id == user.SchoolId);

                var activeAcademicYear = school?.AcademicYear
                    .FirstOrDefault(ay => ay.SchoolId == school.Id && ay.IsCurrentlyActive);

                var adminDetails = new
                {
                    Id = user.Id,
                    Username = user.UserName,
                    Email = user.Email,
                    Mobile = user.Mobile,
                    AlternatePhone = user.AlternatePhoneNumber,
                    DateofBirth = user.DOB,
                    Address = user.Address,
                    FirstName = user.FirstName,
                    MiddleName = user.MiddleName,
                    ProfileImage = user.ProfileImageName,
                    LastName = user.LastName,
                    SchoolId = user.SchoolId,
                    AcademicYearId = activeAcademicYear?.AcademicYearId,
                    SchoolName = school?.SchoolName
                };

                return Ok(adminDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }

        [HttpPut]
        [Route("update-admin/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateAdmin(string id, [FromForm] UpdateAdminInput input)
        {
            try
            {
                var admin = await _userManager.FindByIdAsync(id);
                if (admin == null)
                {
                    return NotFound(new { Message = "Admin not found." });
                }

                var allowedRoles = new[] { "system_admin", "it_head"}; // Add all roles you want to allow
                var userRoles = await _userManager.GetRolesAsync(admin);
                if (!userRoles.Any(role => allowedRoles.Contains(role)))
                {
                    return BadRequest(new { Message = "The user does not have a permitted role." });
                }
              // Update fields if provided
                if (!string.IsNullOrWhiteSpace(input.FirstName)) admin.FirstName = input.FirstName.Trim();
                if (!string.IsNullOrWhiteSpace(input.MiddleName)) admin.MiddleName = input.MiddleName.Trim();
                if (!string.IsNullOrWhiteSpace(input.LastName)) admin.LastName = input.LastName.Trim();
                if (!string.IsNullOrWhiteSpace(input.AlternatePhone)) admin.AlternatePhoneNumber = input.AlternatePhone.Trim();
                if (!string.IsNullOrWhiteSpace(input.Address)) admin.Address = input.Address.Trim();
                if (input.ProfileImage != null)
                {
                    string imageFolderName = $"profile/{admin.FirstName}";
                    string[] profileImageAllowedFileExtentions = [".jpg", ".jpeg", ".png"];

                    string createdImageName = await _fileService.SaveFileAsync(input.ProfileImage, profileImageAllowedFileExtentions, imageFolderName);
                    if (createdImageName == null)
                    {
                        return BadRequest(new { Message = $"Only {string.Join(",", profileImageAllowedFileExtentions)} are allowed for profile image." });
                    }

                    admin.ProfileImageName = $"Uploads/{imageFolderName}/{createdImageName}";
                }


                if (!string.IsNullOrWhiteSpace(input.Mobile))
                {
                    var newMobile = input.Mobile.Trim();
                    if (!IsValidMobileNumber(newMobile) || IsInvalidMobileNumber(newMobile))
                        return BadRequest(new { Message = "Invalid mobile number format." });

                    var mobileExists = await _userManager.Users.AnyAsync(u => u.Mobile == newMobile && u.Id != id);
                    if (mobileExists)
                        return BadRequest(new { Message = "Mobile number already registered with another account." });

                    admin.Mobile = newMobile;
                }

                if (input.DOB.HasValue)
                {
                    admin.DOB = input.DOB.Value;
                }

                var result = await _userManager.UpdateAsync(admin);
                if (result.Succeeded)
                {
                    return Ok(new
                    {
                        Message = "Admin updated successfully.",
                        UpdatedAdmin = new
                        {
                            admin.Id,
                            admin.FirstName,
                            admin.MiddleName,
                            admin.LastName,
                            admin.DOB,
                            admin.Mobile,
                            admin.AlternatePhoneNumber,
                            admin.ProfileImageName,
                            admin.Address
                        }
                    });
                }

                return BadRequest(new { Message = "Update failed", Errors = result.Errors });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }

        public class UpdateAdminInput
        {
            public string? FirstName { get; set; }
            public string? MiddleName { get; set; }
            public string? LastName { get; set; }
            public DateOnly? DOB { get; set; }
            public string? Mobile { get; set; }

            [Phone(ErrorMessage = "Invalid alternate phone number format.")]
            [RegularExpression(@"^\d{10}$", ErrorMessage = "Alternate phone must be a 10-digit number.")]
            public string? AlternatePhone { get; set; }
            public string? Address { get; set; }
            public IFormFile? ProfileImage { get; set; } // Changed from string to file
        }

        [HttpGet("get-user-distribution-percentage/{schoolId:int}/{AcademicYearId:int}")]
        public async Task<IActionResult> GetUserDistributionPercentage(int schoolId, int AcademicYearId)
        {
            // Students: only non-deleted
            var totalStudents = await _context.Students
                .Where(s => s.SchoolId == schoolId && !s.IsDeleted && s.AcademicYearId == AcademicYearId)
                .CountAsync();

            // Role ids
            var teacherRoleId = await _context.Roles
                .Where(r => r.Name == "teacher_academic_admin")
                .Select(r => r.Id) // string/Guid/int per your schema
                .FirstOrDefaultAsync();

            var studentRoleId = await _context.Roles
                .Where(r => r.Name == "student") // adjust if your student role name differs
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            // Base users: only active & non-deleted in this school
            var baseUsers = _context.Users
                .Where(u => u.SchoolId == schoolId
                            && u.Status == UserStatus.Active
                            && !u.IsDeleted);

            // Teachers: distinct users with teacher role
            var totalTeachers = await (
                    from u in baseUsers
                    join ur in _context.UserRoles on u.Id equals ur.UserId
                    where ur.RoleId == teacherRoleId
                    select u.Id
                )
                .Distinct()
                .CountAsync();

            // Non-teaching staff:
            // active, non-deleted users who:
            //   - have at least one role
            //   - have NO teacher role
            //   - have NO student role (so student accounts don't inflate staff)
            var nonTeachingQuery =
                from u in baseUsers
                where _context.UserRoles.Any(ur => ur.UserId == u.Id) // has ≥1 role
                      && !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == teacherRoleId)
                select u.Id;

            // Only apply "no student role" filter if we actually found a studentRoleId
            if (!string.IsNullOrEmpty(studentRoleId?.ToString()))
            {
                nonTeachingQuery =
                    from uId in nonTeachingQuery
                    where !_context.UserRoles.Any(ur => ur.UserId == uId && ur.RoleId == studentRoleId)
                    select uId;
            }
            // OPTIONAL fallback if you don't have a "student" role but Student has a UserId link:
            // nonTeachingQuery =
            //     from u in baseUsers
            //     where _context.UserRoles.Any(ur => ur.UserId == u.Id)
            //           && !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == teacherRoleId)
            //           && !_context.Students.Any(s => s.UserId == u.Id && !s.IsDeleted)
            //     select u.Id;

            var totalNonTeachingStaff = await nonTeachingQuery.Distinct().CountAsync();

            var totalUsers = totalStudents + totalTeachers + totalNonTeachingStaff;

            if (totalUsers == 0)
            {
                return Ok(new
                {
                    counts = new { students = 0, teachers = 0, nonTeachingStaff = 0, overall = 0 },
                    percentages = new { studentsPercentage = 0.0, teachersPercentage = 0.0, nonTeachingStaffPercentage = 0.0 },
                    roles = new { teacherRoleId, studentRoleId }
                });
            }

            var result = new
            {
                counts = new
                {
                    students = totalStudents,
                    teachers = totalTeachers,
                    nonTeachingStaff = totalNonTeachingStaff,
                    overall = totalUsers
                },
                percentages = new
                {
                    studentsPercentage = Math.Round((double)totalStudents / totalUsers * 100, 2),
                    teachersPercentage = Math.Round((double)totalTeachers / totalUsers * 100, 2),
                    nonTeachingStaffPercentage = Math.Round((double)totalNonTeachingStaff / totalUsers * 100, 2)
                },
                // handy to see what ids were used during debugging
                roles = new { teacherRoleId, studentRoleId }
            };

            return Ok(result);
        }



        [HttpGet]
        [Route("get-admins-by-school/{schoolId}")]
        public async Task<IActionResult> GetAdminsBySchool(int schoolId)
        {
            try
            {
                // Check if school exists
                var school = await _context.Schools.FindAsync(schoolId);
                if (school == null)
                {
                    return NotFound(new { Message = $"School with ID {schoolId} not found." });
                }


                // The method GetUsersInRolesAsync does not exist in UserManager by default.
                // You need to fetch users in multiple roles manually. Here's a correct approach:

                var roleNames = new[] { "it_head", "teacher_academi_admin", "hrms_admin" };
                var roleIds = await _context.Roles
                    .Where(r => roleNames.Contains(r.Name))
                    .Select(r => r.Id)
                    .ToListAsync();

                var adminsInRole = await (from user in _context.Users
                                          join userRole in _context.UserRoles on user.Id equals userRole.UserId
                                          where roleIds.Contains(userRole.RoleId)
                                          select user)
                                         .Distinct()
                                         .ToListAsync();

                // Filter by schoolId
                var adminsForSchool = adminsInRole
                    .Where(u => u.SchoolId == schoolId)
                    .Select(u => new
                    {
                        u.Id,
                        u.UserName,
                        u.Email,
                        u.Mobile,
                        u.FirstName,
                        u.MiddleName,
                        u.LastName,
                        u.SchoolId,
                        ProfileImageName = $"/Uploads/profile/{u.ProfileImageName}"
                    })
                    .ToList();

                return Ok(adminsForSchool);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }





    }
}


