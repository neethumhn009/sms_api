using System;

namespace SMSystem.Entity.ModelDTO.BoradCastMessageDTO
{
    public class ClassBroadcastMessageResponse
    {
        public int Id { get; set; }
        public required string Message { get; set; }
        public required string TeacherId { get; set; }
        public string Time { get; set; } = String.Empty;
        public string Date { get; set; } = String.Empty;

        // Attachment fields
        public string? AttachmentUrl { get; set; }
        public string? AttachmentFileName { get; set; }
        public string? AttachmentFileType { get; set; }


        // public required String FirstName { get; set; }
        // public required String LastName { get; set; }


    }
}