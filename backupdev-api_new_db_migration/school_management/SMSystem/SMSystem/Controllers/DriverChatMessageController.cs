using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ChatMessageDto;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverChatMessageController : ControllerBase
    {
        private readonly DriverManagementInterface _driverService;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;
        private readonly IDriverChatMessageRepository _driverChatMessageRepository;

        public DriverChatMessageController(DriverManagementInterface driverService, IDriverChatMessageRepository driverChatMessageRepository ,IFileService fileService, ApplicationDbContext context)
        {
            _driverService = driverService;
            _fileService = fileService;
            _context = context;
            _driverChatMessageRepository = driverChatMessageRepository;
        }
        [HttpPost("send")]
        public async Task<IActionResult> SendChatMessage([FromForm] SentChatMessageRequestDto sentChatMessageRequestDto)
        {
            try
            {
                var message = await _driverChatMessageRepository.SentChatMessageAsync(sentChatMessageRequestDto);
                return Ok(message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
