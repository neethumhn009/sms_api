namespace SMSystem.Entity.ModelDTO.ParentChatDTO
{
    public class ParentTeacherMessagesReponseDto
    {
        public string ParentId { get; set; }
        public string TeacherId { get; set; }
        public string ParentFullName { get; set; }
        public string? ParentImage { get; set; }
        public IList<MessageListDto> MessageList { get; set; } = [];
    }
}
public class MessageListDto
{
    public string? Content { get; set; }
    public DateTime TimeStamp { get; set; }
    public string? AttachmentUrl { get; set; }
}
    

