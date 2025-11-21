using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.ParentChatDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/messages")]
    [ApiController]
    public class ParentChatController:ControllerBase
    {
        private readonly IParentChatInterface _messageRepository;
        private readonly IFileService _fileService;
        private readonly UserManager<Applicationuser> _userManager;

        public ParentChatController(IParentChatInterface messageRepository, IFileService fileService, UserManager<Applicationuser> userManager)
        {
            _messageRepository = messageRepository;
            _fileService = fileService;
            _userManager = userManager;
        }
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromForm] ParentChatDTO messageDto)
        {
            var parent_assign = await _userManager.FindByIdAsync(messageDto.ParentId) as Parent;

            if (parent_assign is null)
            {
                return NotFound("Parent Id not found");
            }

            var teacher_assign = await _userManager.FindByIdAsync(messageDto.TeacherId) as Teacher;

            if (teacher_assign is null)
            {
                return NotFound("Teacher Id not found");
            }

            // Check if both Content and Attachment are missing
            if (string.IsNullOrWhiteSpace(messageDto.Content) && messageDto.Attachment == null)
            {
                return BadRequest("Either message content or an attachment is required.");
            }

            string? fileName = null;
            string[] allowedExtensions = { ".jpg", ".png", ".pdf", ".docx" };

            // Handle file upload
            if (messageDto.Attachment != null)
            {
                fileName = await _fileService.SaveFileAsync(messageDto.Attachment, allowedExtensions, "ParentChatFiles");

                if (fileName == null)
                {
                    return BadRequest("Invalid file format. Allowed: .jpg, .png, .pdf, .docx");
                }
            }

            // Convert UTC timestamp to IST
            DateTime utcTime = DateTime.UtcNow;
            TimeZoneInfo indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, indianTimeZone);

            var message = new ParentChat
            {
                ParentId = messageDto.ParentId,
                TeacherId = messageDto.TeacherId,
                Content = string.IsNullOrWhiteSpace(messageDto.Content) ? null : messageDto.Content,
                AttachmentPath = fileName, // Null if no attachment
                Timestamp = indianTime  // Store IST timestamp
            };

            var savedMessage = await _messageRepository.SendMessageAsync(message);
            return Ok(savedMessage);
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetMessagesForTeacher(string teacherId)
        {
            var teacher = await _userManager.FindByIdAsync(teacherId) as Teacher;

            if (teacher is null)
            {
                return NotFound("Teacher Id not found");
            }

            var messages = await _messageRepository.GetMessagesForTeacherAsync(teacherId, Request.Scheme, Request.Host.ToString());

            return Ok(messages);
        }
        [HttpGet("teacher/{teacherId}/parent/{parentId}")]
        public async Task<IActionResult> GetParentTeacherChatHistory(string teacherId, string parentId)
        {
            var teacher = await _userManager.FindByIdAsync(teacherId) as Teacher;

            if (teacher is null)
            {
                return NotFound("Teacher Id not found");
            }
            var parent = await _userManager.FindByIdAsync(teacherId) as Teacher;

            if (parent is null)
            {
                return NotFound("Parent Id not found");
            }

            var messages = await _messageRepository.GetParentTeacherMessagesAsync(teacherId, parentId, Request.Scheme, Request.Host.ToString());

            return Ok(messages);
        }
    }
}
