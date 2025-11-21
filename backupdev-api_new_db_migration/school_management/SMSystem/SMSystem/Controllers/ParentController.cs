using Azure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.ModelDTO.ParentStudentDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentController : ControllerBase
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly IMemoryCache _cache;
        private readonly IParentStudent _parentStudent;
        private readonly IParentRepository _parentInterface;

        public ParentController(UserManager<Applicationuser> userManager,
        ApplicationDbContext context,
         IFileService fileService,
          SignInManager<Applicationuser> signInManager,
           IMemoryCache cache,
           IParentStudent parentStudent, IParentRepository parentInterface)
        {
            _userManager = userManager;
            _fileService = fileService;
            _context = context;
            _signInManager = signInManager;
            _cache = cache;
            _parentStudent = parentStudent;
            _parentInterface = parentInterface;
        }

        //[Authorize(Roles = "Admin")]
        //[HttpGet("list-all-parents/{schoolId}")]
        //public async Task<IActionResult> GetAllParents([FromRoute] int schoolId)
        //{
        //    if (schoolId <= 0)
        //        return BadRequest(new { message = "Enter a valid School Id" });

        //    var cacheKey = $"Parents_{schoolId}";

        //    //if (_cache.TryGetValue(cacheKey, out List<GetParentDTO>? cachedResponse))
        //    //{
        //    //    return Ok(cachedResponse);
        //    //}

        //    var parents = await _userManager.Users
        //        .OfType<Parent>()
        //        .Where(p => p.SchoolId == schoolId &&
        //            p.ParentStudents.Any(ps => ps.Student != null && !ps.Student.IsDeleted))
        //        .Include(p => p.ParentStudents!)
        //            .ThenInclude(ps => ps.Student)
        //                .ThenInclude(s => s.Class)
        //                    .ThenInclude(c => c.Divisions)
        //        .ToListAsync();

        //    if (!parents.Any())
        //    {
        //        return NotFound(new { message = "No parents found for the School" });
        //    }

        //    var parentModels = parents
        //        .Select(p =>
        //        {
        //            var dto = p.ToGetParentDTO();
        //            dto.Role = "Parent";
        //            return dto;
        //        })
        //        .ToList();

        //    _cache.Set(cacheKey, parentModels, TimeSpan.FromMinutes(1));

        //    return Ok(parentModels);
        //}
        [HttpGet("list-all-parents/{schoolId}")]
        public async Task<IActionResult> GetAllParents([FromRoute] int schoolId)
        {
            try
            {
                var parents = await _parentInterface.GetAllParentsAsync(schoolId);

                if (parents == null || !parents.Any())
                    return NotFound(new { message = "No parents found for the School" });

                return Ok(parents);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }



        //[Authorize]
        //[AllowAnonymous]
        [HttpGet("get-parent/{parentId}")]
        public async Task<IActionResult> GetParentDetails(string parentId)
        {
            // Fetch parent data
            var parentData = await _userManager.FindByIdAsync(parentId) as Parent;


            // Check if parent exists before querying related children
            if (parentData == null)
                return NotFound(new { message = "No parent data found" });

            // Fetch children related to the parent
            var childrenData = await _context.ParentStudents
                                             .Where(ps => ps.ParentId == parentData.Id)
                                             .Include(ps => ps.Student!)
                                                .ThenInclude(s => s.Class!)
                                                .ThenInclude(ps => ps.Divisions)
                                             .ToListAsync();

            // Fetch parent role
            // var userRole = await _userManager.GetRolesAsync(parentData);
            // if (userRole == null || !userRole.Any())
            //     return NotFound(new { message = "No role data found" });

            // Map Parent entity to DTO
            var parentModel = parentData.ToGetParentDTO();

            // Convert children data to list of strings (full names)
            parentModel.Children = childrenData
                .Select(ps => new GetStudentWithClass(
                    StudentId: ps.Student.StudentId,
                    Name: ps.Student.FirstName + " " + ps.Student.LastName,
                    Class: ps.Student.Class?.Name ?? "Didn't Enrolled yet",
                    Division: ps.Student.Division?.Name ?? "Didn't Enrolled yet"
                ))
                .ToList();

            // Set parent role(s) as a string in the DTO
            parentModel.Role = "Parent";

            // Return the parent model with children and role information
            return Ok(parentModel);
        }

        // Add Parent API

        [HttpPost("add-parent/{schoolId:int}/{studentId:int}")]
        public async Task<IActionResult> CreateNewParent([FromRoute] int schoolId, [FromRoute] int studentId, [FromForm] CreateParentDTO ParentModel)
        {
            // Validate the model and email existence
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Student? student = await _context.Students.Where(s => s.StudentId == studentId && s.SchoolId == schoolId).FirstOrDefaultAsync();

            if (student == null) return BadRequest(new { message = "Student not found" });

            var cacheKey = $"Parents_{schoolId}";

            var existingParent = await _context.Parents.Where(p => p.Email == ParentModel.Email || p.PhoneNumber == ParentModel.PhoneNumber && p.SchoolId == schoolId).FirstOrDefaultAsync();

            if (existingParent != null && ParentModel.isParentAlreadyExists) // checking parent already exists and from the form the flag is true 
            {
                // Check if the parent is already linked to this student
                var existingParentStudent = await _context.ParentStudents
                    .FirstOrDefaultAsync(ps => ps.ParentId == existingParent.Id && ps.StudentId == studentId);

                if (existingParentStudent != null)
                {
                    return BadRequest(new { message = "Parent is already linked to this student." });
                }

                // Add a new relationship for the additional student
                var parentStudent = new ParentStudent
                {
                    ParentId = existingParent.Id,
                    StudentId = student.StudentId
                };

                await _context.ParentStudents.AddAsync(parentStudent);
                await _context.SaveChangesAsync();

                _cache.Remove(cacheKey);

                return Ok(new { message = "Parent linked to the new student successfully." });
            }

            var username = $"{ParentModel.Email.Split('@')[0]}_{Guid.NewGuid()}";

            // Create the Parent object
            var user = new Parent
            {
                UserName = username,
                Email = ParentModel.Email,
                PhoneNumber = ParentModel.PhoneNumber,
                FirstName = ParentModel.FirstName,
                LastName = ParentModel.LastName,
                Relationship = ParentModel.Relationship,
                SchoolId = schoolId,
                isParentLoginRequired = ParentModel.isParentLoginRequired,
                Qualification = ParentModel.Qualification,
                Profession = ParentModel.Profession
            };

            // Handle profile image if provided
            //if (ParentModel.ProfileImage != null)
            //{
            //    var imageResult = ValidateAndUploadProfileImage(ParentModel, user);
            //    if (imageResult is IActionResult errorResult) return errorResult;
            //}

            // Create the Parent in Identity
            var result = await _userManager.CreateAsync(user, ParentModel.Password);
            if (!result.Succeeded) return BadRequest(result.Errors);

            // Assign the "Parent" role and link to student
            var roleResult = await _userManager.AddToRoleAsync(user, "Parent");
            if (!roleResult.Succeeded) return BadRequest(roleResult.Errors);

            // Link the parent to the student and save the relationship
            var createdParent = await _userManager.FindByEmailAsync(user.Email) as Parent;
            if (createdParent == null) return StatusCode(500, "Error retrieving the created parent");

            await LinkParentToStudent(createdParent.Id, student.StudentId);

            // Get the parent data with children and return the DTO
            var parentDto = await GetParentWithChildren(createdParent);
            // Remove cached data
            _cache.Remove(cacheKey);
            return Ok(parentDto);
        }

        // Helper method to validate and upload the profile image
        //private IActionResult? ValidateAndUploadProfileImage(CreateParentDTO ParentModel, Parent user)
        //{
        //    if (ParentModel.ProfileImage?.Length > 1 * 1024 * 1024)
        //        return BadRequest("File Size should not exceed 1 MB");

        //    string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png" };
        //    string folderName = $"profile/{ParentModel.FirstName}";

        //    // Save the profile image
        //    string createdImageName = _fileService.SaveFileAsync(ParentModel.ProfileImage, allowedFileExtensions, folderName).Result;
        //    user.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";

        //    return null;
        //}

        // Helper method to link parent to student
        private async Task LinkParentToStudent(string parentId, int studentId)
        {

            var parentStudent = new ParentStudent
            {
                ParentId = parentId,
                StudentId = studentId
            };

            await _context.ParentStudents.AddAsync(parentStudent);
            await _context.SaveChangesAsync();
        }

        // Helper method to fetch parent with children
        private async Task<GetParentDTO> GetParentWithChildren(Parent parent)
        {
            var childrenData = await _context.ParentStudents
                .Where(ps => ps.ParentId == parent.Id)
                .Include(ps => ps.Student)
                    .ThenInclude(s => s.Class)
                    .ThenInclude(ps => ps.Divisions)
                .ToListAsync();

            var parentDto = parent.ToGetParentDTO();
            parentDto.Children = childrenData
                .Select(ps => new GetStudentWithClass(
                    StudentId: ps.Student.StudentId,
                    Name: ps.Student.FirstName + " " + ps.Student.LastName,
                    Class: ps.Student.Class?.Name ?? "Didn't Enrolled yet",
                    Division: ps.Student.Division?.Name ?? "Didn't Enrolled yet"
                ))
                .ToList();

            return parentDto;
        }

        // Update Parent API

        [HttpPut("update-parent/{ParentId}")]
        public async Task<IActionResult> UpdateParent([FromRoute] string ParentId, [FromForm] UpdateParentDTO parentModel)
        {

            if (!ModelState.IsValid) return BadRequest(ModelState);

            //   if (Request.Form.Files.Count <= 0) return BadRequest(new { message = "File Not Found" });
            if (!string.IsNullOrEmpty(parentModel.PhoneNumber) &&
    !string.IsNullOrEmpty(parentModel.AlternatePhoneNumber) &&
    parentModel.PhoneNumber == parentModel.AlternatePhoneNumber)
            {
                return BadRequest(new { message = "Phone Number and Alternate Phone Number should be different" });
            }

            var existingParent = await _userManager.FindByIdAsync(ParentId) as Parent;
            if (existingParent == null) return NotFound(new { message = "Parent Not Found" });

            var cacheKey = $"Parents_{existingParent.SchoolId}";

            //creating UserName from email
            var username = parentModel.Email.Split('@')[0];

            existingParent.UserName = UpdateIfNotNull(username, existingParent.UserName!);
            existingParent.FirstName = UpdateIfNotNull(parentModel.FirstName, existingParent.FirstName!);
            existingParent.MiddleName = UpdateIfNotNull(parentModel.MiddleName!, existingParent.MiddleName!);
            existingParent.LastName = UpdateIfNotNull(parentModel.LastName, existingParent.LastName!);
            existingParent.Email = UpdateIfNotNull(parentModel.Email, existingParent.Email!);
            existingParent.PhoneNumber = UpdateIfNotNull(parentModel.PhoneNumber, existingParent.PhoneNumber!);
            existingParent.AlternatePhoneNumber = UpdateIfNotNull(parentModel.AlternatePhoneNumber!, existingParent.AlternatePhoneNumber!);
            existingParent.Relationship = parentModel.Relationship != existingParent.Relationship ? parentModel.Relationship : existingParent.Relationship;
            existingParent.DOB = parentModel.DOB != DateOnly.MinValue ? parentModel.DOB : existingParent.DOB;
            existingParent.Profession = UpdateIfNotNull(parentModel.Profession, existingParent.Profession!);
            existingParent.Address = UpdateIfNotNull(parentModel.Address!, existingParent.Address!);
            existingParent.State = UpdateIfNotNull(parentModel.State!, existingParent.State!);
            existingParent.City = UpdateIfNotNull(parentModel.City!, existingParent.City!);
            existingParent.PinCode = UpdateIfNotNull(parentModel.PinCode!, existingParent.PinCode!);
            existingParent.isParentLoginRequired = parentModel.isParentLoginRequired;
            existingParent.Qualification = UpdateIfNotNull(parentModel.Qualification, existingParent.Qualification!);
            existingParent.Profession = UpdateIfNotNull(parentModel.Profession, existingParent.Profession!);


            if (parentModel.ProfileImage != null)
            {
                string imageFolderName = $"profile/{parentModel.FirstName}";
                string[] profileImageAllowedFileExtentions = [".jpg", ".jpeg", ".png"];
                string createdImageName = await _fileService.SaveFileAsync(parentModel.ProfileImage, profileImageAllowedFileExtentions, imageFolderName);
                if (createdImageName == null)
                {
                    return BadRequest($"Only {string.Join(",", profileImageAllowedFileExtentions)} are allowed for profile image");
                }
                existingParent.ProfileImageName = $"Uploads/{imageFolderName}/{createdImageName}";
            }


            var result = await _userManager.UpdateAsync(existingParent);
            if (result.Succeeded)
            {
                var updatedParent = await _userManager.FindByIdAsync(ParentId) as Parent;
                if (updatedParent == null)
                {
                    _cache.Remove(cacheKey);
                    return NotFound("Parent Not Found");
                }

                var userRole = await _userManager.GetRolesAsync(updatedParent);
                if (userRole == null || !userRole.Any())
                {
                    _cache.Remove(cacheKey);
                    return NotFound(new { message = "No role data found" });
                }

                var childrenData = await _context.ParentStudents
                    .Where(ps => ps.ParentId == updatedParent.Id)
                    .Include(ps => ps.Student)
                        .ThenInclude(s => s.Class)
                        .ThenInclude(ps => ps.Divisions)
                    .ToListAsync();

                // Ensure parentModel is not null
                if (parentModel == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Parent is not initialized");
                }

                // Convert children data to list of strings (full names)

                GetParentDTO updatedParentDto = updatedParent.ToGetParentDTO();
                updatedParentDto.Role = string.Join(", ", userRole);
                updatedParentDto.Children = childrenData
                    .Select(ps => new GetStudentWithClass(
                    StudentId: ps.Student.StudentId,
                    Name: ps.Student.FirstName + " " + ps.Student.LastName,
                    Class: ps.Student.Class?.Name ?? "Didn't Enrolled yet",
                    Division: ps.Student.Division?.Name ?? "Didn't Enrolled yet"
                    ))
                    .ToList();

                _cache.Remove(cacheKey);
                return Ok(updatedParentDto);
            }

            _cache.Remove(cacheKey);

            // Handle other scenarios outside this block if necessary
            return BadRequest(result.Errors);
        }

        [HttpDelete("delete-parent/{ParentId}")]
        public async Task<IActionResult> DeleteParent([FromRoute] string ParentId)
        {
            var existingParent = await _userManager.FindByIdAsync(ParentId) as Parent;
            if (existingParent == null) return NotFound(new { message = "No data found" });

            var result = await _userManager.DeleteAsync(existingParent);
            if (result.Succeeded)
            {
                return Ok(new { message = "Data deleted" });

            }
            return Ok(new { message = result.Errors });

        }
        [HttpPost("check-parent-already-exists")]
        public async Task<IActionResult> CheckParentAlreadyRegisetred([FromBody] ParentEmailDto ParentEmail)
        {
            Parent? parent = await _userManager.FindByEmailAsync(ParentEmail.Email) as Parent;
            if (parent == null) return Ok(new { message = "Parent Not Registered" });
            // Fetch children related to the parent
            var childrenData = await _context.ParentStudents
                                             .Where(ps => ps.ParentId == parent.Id)
                                             .Include(ps => ps.Student)
                                             .ToListAsync();
            // Fetch parent role
            var userRole = await _userManager.GetRolesAsync(parent);
            if (userRole == null || !userRole.Any())
                return NotFound(new { message = "No role data found" });
            var parentDto = parent.ToGetParentDTO();

            parentDto.Role = string.Join(", ", userRole);

            // Convert children data to list of strings (full names)
            parentDto.Children = childrenData
                .Select(ps => new GetStudentWithClass(
                   StudentId: ps.Student.StudentId,
                    Name: ps.Student.FirstName + " " + ps.Student.LastName,
                    Class: ps.Student.Class?.Name ?? "Didn't Enrolled yet",
                    Division: ps.Student.Division?.Name ?? "Didn't Enrolled yet"
                ))
                .ToList();
            return Ok(parentDto);
        }

        // Helper method to update value if new value is not null or empty
        private string UpdateIfNotNull(string newValue, string existingValue)
        {
            return !string.IsNullOrEmpty(newValue) ? newValue : existingValue;
        }

        [HttpGet("get-parent-by-email/{email}")]
        public async Task<IActionResult> GetParentDetailsByEmail(string email)
        {
            // Fetch parent data by email
            var parentData = await _userManager.Users
                                               .OfType<Parent>()
                                               .FirstOrDefaultAsync(p => p.Email == email);

            // Check if parent exists
            if (parentData == null)
                return NotFound(new { message = "No parent data found with this email" });

            // Fetch children related to the parent
            var childrenData = await _context.ParentStudents
                                             .Where(ps => ps.ParentId == parentData.Id)
                                             .Include(ps => ps.Student!)
                                                .ThenInclude(s => s.Class!)
                                                .ThenInclude(ps => ps.Divisions)
                                             .ToListAsync();

            // Map Parent entity to DTO
            var parentModel = parentData.ToGetParentDTO();

            // Convert children data to list of DTOs
            parentModel.Children = childrenData
                .Select(ps => new GetStudentWithClass(
                    StudentId: ps.Student.StudentId,
                    Name: ps.Student.FirstName + " " + ps.Student.LastName,
                    Class: ps.Student.Class?.Name ?? "Didn't Enrolled yet",
                    Division: ps.Student.Division?.Name ?? "Didn't Enrolled yet"
                ))
                .ToList();

            // Set parent role(s) as a string in the DTO
            parentModel.Role = "Parent";

            // Return the parent model with children and role information
            return Ok(parentModel);
        }

        [HttpGet("prefetch-parent-details/{email}")]
        public async Task<ActionResult<ParentDetailsResponse>> PrefetchParentDetailsAsync([FromRoute] string email, CancellationToken cancellationToken)
        {
            var result = await _parentStudent.PrefetchParentDetailsAsync(email, cancellationToken);
            return Ok(result);
        }

        [HttpPost("send-bulk-credentials/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SendBulkCredentials([FromRoute] int schoolId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _parentInterface.SendBulkCredentialAsync(schoolId, cancellationToken);

                if (result.Success)
                {
                    return Ok(result);
                }

                return StatusCode(int.Parse(result.StatusCode), result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (OperationCanceledException)
            {
                return StatusCode(503, new { Success = false, Message = "Operation was cancelled" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = $"An error occurred: {ex.Message}" });
            }
        }

    }
}
