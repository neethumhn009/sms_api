using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.AdminBroadcastMessageDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminBroadcastMessageController : ControllerBase
    {
        private readonly IAdminBroadcastMessageRepository _adminBroadcastMessageRepository;

        public AdminBroadcastMessageController(IAdminBroadcastMessageRepository adminBroadcastMessageRepository)
        {
            _adminBroadcastMessageRepository = adminBroadcastMessageRepository;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] AdminBroadcastMessageRequestDto request, CancellationToken cancellationToken)
        {
            AdminBroadcastMessage mappedData = new AdminBroadcastMessage
            {
                Message = request.Message,
                ReceiverRoleId = request.ReceiverRoleId,
                SchoolId = request.SchoolId,
                SentBy = request.SentBy

            };
            var result = await _adminBroadcastMessageRepository.AddMessageAsync(mappedData, cancellationToken);
            return Ok(new { message = result });
        }

        // GET: api/BroadcastMessage/teacher/{schoolId}
        [HttpGet("{schoolId}/{roleId}")]
        public async Task<IActionResult> GetTeacherMessages([FromRoute] string schoolId, [FromRoute] string roleId, CancellationToken cancellationToken)
        {
            var messages = await _adminBroadcastMessageRepository.GetMessagesForRoleAsync(roleId, schoolId, cancellationToken);
            return Ok(messages);
        }

    }
}