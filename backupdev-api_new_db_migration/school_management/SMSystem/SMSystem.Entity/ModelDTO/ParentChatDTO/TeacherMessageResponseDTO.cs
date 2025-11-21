using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentChatDTO
{
    public class TeacherMessageResponseDTO
    {
        public string ParentId { get; set; }
        public string TeacherId { get; set; }
        public string ParentFullName { get; set; }
        public string? ParentImage { get; set; }
        public MessageResponseDto? LatestMessage { get; set; }
    }
}
public class MessageResponseDto
{
    public string? Content {  get; set; }
    public DateTime TimeStamp { get; set; }
    public string? AttachmentUrl { get; set; }

}
