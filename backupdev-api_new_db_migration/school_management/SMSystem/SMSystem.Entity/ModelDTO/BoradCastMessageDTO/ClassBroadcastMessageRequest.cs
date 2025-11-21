using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SMSystem.Entity.ModelDTO.BoradCastMessageDTO
{
    public class ClassBroadcastMessageRequest
    {
        [Required(ErrorMessage = "TeacherId is required.")]
        public required string TeacherId { get; set; }

        // [Required(ErrorMessage = "Message is required.")]
        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters.")]
        public  string? Message { get; set; }
        public required int ClassId { get; set; }
        public required int DivisionId { get; set; }

        // Attachment support
        public IFormFile? Attachment { get; set; }

    }

}