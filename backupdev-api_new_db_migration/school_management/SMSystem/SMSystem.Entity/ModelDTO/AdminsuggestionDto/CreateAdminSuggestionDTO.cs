using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.ModelDTO.AdminsuggestionDto
{
   public class CreateAdminSuggestionDTO
    {
        public required string AdminId { get; set; }
        public required List<string> RecipientIds { get; set; }
        public required string Subject { get; set; }
        public required string Message { get; set; }
        public int SchoolId { get; set; }
        public int AcademicyearId { get; set; }
        [ValidCategory(ErrorMessage = "Invalid category. Allowed values are 0 to 9.")]
        public category? Category { get; set; }
        public int? studentId { get; set; }
    }
    public class ValidCategoryAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null) return true; // Allow null if optional

            if (value is category enumValue)
            {
                return Enum.IsDefined(typeof(category), enumValue);
            }

            return false;
        }
    }
    public class GetAdminSuggestionDTO
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string AdminName { get; set; }
        public DateTime CreatedDate { get; set; }
        public category? Category { get; set; }
        public bool IsRead { get; set; }
    }
    public class CreateAdminReply
    {
        [Required]
        public int SuggestionId { get; set; }
        [Required]
        public string? SenderId { get; set; }

        [Required(ErrorMessage = "Reply is required.")]
        public string Reply { get; set; } = null!;
    }
    public class AdminSuggestionWithRepliesDTO
    {
        public int SuggestionId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
        public string RecipientId { get; set; }
        public string RecipientName { get; set; }
        public List<ReplyDTO> Replies { get; set; }
    }
    public class ReplyDTO
    {
        public int ReplyId { get; set; }
        public string Reply { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class parentsuggestionrepliesdto
    {
        public int SuggestionId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
        public string RecipientId { get; set; }
        public string RecipientName { get; set; }
        public string studentname { get; set; }
        public List<ReplyDTO> Replies { get; set; }
    }
}
