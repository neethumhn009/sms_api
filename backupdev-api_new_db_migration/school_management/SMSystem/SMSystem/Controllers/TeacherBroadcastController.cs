using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BoradCastMessageDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
//using SMSystem.Services.Service.HubService;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherBroadcastController : ControllerBase
    {
        private readonly ITeacherBroadcastRepository _teacherBroadcastRepository;

        public TeacherBroadcastController(ITeacherBroadcastRepository teacherBroadcastRepository)
        {
            _teacherBroadcastRepository = teacherBroadcastRepository;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromForm] ClassBroadcastMessageRequest request, CancellationToken cancellationToken)
        {
            var result = await _teacherBroadcastRepository.SendBroadcastMessageAsync(request, cancellationToken);
            return Ok(new { message = result });
        }

        [HttpGet("history/{classId}/{divisionId}")]
        public async Task<IActionResult> GetHistory([FromRoute] int classId, [FromRoute] int divisionId, CancellationToken cancellationToken)
        {
            var result = await _teacherBroadcastRepository.ViewBroadcastMessageAsync(classId, divisionId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("by-studentId/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId, CancellationToken cancellationToken)
        {
            var result = await _teacherBroadcastRepository.ViewBroadcastMessageByStudentAsync(studentId, cancellationToken);
            return Ok(result);
        }
    }
}