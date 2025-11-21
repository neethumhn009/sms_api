using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ChatMessageDto;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Services.Repository
{
    public class DriverChatMessageRepository : IDriverChatMessageRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IFileService _fileService;
        private readonly DriverManagementInterface _driverManagementInterface;
        public DriverChatMessageRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager, IFileService fileService, DriverManagementInterface driverManagementInterface)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
            _driverManagementInterface = driverManagementInterface;
        }
        public async Task<SentChatMessageResponseDto> SentChatMessageAsync(SentChatMessageRequestDto sentChatMessageRequestDto)
        {

            if (sentChatMessageRequestDto.SenderId == null)
            {
                throw new KeyNotFoundException("Sender not found");
            }

            if (sentChatMessageRequestDto.ReceiverId == null)
            {
                throw new KeyNotFoundException("Receiver not found");
            }
            // Check if both Content and Attachment are missing
            if (string.IsNullOrWhiteSpace(sentChatMessageRequestDto.Message) && sentChatMessageRequestDto.AttachmentFile == null)
            {
                throw new KeyNotFoundException("Either message content or an attachment is required");
            }

            var chatMessage = new DriverChatMessage
            {
                SenderId = sentChatMessageRequestDto.SenderId,
                ReceiverId = sentChatMessageRequestDto.ReceiverId,
                Message = sentChatMessageRequestDto.Message,
            };

            // First store without attachment
            await _context.DriverChatMessage.AddAsync(chatMessage);
            await _context.SaveChangesAsync();

            if (sentChatMessageRequestDto.AttachmentFile != null)
            {
                string[] allowedFileExtentions = [".jpg", ".jpeg", ".png", ".docx", ".pdf"];
                string imageFolderName = GetAttachmentPath(chatMessage.Id);

                string createdImageName = await _fileService.SaveFileAsync(sentChatMessageRequestDto.AttachmentFile, allowedFileExtentions, imageFolderName);

                if (createdImageName != null)
                {
                    chatMessage.Attachments = createdImageName;
                }

                await _context.SaveChangesAsync(); // update the attachment values
            }

            var messageDto = new SentChatMessageResponseDto
            {
                Id = chatMessage.Id,
                SenderId = chatMessage.SenderId,
                ReceiverId = chatMessage.ReceiverId,
                Message = chatMessage.Message,
                Attachment = chatMessage.Attachments
            };

            return messageDto;
        }
        public string GetAttachmentPath(int messageId)
        {
            string baseFolder = "DriverChatAttachments";

            return $"{baseFolder}/{messageId}";
        }
    }
}
