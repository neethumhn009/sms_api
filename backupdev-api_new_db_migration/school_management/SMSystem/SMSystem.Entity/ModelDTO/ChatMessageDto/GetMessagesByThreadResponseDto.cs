using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class GetMessagesByThreadResponseDto
    {
        public int ChatId {  get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string ReceiverId { get; set; }
        public string ReceiverName { get; set; }
        public string? SenderImage { get; set; }
        public string? ReceiverImage {  get; set; }
        public string? Message { get; set; }
        public string? AttachmentUrl { get; set; }
        public DateTime TimeStamp { get; set; }
    }
}
