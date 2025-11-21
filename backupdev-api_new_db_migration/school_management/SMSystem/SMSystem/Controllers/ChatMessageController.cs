using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ChatMessageDto;
using SMSystem.Entity.ModelDTO.ParentChatDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatMessageController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IChatMessage _chatMessage;
        private readonly ApplicationDbContext _context;

        public ChatMessageController(IFileService fileService, UserManager<Applicationuser> userManager , IChatMessage chatMessage,ApplicationDbContext context)
        {
            _fileService = fileService;
            _userManager = userManager;
            _chatMessage = chatMessage;
            _context = context;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendChatMessage([FromForm] SentChatMessageRequestDto sentChatMessageRequestDto)
        {
            try
            {
                var istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

                var sender = await _userManager.FindByIdAsync(sentChatMessageRequestDto.SenderId);
                if (sender == null)
                    return NotFound(new { Message = "Sender not found" });
                var senderRoles = await _userManager.GetRolesAsync(sender);

                // Get receiver details
                var receiver = await _userManager.FindByIdAsync(sentChatMessageRequestDto.ReceiverId);
                if (receiver == null)
                {
                    return NotFound(new { Message = "Receiver not found" });
                }

                //var receiverRoles = await _userManager.GetRolesAsync(receiver);

                //// Only check availability if sender is Parent and receiver is Teacher
                //if (senderRoles.Contains("Parent", StringComparer.OrdinalIgnoreCase) &&
                //    receiverRoles.Contains("Teacher", StringComparer.OrdinalIgnoreCase))
                //{
                //    bool isAvailable = await _chatMessage.IsUserAvailableAsync(sentChatMessageRequestDto.ReceiverId, istTime);
                //    if (!isAvailable)
                //    {
                //        return BadRequest(new { message = "Teacher is currently unavailable." });
                //    }
                //}
                if (receiver.DesignationId.HasValue)
                {
                    var designation = await _context.Designations
                        .FirstOrDefaultAsync(d => d.DesignationId == receiver.DesignationId);

                    //  If receiver's designation is "Teacher", check availability
                    if (designation != null && designation.Name.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                    {
                        bool isAvailable = await _chatMessage.IsUserAvailableAsync(sentChatMessageRequestDto.ReceiverId, istTime);
                        if (!isAvailable)
                        {
                            return BadRequest(new { message = "Teacher is currently unavailable." });
                        }
                    }
                }
                var message = await _chatMessage.SentChatMessageAsync(sentChatMessageRequestDto);
                return Ok(message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetChatMessagesThreads(string userId)
        {
            try
            {
                var chatMessageThreads = await _chatMessage.GetChatMessageThreadsAsync(userId, Request.Scheme, Request.Host.ToString());
                return Ok(chatMessageThreads);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpGet("user1/{user1Id}/user2/{user2Id}")]
        public async Task<IActionResult> GetMessagesByThread(string user1Id,string user2Id)
        {
            try
            {
                var chatMessages = await _chatMessage.GetMessagesByThreadAsync(user1Id, user2Id, Request.Scheme, Request.Host.ToString());
                return Ok(chatMessages);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpPost("mark-as-read")]
        public async Task<IActionResult> MarkMessagesAsRead([FromBody] MarkMessagesAsReadDto request)
        {
            if (string.IsNullOrEmpty(request.SenderId) || string.IsNullOrEmpty(request.ReceiverId))
                return BadRequest("SenderId and ReceiverId must be provided.");

            var updatedMessages = await _chatMessage.MarkMessagesAsReadAsync(request.SenderId, request.ReceiverId);

            if (!updatedMessages.Any())
                return NotFound("No unread messages found for the given conversation.");

            var response = updatedMessages.Select(m => new
            {
                m.Id,
                m.SenderId,
                m.ReceiverId,
                m.Message,
                m.Timestamp,
                m.IsRead
            });

            return Ok(new
            {
                message = "Messages marked as read successfully.",
                updatedMessages = response
            });
        }
        [HttpGet("unread-count/{userId}")]
        public async Task<IActionResult> GetUnreadMessageCount(string userId)
        {
            var count = await _chatMessage.GetUnreadMessageCountAsync(userId);

            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();  // First fetch the user

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(new
            {
                userId = user.Id,
                username = user.UserName,
                unreadMessages = count
            });
        }

        [HttpPost("broadcast")]
        public async Task<IActionResult> SendBroadcastMessage([FromForm] BroadcastChatMessageDto dto)
        {
            if (dto.RoleNames == null || !dto.RoleNames.Any())
                return BadRequest("No roles selected.");

            try
            {
                var allRecipients = await _chatMessage.GetUsersByRolesAsync(dto.RoleNames);

                var availableRecipients = new List<Applicationuser>();
                foreach (var user in allRecipients)
                {
                    if (await _chatMessage.IsUserAvailableAsync(user.Id, DateTime.UtcNow))
                    {
                        availableRecipients.Add(user);
                    }
                }

                if (!availableRecipients.Any())
                    return BadRequest("No available users found to send broadcast message.");

                dto.RecipientUserIds = availableRecipients.Select(u => u.Id).ToList();

                var messages = await _chatMessage.SendBroadcastMessageAsync(dto);

                return Ok(new
                {
                    message = $"Message sent to {messages.Count} available users.",
                    sentMessages = messages.Select(m => new
                    {
                        m.Id,
                        m.ReceiverId,
                        m.Message,
                        m.Timestamp
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpPost("broadcast-with-check")]
        public async Task<IActionResult> SendBroadcastMessageWithRoleCheck([FromForm] BroadcastChatMessageDto dto)
        {
            if (dto.RoleNames == null || !dto.RoleNames.Any())
                return BadRequest("No roles selected.");

            try
            {
                var sender = await _context.Users.FindAsync(dto.SenderId);
                if (sender == null)
                    return NotFound(new { message = "Sender not found" });

                var senderRoles = await _userManager.GetRolesAsync(sender);

                if (senderRoles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
                {
                    dto.RoleNames = dto.RoleNames
                        .Where(r => !string.Equals(r, "Parent", StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                var allRecipients = await _chatMessage.GetUsersByRolesAsync(dto.RoleNames);

                var availableRecipients = new List<Applicationuser>();
                foreach (var user in allRecipients)
                {
                    if (await _chatMessage.IsUserAvailableAsync(user.Id, DateTime.UtcNow))
                    {
                        availableRecipients.Add(user);
                    }
                }

                if (!availableRecipients.Any())
                    return BadRequest("No available users found to send broadcast message.");

                dto.RecipientUserIds = availableRecipients.Select(u => u.Id).ToList();

                var messages = await _chatMessage.SendBroadcastMessageAsync(dto);

                return Ok(new
                {
                    message = $"Message sent to {messages.Count} available users.",
                    sentMessages = messages.Select(m => new
                    {
                        m.Id,
                        m.ReceiverId,
                        m.Message,
                        m.Timestamp
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpGet("teacher-messages-by-classId-divisionId")] 
        public async Task<IActionResult>getteachermessage(string teacherId,int classId,int divisionId)
        {
            var result = await _chatMessage.GetTeacherChatSummaryAsync(teacherId, classId, divisionId);
            return Ok(result);
        }

        [HttpPost("get-chat-message-count")]
        public async Task<IActionResult> GetChatMessageCount([FromBody] GetChatMessageCountRequestDto request)
        {
            if (request == null || string.IsNullOrEmpty(request.ReceiverId) || request.SenderIds == null || !request.SenderIds.Any())
                return BadRequest(new { message = "ReceiverId or SenderIds missing." });

            var result = await _chatMessage.GetChatMessageCountAsync(request);
            return Ok(result);
        }
        [HttpGet("Allusers-with-chats/{schoolId}/{currentUserId}")]
        public async Task<IActionResult> GetAllUsersWithChats(int schoolId, string currentUserId, CancellationToken cancellationToken)
        {
            var data = await _chatMessage.GetAllUsersWithChatSummaryAsync(currentUserId, schoolId);
            return Ok(new
            {
                success = true,
                message = $"Retrieved {data.Count()} users with chat summaries",
                users = data
            });
        }
        [HttpGet("Adminuser-with-chats")]
        public async Task<IActionResult> GetAdminChats(string currentUserId, int schoolId)
        {
            var admins = await _chatMessage.GetAllAdminChatsAsync(currentUserId, schoolId);
            return Ok(admins);
        }
        [HttpGet("parentuser-with-chats")]
        public async Task<IActionResult> GetparentChats(string currentUserId, int schoolId)
        {
            var admins = await _chatMessage.GetTeacherClassParentsChatSummaryAsync(currentUserId, schoolId);
            return Ok(admins);
        }
        [HttpGet("teacheruser-with-chats")]
        public async Task<IActionResult> GetteacherChats(string currentUserId, int schoolId, int? departmentId = null)
        {
            var admins = await _chatMessage.GetAllTeachersChatSummaryAsync(currentUserId, schoolId,departmentId);
            return Ok(admins);
        }

    }
}




