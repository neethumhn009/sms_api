using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces.UserManagement;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using SMSystem.Entity.Common;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // [Authorize(Policy = "HRMSAdmin")]
        [HttpPost("create-user")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest userDto, CancellationToken cancellationToken)
        {
            if (userDto == null)
            {
                return BadRequest("User data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userRepository.AddUserAsync(userDto, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }


        // [Authorize(Policy = "StaffMember")]
        [HttpGet("get-all-users/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> GetAllUser(int schoolId, [FromQuery] UserStatus? statusFilter, CancellationToken cancellationToken)
        {

            var result = await _userRepository.GetAllUsersAsync(schoolId, cancellationToken, statusFilter);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpGet("get-all-transport-drivers/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllTransportDrivers(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetAllTransportDriversAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpGet("get-all-transport-caretaker/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllTransportCaretaker(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetAllCaretakerAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }


        [HttpGet("get-user-info/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> GetUserInfo(Guid userId, CancellationToken cancellationToken)
        {

            // Get current user's school from JWT claims
            // var currentUserSchoolId = User.FindFirst("SchoolId")?.Value;
            // var currentUserRoles = User.Claims
            //     .Where(c => c.Type == ClaimTypes.Role)
            //     .Select(c => c.Value)
            //     .ToList();
            // var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            var result = await _userRepository.GetUserByIdAsync(userId, cancellationToken);

            return Ok(result);
            
            // var targetUserSchoolId = result.Data.SchoolId?.ToString();


            // if (!result.Success)
            // {
            //     return StatusCode(int.Parse(result.StatusCode), result);
            // }
            //  // Allow super_admin and it_head to view any user
            // if (currentUserRoles.Contains("super_admin") || currentUserRoles.Contains("it_head"))
            // {
            //     return Ok(result);
            // }

            // // Allow user to view their own profile
            // if (currentUserId == userId.ToString())
            // {
            //     return Ok(result);
            // }

            // // Allow HRMS admins to view users from their school
            // if (currentUserRoles.Contains("hrms_admin") && currentUserSchoolId == targetUserSchoolId)
            // {
            //     return Ok(result);
            // }

            // Deny access
            // return StatusCode(403, new ApiResult<string>
            // {
            //     Success = false,
            //     StatusCode = "403",
            //     Data = null,
            //     Message = "You do not have permission to view this user's information."
            // });
        }

        [HttpGet("get-all-active-transport-drivers/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllActiveTransportDrivers(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetAllActiveTransportDriversAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }


        [HttpGet("get-all-active-transport-caretaker/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllActiveTransportCaretaker(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetAllActiveCaretakerAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpPut("update-profile")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserRequest userDto, CancellationToken cancellationToken)
        {
            if (userDto == null)
            {
                return BadRequest("User data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userRepository.UpdateUserAsync(userDto, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpPut("admin/update-user-profile/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> UpdateUserProfileByAdmin(Guid userId, [FromBody] UpdateUserByAdminRequest userDto, CancellationToken cancellationToken)
        {
            if (userDto == null)
            {
                return BadRequest("User data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userRepository.UpdateUserProfileByAdminAsync(userId, userDto, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpPut("admin/update-user-status/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> UpdateUserStatus(string userId, [FromBody] UserStatusDto userStatusDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userRepository.UserStatusUpdateAsync(userId, userStatusDto, cancellationToken, User.Identity.Name);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpGet("get-inactive-user/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> GetInactiveUsers(int schoolId, CancellationToken cancellationToken)
        {

            var result = await _userRepository.GetInactiveUsersAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpDelete("delete-user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser(Guid userId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.DeleteUserAsync(userId, cancellationToken);

            if (!result.Success)
            {
                var statusCode = int.TryParse(result.StatusCode, out var code) ? code : 500;
                return StatusCode(statusCode, result);
            }

            return Ok(result);
        }

        [HttpGet("list-teaching-staff/{schoolId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListTeachingStaffAsync([FromRoute] int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.ListTeachingStaffAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        [HttpGet("list-nonteaching-staff/{schoolId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListNonTeachingStaffAsync([FromRoute] int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.ListNonTeachingStaffAsync(schoolId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }


        [HttpPost("import-staff/{schoolId:int}")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportStaffAsync([FromRoute] int schoolId,  IFormFile file,  CancellationToken cancellationToken)
        {

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var result = await _userRepository.ImportUsersAsync(file, schoolId, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }
            return Ok(result);
        }
        [HttpGet("get-events-of-users/{schoolId}")]
        public async Task<IActionResult> GetUserEvents(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetUserEventsAsync(schoolId, cancellationToken);
            if (!result.Success)
                return StatusCode(500, result);

            return Ok(result.Data);
        }

        [HttpPost("send-bulk-welcome-emails/{schoolId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SendBulkWelcomeEmails([FromRoute] int schoolId, [FromBody] BulkUserMailSentRequest emailRequest, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userRepository.SendBulkEMailAsync(schoolId, emailRequest, cancellationToken, User.Identity?.Name);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }

        #region Service API

        [HttpGet("exists/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UserExistsAsync(Guid userId, CancellationToken cancellationToken)
        {
            var result = await _userRepository.UserExistsAsync(userId, cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode), result);
            }

            return Ok(result);
        }



        #endregion

    }
}