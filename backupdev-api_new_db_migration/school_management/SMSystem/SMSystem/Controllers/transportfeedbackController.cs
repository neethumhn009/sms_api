using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Interfaces.UserManagement;
using SMSystem.Services.Repository.UserManagement;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class transportfeedbackController:ControllerBase
    {
        private readonly Itransportfeedbackrepository _transportRepository;

        public transportfeedbackController(Itransportfeedbackrepository transportRepository)
        {
            _transportRepository = transportRepository;
        }
        [HttpPost("create-feedback")]
        public async Task<IActionResult> CreateFeedback([FromBody] CreatetransportfeedbackDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _transportRepository.CreateFeedbackAsync(dto);
            return Ok(new
            {
                message = "Feedback created successfully",
                feedbackId = result.Id,
                feedbackmesssage=result.Message,
                feedbackcategory=result.transcategory,

                recipients = result.Transportfeedbackrecipients.Select(r => new
                {
                    r.RecipientId,
                    r.RoleId,
                    
                    r.IsRead
                })
            });
        }
        [HttpGet("get-users-by-role/{roleId}")]
        public async Task<IActionResult> GetUsersByRoleId(string roleId)
        {
            var users = await _transportRepository.GetUsersByRoleIdAsync(roleId);

            if (users == null || !users.Any())
                return NotFound(new { Message = "No users found for the given role." });

            return Ok(users);
        }
        [HttpGet("get-transport-roles")]
        public async Task<IActionResult> GetTransportRoles()
        {
            var roles = await _transportRepository.GetTransportRolesAsync();

            if (roles == null || !roles.Any())
                return NotFound(new { Message = "No transport roles found." });

            return Ok(roles);
        }


    }
}

