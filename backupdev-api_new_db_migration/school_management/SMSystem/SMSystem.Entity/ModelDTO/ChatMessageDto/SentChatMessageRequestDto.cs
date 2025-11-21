using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class SentChatMessageRequestDto
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }

        public string? Message { get; set; }
        public IFormFile? AttachmentFile { get; set; }
    }
    public class GetAllUserDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string Role { get; set; }
        public string ProfileImage { get; set; }
    }

}
