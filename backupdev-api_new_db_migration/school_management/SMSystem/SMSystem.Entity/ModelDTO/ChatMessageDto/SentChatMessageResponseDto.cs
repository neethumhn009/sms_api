namespace SMSystem.Entity.ModelDTO.ChatMessageDto
{
    public class SentChatMessageResponseDto
    {
        public int Id { get; set; }

        public string SenderId { get; set; }

        public string ReceiverId { get; set; }

        public string? Message { get; set; }

        public string? Attachment { get; set; }
    }
}
